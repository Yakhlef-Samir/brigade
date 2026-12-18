export type Allergen =
  | "Gluten" | "Crustaceans" | "Eggs" | "Fish" | "Peanuts" | "Soybeans" | "Milk"
  | "Nuts" | "Celery" | "Mustard" | "Sesame" | "Sulphites" | "Lupin" | "Molluscs";

export type MenuItem = {
  id: string;
  name: string;
  foodCostPercent: number;
  allergens: Allergen[];
};

const API_URL = process.env.API_URL ?? "http://localhost:5100";

async function get<T>(path: string): Promise<T> {
  const response = await fetch(`${API_URL}${path}`, { cache: "no-store" });
  if (!response.ok) throw new Error(`GET ${path} failed with ${response.status}`);
  return response.json() as Promise<T>;
}

export const getMenu = () => get<MenuItem[]>("/api/menu");
