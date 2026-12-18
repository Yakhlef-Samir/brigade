import { expect, test } from "@playwright/test";

test("menu_shows_blanquette_with_milk_badge", async ({ page }) => {
  await page.goto("/menu");

  const blanquette = page.getByRole("listitem").filter({ hasText: "Blanquette de veau" });
  await expect(blanquette).toBeVisible();
  await expect(blanquette.getByText("Milk", { exact: true })).toBeVisible();
  await expect(blanquette.getByText("Gluten", { exact: true })).toBeVisible();
  await expect(blanquette.getByText(/food cost 36\.7\s?%/i)).toBeVisible();
});

test("menu_shows_dish_without_allergen", async ({ page }) => {
  await page.goto("/menu");

  const lamb = page.getByRole("listitem").filter({ hasText: "Gigot d'agneau rôti" });
  await expect(lamb.getByText("No allergen")).toBeVisible();
});

test("search_narrows_the_menu_by_dish_name", async ({ page }) => {
  await page.goto("/menu");

  await page.getByLabel("Search a dish").fill("risotto");

  await expect(page.getByRole("listitem").filter({ hasText: "Risotto aux champignons" })).toBeVisible();
  await expect(page.getByRole("listitem").filter({ hasText: "Blanquette de veau" })).toHaveCount(0);
});

test("search_with_no_match_shows_a_message", async ({ page }) => {
  await page.goto("/menu");

  await page.getByLabel("Search a dish").fill("zzz");

  await expect(page.getByText("No dish matches")).toBeVisible();
});

test("filter_no_allergen_keeps_only_dishes_without_allergen", async ({ page }) => {
  await page.goto("/menu");

  const filter = page.getByRole("button", { name: "No allergen" });
  await filter.click();

  await expect(filter).toHaveAttribute("aria-pressed", "true");
  await expect(page.getByRole("listitem").filter({ hasText: "Gigot d'agneau rôti" })).toBeVisible();
  await expect(page.getByRole("listitem").filter({ hasText: "Blanquette de veau" })).toHaveCount(0);
});

test("filter_high_food_cost_keeps_dishes_above_35_percent", async ({ page }) => {
  await page.goto("/menu");

  await page.getByRole("button", { name: "Food cost over 35 %" }).click();

  await expect(page.getByRole("listitem").filter({ hasText: "Blanquette de veau" })).toBeVisible();
  await expect(page.getByRole("listitem").filter({ hasText: "Tarte aux noix" })).toHaveCount(0);
});

test("hero_features_the_dish_with_most_allergens", async ({ page }) => {
  await page.goto("/menu");

  await expect(page.getByRole("img", { name: /Blanquette de veau/ }).first()).toBeVisible();
  await expect(page.getByRole("heading", { level: 1 })).toBeVisible();
});
