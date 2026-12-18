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

  const lamb = page.getByRole("listitem").filter({ hasText: "Roast leg of lamb" });
  await expect(lamb.getByText("No allergen")).toBeVisible();
});
