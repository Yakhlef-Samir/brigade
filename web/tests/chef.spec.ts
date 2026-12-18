import { expect, test, type Page } from "@playwright/test";

// The language model is not under test here (the .NET tests cover the answers): the browser gets a canned reply.
const reply = (page: Page, body: object, status = 200) =>
  page.route("**/api/chat", (route) =>
    route.fulfill({ status, json: body, headers: { "access-control-allow-origin": "*" } }),
  );

test("chef_answers_with_source_link", async ({ page }) => {
  await reply(page, {
    text: "Cool it from 63 °C to below 10 °C within 90 minutes [1].",
    citations: [{ source: "cooling.md", excerpt: "Cooked food must be cooled within 90 minutes." }],
    refused: false,
  });
  await page.goto("/chef");

  await page.getByLabel("Your question").fill("How fast must I cool cooked food?");
  await page.getByRole("button", { name: "Ask" }).click();

  await expect(page.getByText("within 90 minutes [1]")).toBeVisible();
  const source = page.getByRole("link", { name: "cooling.md" });
  await expect(source).toHaveAttribute("href", /\/api\/knowledge\/cooling\.md$/);
  await expect(source).toHaveAttribute("target", "_blank");
});

test("chef_shows_a_refusal_without_sources", async ({ page }) => {
  await reply(page, { text: "I can only answer questions about kitchen hygiene and allergens.", citations: [], refused: true });
  await page.goto("/chef");

  await page.getByLabel("Your question").fill("Capital of France?");
  await page.getByRole("button", { name: "Ask" }).click();

  await expect(page.getByText("I can only answer questions about kitchen hygiene")).toBeVisible();
  await expect(page.getByRole("link", { name: /\.md$/ })).toHaveCount(0);
});

test("chef_clicking_a_suggestion_asks_it", async ({ page }) => {
  let asked = "";
  await page.route("**/api/chat", async (route) => {
    asked = route.request().postDataJSON().question;
    await route.fulfill({ json: { text: "Answer", citations: [], refused: false }, headers: { "access-control-allow-origin": "*" } });
  });
  await page.goto("/chef");

  await page.getByRole("button", { name: "Which allergens must I declare?" }).click();

  await expect(page.getByText("Answer", { exact: true })).toBeVisible();
  expect(asked).toBe("Which allergens must I declare?");
});

test("chef_shows_a_message_when_the_api_fails", async ({ page }) => {
  await reply(page, { error: "boom" }, 500);
  await page.goto("/chef");

  await page.getByLabel("Your question").fill("Anything");
  await page.getByRole("button", { name: "Ask" }).click();

  await expect(page.getByRole("alert").filter({ hasText: "could not answer" })).toBeVisible();
});
