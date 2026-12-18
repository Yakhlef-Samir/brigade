# Task 2 — Domain, seed data, Menu screen

Back to [[00-Overview]]. Decisions: [[Decisions]]. Previous: [[Task-01-Foundations]].

## Demoable

- `http://localhost:3100/menu`: hero, featured dish, search and filters, dish tiles with food cost and allergen badges. The blanquette shows Milk and Gluten because its sauce sub-recipe contains them.
- `GET http://localhost:5100/api/menu` returns the same data as JSON.
- In Compass (`mongodb://localhost:27017/?directConnection=true`), database `brigade`: collections `ingredients`, `recipes`, `suppliers`, `menu`, `stock`.

## How it fits together (onion + CQRS)

- Domain: `Allergen`, `Ingredient`, `Recipe`, `AllergenService`, `CostService`. No dependency.
- Application: `IKitchenRepository`, `ListMenuQuery` and its handler (a query reads state, never changes it).
- Infrastructure: `MongoKitchenRepository`, `SeedCatalog` (the fictional dataset), `MongoSeeder`.
- Api: `GET /api/menu` calls the handler. Web: `web/lib/api.ts` is the typed client.
- `tools/SeedGenerator` writes `data/seed/seed-v2.json`; `-- import` loads it into MongoDB.

## Choices that differ from the plan

See the Task 2 rulings in [[Decisions]].
