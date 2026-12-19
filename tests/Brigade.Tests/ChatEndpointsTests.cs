using System.Net;
using System.Net.Http.Json;
using Brigade.Application;
using Brigade.Application.Rag;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Brigade.Tests;

public class ChatEndpointsTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private sealed class StubHandler(Func<string, RagAnswer> reply) : IQueryHandler<AskQuestionQuery, RagAnswer>
    {
        public string? LastQuestion { get; private set; }

        public Task<RagAnswer> HandleAsync(AskQuestionQuery query, CancellationToken ct)
        {
            LastQuestion = query.Question;
            return Task.FromResult(reply(query.Question));
        }
    }

    private sealed class FailingHandler(Exception error) : IQueryHandler<AskQuestionQuery, RagAnswer>
    {
        public Task<RagAnswer> HandleAsync(AskQuestionQuery query, CancellationToken ct) => throw error;
    }

    private HttpClient ClientWith(IQueryHandler<AskQuestionQuery, RagAnswer> handler) =>
        factory.WithWebHostBuilder(b => b.ConfigureTestServices(s =>
        {
            s.RemoveAll<IQueryHandler<AskQuestionQuery, RagAnswer>>();
            s.AddSingleton(handler);
        })).CreateClient();

    [Fact]
    public async Task Post_chat_returns_the_answer_with_its_citations()
    {
        var client = ClientWith(new StubHandler(_ => new RagAnswer("Cool within 90 minutes [1].", [new Citation("cooling.md", "excerpt")], false)));

        var response = await client.PostAsJsonAsync("/api/chat", new { question = "How to cool?" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<RagAnswer>(new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
        Assert.Equal("cooling.md", body!.Citations[0].Source);
        Assert.False(body.Refused);
    }

    [Fact]
    public async Task Post_chat_without_a_question_is_passed_on_as_blank_not_a_server_error()
    {
        var stub = new StubHandler(_ => new RagAnswer("refused", [], true));

        var response = await ClientWith(stub).PostAsJsonAsync("/api/chat", new { });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("", stub.LastQuestion);
    }

    [Fact]
    public async Task Post_chat_returns_503_without_internal_details_when_the_assistant_is_unavailable()
    {
        var client = ClientWith(new FailingHandler(new AssistantUnavailableException(new HttpRequestException("connection refused to secret-host:11434"))));

        var response = await client.PostAsJsonAsync("/api/chat", new { question = "How to cool?" });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("secret-host", body);
        Assert.DoesNotContain("HttpRequestException", body);
        Assert.DoesNotContain("   at ", body);
    }

    [Fact]
    public async Task Get_knowledge_serves_markdown_with_nosniff()
    {
        var response = await factory.CreateClient().GetAsync("/api/knowledge/cooling.md");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.StartsWith("text/markdown", response.Content.Headers.ContentType!.MediaType);
        Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
        Assert.Contains("90 minutes", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("missing.md")]
    [InlineData("..%2FREADME.md")]
    [InlineData("..%2F..%2FBrigade.sln")]
    [InlineData("cooling.txt")]
    public async Task Get_knowledge_returns_404_for_unknown_files_and_path_tricks(string source)
    {
        var response = await factory.CreateClient().GetAsync($"/api/knowledge/{source}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Chat_allows_the_web_app_origin_through_cors()
    {
        var request = new HttpRequestMessage(HttpMethod.Options, "/api/chat");
        request.Headers.Add("Origin", "http://localhost:3100");
        request.Headers.Add("Access-Control-Request-Method", "POST");
        request.Headers.Add("Access-Control-Request-Headers", "content-type");

        var response = await factory.CreateClient().SendAsync(request);

        Assert.Equal("http://localhost:3100", Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
    }
}
