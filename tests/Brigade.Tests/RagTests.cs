using Brigade.Application.Rag;

namespace Brigade.Tests;

public class RagTests
{
    private static readonly KnowledgeChunk Cooling = new("cooling.md#0", "cooling.md", "Cool cooked food from 63 °C to below 10 °C within 90 minutes, using a blast chiller.");
    private static readonly KnowledgeChunk Blast = new("blast.md#0", "blast.md", "Blast chilling: load the chiller no more than half full.");
    private static readonly KnowledgeChunk General = new("general.md#0", "general.md", "General kitchen hygiene overview.");

    private static AskQuestionHandler HandlerFor(FakeKnowledgeStore store, FakeChatClient chat, FakeEmbeddingGenerator? embeddings = null)
    {
        var options = new RagOptions();
        return new(new KnowledgeBase(store, embeddings ?? new FakeEmbeddingGenerator(), options), chat, options);
    }

    private static Task<RagAnswer> Ask(AskQuestionHandler handler, string question) =>
        handler.HandleAsync(new AskQuestionQuery(question), CancellationToken.None);

    [Fact]
    public async Task Ask_cooling_question_returns_answer_with_citation()
    {
        var store = new FakeKnowledgeStore { Vector = { new(Cooling, 0.92) }, Text = { new(Cooling, 5) } };
        var chat = new FakeChatClient("Cool it from 63 °C to below 10 °C within 90 minutes [1].");

        var answer = await Ask(HandlerFor(store, chat), "How fast must I cool cooked food?");

        Assert.False(answer.Refused);
        Assert.Contains("90 minutes", answer.Text);
        var citation = Assert.Single(answer.Citations);
        Assert.Equal("cooling.md", citation.Source);
        Assert.Contains("63 °C", citation.Excerpt);
        Assert.Contains("[1]", chat.LastPrompt); // the model was given numbered sources
    }

    [Fact]
    public async Task Ask_off_topic_question_is_refused()
    {
        var store = new FakeKnowledgeStore { Vector = { new(General, 0.55) } };
        var chat = new FakeChatClient("Paris.");

        var answer = await Ask(HandlerFor(store, chat), "What is the capital of France?");

        Assert.True(answer.Refused);
        Assert.Empty(answer.Citations);
        Assert.Equal(0, chat.Calls); // never reaches the model
    }

