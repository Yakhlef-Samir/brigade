export type Allergen =
  | "Gluten" | "Crustaceans" | "Eggs" | "Fish" | "Peanuts" | "Soybeans" | "Milk"
  | "Nuts" | "Celery" | "Mustard" | "Sesame" | "Sulphites" | "Lupin" | "Molluscs";

export type MenuItem = {
  id: string;
  name: string;
  foodCostPercent: number;
  allergens: Allergen[];
};

export type Citation = { source: string; excerpt: string };
export type ChefAnswer = { text: string; citations: Citation[]; refused: boolean };

// Server components read API_URL; the chat runs in the browser and reads NEXT_PUBLIC_API_URL.
const API_URL = process.env.API_URL ?? "http://localhost:5100";
const PUBLIC_API_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5100";

async function get<T>(path: string): Promise<T> {
  const response = await fetch(`${API_URL}${path}`, { cache: "no-store" });
  if (!response.ok) throw new Error(`GET ${path} failed with ${response.status}`);
  return response.json() as Promise<T>;
}

export const getMenu = () => get<MenuItem[]>("/api/menu");

export const knowledgeUrl = (source: string) => `${PUBLIC_API_URL}/api/knowledge/${encodeURIComponent(source)}`;

export async function askChef(question: string): Promise<ChefAnswer> {
  const response = await fetch(`${PUBLIC_API_URL}/api/chat`, {
    method: "POST",
    headers: { "content-type": "application/json" },
    body: JSON.stringify({ question }),
    signal: AbortSignal.timeout(90_000), // a hung model must not leave "Thinking…" for ever
  });
  if (!response.ok) throw new Error(`POST /api/chat failed with ${response.status}`);
  return response.json() as Promise<ChefAnswer>;
}
