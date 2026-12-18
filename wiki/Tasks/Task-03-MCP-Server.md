# Task 3 — MCP server

Back to [[00-Overview]]. Decisions: [[Decisions]]. Previous: [[Task-02-Domain-Menu]].

## Demoable

- `dotnet run --project src/Brigade.Mcp` starts an MCP server on stdio. Any MCP client can call `get_recipe`, `list_stock`, `get_allergens` and `get_food_cost`.
- `npx @modelcontextprotocol/inspector dotnet run --project src/Brigade.Mcp` gives a web UI to try the tools.
- Example: `get_allergens("blanquette")` returns Gluten, Eggs, Milk, Sulphites (the sauce sub-recipe counts); `get_recipe("ghost")` returns a readable error.

## How it fits together

- Application: four queries and handlers in `Kitchen/KitchenQueries.cs`.
- Mcp: `KitchenTools` (the tools) and `Program.cs` (stdio host, MongoDB, handlers).
- The agent of Task 6 will call these same tools.

## Review

No critical finding. Fixed: the unknown-id error lists the valid recipe ids (an agent cannot discover them otherwise), README now says to build first and how to change the MongoDB connection string. Deferred: a `list_recipes` tool, richer tool descriptions, friendlier errors when MongoDB is down.
