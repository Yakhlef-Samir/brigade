import { Suspense } from "react";
import { connection } from "next/server";
import { getMenu } from "@/lib/api";
import styles from "./menu.module.css";

export const metadata = { title: "Menu · Brigade" };

export default function MenuPage() {
  return (
    <main className={styles.section}>
      <div className="container">
        <h1>This week&apos;s menu</h1>
        <p className={styles.lead}>Food cost and allergens per dish. Allergens from sub-recipes are included.</p>
        <Suspense fallback={<p>Loading the menu…</p>}>
          <MenuList />
        </Suspense>
      </div>
    </main>
  );
}

async function MenuList() {
  await connection();
  const menu = await getMenu();

  return (
    <ul className={styles.list}>
      {menu.map((item) => (
        <li key={item.id} className={styles.card}>
          <h3>{item.name}</h3>
          <p className={item.foodCostPercent > 35 ? styles.costHigh : styles.cost}>
            Food cost {item.foodCostPercent.toFixed(1)} %
          </p>
          <div className={styles.badges}>
            {item.allergens.length === 0 ? (
              <span className={styles.none}>No allergen</span>
            ) : (
              item.allergens.map((a) => (
                <span key={a} className={styles.badge}>{a}</span>
              ))
            )}
          </div>
        </li>
      ))}
    </ul>
  );
}