    [Fact]
    public async Task Ask_with_empty_index_is_refused_not_thrown()
    {
        var chat = new FakeChatClient("unused");

        var answer = await Ask(HandlerFor(new FakeKnowledgeStore(), chat), "How fast must I cool cooked food?");

        Assert.True(answer.Refused);
        Assert.Equal(0, chat.Calls);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Ask_with_blank_question_is_refused_without_searching_or_calling_the_model(string question)
    {
        var chat = new FakeChatClient("unused");

        var answer = await Ask(HandlerFor(new FakeKnowledgeStore { Vector = { new(Cooling, 0.9) } }, chat), question);

        Assert.True(answer.Refused);
        Assert.Equal(0, chat.Calls);
    }

    [Fact]
    public async Task Ask_refuses_when_the_model_says_the_sources_do_not_answer()
    {
        var store = new FakeKnowledgeStore { Vector = { new(Cooling, 0.9) } };

        var answer = await Ask(HandlerFor(store, new FakeChatClient("NOT_IN_SOURCES")), "How do I make tiramisu?");

        Assert.True(answer.Refused);
        Assert.Empty(answer.Citations);
    }

    [Fact]
    public async Task Ask_cites_only_the_sources_the_answer_uses()
    {
        var store = new FakeKnowledgeStore { Vector = { new(Cooling, 0.9), new(Blast, 0.85) } };

        var answer = await Ask(HandlerFor(store, new FakeChatClient("Load the chiller half full [2].")), "Blast chiller loading?");

        Assert.Equal("blast.md", Assert.Single(answer.Citations).Source);
    }

    [Fact]
    public async Task Ask_citation_excerpt_is_short_plain_text()
    {
        var long_ = new KnowledgeChunk("cooling.md#0", "cooling.md", "## The cooling rule\nCooked food must be cooled fast. " + new string('x', 400));
        var store = new FakeKnowledgeStore { Vector = { new(long_, 0.9) } };

        var excerpt = (await Ask(HandlerFor(store, new FakeChatClient("Cool it [1].")), "How to cool?")).Citations[0].Excerpt;

        Assert.StartsWith("The cooling rule", excerpt);
        Assert.DoesNotContain("#", excerpt);
        Assert.True(excerpt.Length <= 201, $"excerpt has {excerpt.Length} chars");
        Assert.EndsWith("…", excerpt);
    }

    [Fact]
    public async Task Ask_lists_each_source_file_once_even_when_several_of_its_chunks_are_cited()
    {
        var second = new KnowledgeChunk("cooling.md#1", "cooling.md", "Use an ice bath when there is no blast chiller.");
        var store = new FakeKnowledgeStore { Vector = { new(Cooling, 0.9), new(second, 0.85) } };

        var answer = await Ask(HandlerFor(store, new FakeChatClient("Use the blast chiller [1] or an ice bath [2].")), "How to cool?");

        var citation = Assert.Single(answer.Citations);
        Assert.Equal("cooling.md", citation.Source);
    }

    [Fact]
    public async Task Ask_without_any_citation_marker_is_refused_because_the_answer_is_not_grounded()
    {
        var store = new FakeKnowledgeStore { Vector = { new(Cooling, 0.9), new(Blast, 0.85) } };

        var answer = await Ask(HandlerFor(store, new FakeChatClient("Cool it fast.")), "How to cool?");

        Assert.True(answer.Refused);
        Assert.Empty(answer.Citations);
    }

    [Fact]
    public async Task Ask_with_a_marker_that_matches_no_source_is_refused()
    {
        var store = new FakeKnowledgeStore { Vector = { new(Cooling, 0.9) } };

        var answer = await Ask(HandlerFor(store, new FakeChatClient("Cool it fast [7].")), "How to cool?");

        Assert.True(answer.Refused);
    }

    [Fact]
    public async Task Ask_with_over_long_question_is_refused_without_searching_or_calling_the_model()
    {
        var chat = new FakeChatClient("unused");
        var embeddings = new FakeEmbeddingGenerator();

        var answer = await Ask(HandlerFor(new FakeKnowledgeStore { Vector = { new(Cooling, 0.9) } }, chat, embeddings), new string('a', 501));

        Assert.True(answer.Refused);
        Assert.Contains("500", answer.Text);
        Assert.Equal(0, chat.Calls);
        Assert.Empty(embeddings.Inputs);
    }

    [Fact]
    public async Task Ask_reports_the_assistant_unavailable_when_the_model_fails()
    {
        var store = new FakeKnowledgeStore { Vector = { new(Cooling, 0.9) } };
        var chat = new FakeChatClient("unused", new HttpRequestException("ollama down"));

        var error = await Assert.ThrowsAsync<AssistantUnavailableException>(() => Ask(HandlerFor(store, chat), "How to cool?"));

        Assert.IsType<HttpRequestException>(error.InnerException);
    }

    [Fact]
    public async Task Ask_reports_the_assistant_unavailable_when_embedding_fails() =>
        await Assert.ThrowsAsync<AssistantUnavailableException>(() =>
            Ask(HandlerFor(new FakeKnowledgeStore(), new FakeChatClient("x"), new FakeEmbeddingGenerator(new HttpRequestException("down"))), "How to cool?"));

    [Fact]
    public async Task Ask_reports_the_assistant_unavailable_when_the_store_fails() =>
        await Assert.ThrowsAsync<AssistantUnavailableException>(() =>
            Ask(HandlerFor(new FakeKnowledgeStore { Fail = new TimeoutException("mongo") }, new FakeChatClient("x")), "How to cool?"));

    [Fact]
    public async Task Search_embeds_the_question_with_the_query_prefix_of_the_embedding_model()
    {
        var embeddings = new FakeEmbeddingGenerator();

        await new KnowledgeBase(new FakeKnowledgeStore(), embeddings, new RagOptions(QueryPrefix: "search_query: "))
            .SearchAsync("blast chilling", 3, CancellationToken.None);

        Assert.Equal(["search_query: blast chilling"], embeddings.Inputs);
    }

    [Fact]
    public async Task Search_ranks_exact_term_match_first()
    {
        // Semantic search puts a general chunk first; only the text index finds the exact phrase "blast chilling".
        var store = new FakeKnowledgeStore
        {
            Vector = { new(General, 0.90), new(Blast, 0.85), new(Cooling, 0.80) },
            Text = { new(Blast, 7) },
        };

        var result = await new KnowledgeBase(store, new FakeEmbeddingGenerator(), new RagOptions()).SearchAsync("blast chilling", 3, CancellationToken.None);

        Assert.Equal("blast.md", result.Chunks[0].Source);
        Assert.Equal(0.90, result.BestVectorScore);
    }

    [Fact]
    public void Chunker_keeps_each_heading_with_its_text()
    {
        var chunks = Chunker.Split("cooling.md", "# Cooling\n\n## Rule\nCool fast.\n\n## Tools\nUse a blast chiller.\n");

        Assert.Equal(2, chunks.Count);
        Assert.StartsWith("## Rule", chunks[0].Text);
        Assert.Contains("Cool fast.", chunks[0].Text);
        Assert.Equal("cooling.md", chunks[1].Source);
        Assert.Equal("cooling.md#1", chunks[1].Id);
    }

    [Fact]
    public void Chunker_splits_a_long_section_into_pieces_below_the_limit()
    {
        var paragraphs = string.Join("\n\n", Enumerable.Range(0, 20).Select(i => $"Paragraph {i}: " + new string('x', 80)));

        var chunks = Chunker.Split("long.md", "## Long\n" + paragraphs, maxChars: 400);

        Assert.True(chunks.Count > 1);
        Assert.All(chunks, c => Assert.True(c.Text.Length <= 400, $"{c.Id} has {c.Text.Length} chars"));
    }
}
