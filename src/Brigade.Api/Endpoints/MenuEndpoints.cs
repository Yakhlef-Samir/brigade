using Brigade.Application;
using Brigade.Application.Menu;

namespace Brigade.Api.Endpoints;

public static class MenuEndpoints
{
    public static void MapMenuEndpoints(this IEndpointRouteBuilder app) =>
        app.MapGet("/api/menu", async (IQueryHandler<ListMenuQuery, IReadOnlyList<MenuItemDto>> handler, CancellationToken ct) =>
            Results.Ok(await handler.HandleAsync(new ListMenuQuery(), ct)));
}
