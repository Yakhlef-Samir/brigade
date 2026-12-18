import { Suspense } from "react";
import { connection } from "next/server";
import { Plate } from "@/components/Plate";
import { getMenu, type MenuItem } from "@/lib/api";
import { plateFor } from "@/lib/plate";
import { MenuExplorer } from "./MenuExplorer";
import styles from "./menu.module.css";

export const metadata = { title: "Menu · Brigade" };

export default function MenuPage() {
  return (
    <main>
      <section className={`container ${styles.hero}`}>
        <div className={styles.heroText}>
          <h1>Know every plate before it leaves the pass.</h1>
          <p className={styles.lead}>
            Food cost and allergens for every dish, worked out from the recipes. Sub-recipes included, nothing missed.
          </p>
          <a href="#menu" className={`btn ${styles.cta}`}>See the menu</a>
        </div>
      </section>
      <Suspense fallback={<p className="container">Loading the menu…</p>}>
        <MenuContent />
      </Suspense>
      <section className={styles.band}>
        <div className="container">
          <h2>Every allergen, traced to its source.</h2>
          <p>
            A dish inherits the allergens of every sub-recipe it uses. Food cost adds up the same way, ingredient by ingredient.
          </p>
        </div>
      </section>
      <footer className={`container ${styles.footer}`}>
        <span className={styles.footerLogo}>Brigade</span>
        <span>A fictional kitchen. All the data is made up.</span>
      </footer>
    </main>
  );
}

async function MenuContent() {
  await connection();
  const menu = await getMenu();
  const featured = menu.reduce<MenuItem | null>((best, d) => (!best || d.allergens.length > best.allergens.length ? d : best), null);

  return (
    <>
      {featured && (
        <section className={`container ${styles.featuredWrap}`}>
          <div className={styles.featured}>
            <Plate style={plateFor(featured.id)} size={320} label={`Plate of ${featured.name}`} />
            <div>
              <p className={styles.featuredName}>{featured.name}</p>
              <p className={styles.featuredMeta}>
                {featured.allergens.length} allergens to flag. Food cost {featured.foodCostPercent.toFixed(1)} %.
              </p>
            </div>
          </div>
        </section>
      )}
      <section id="menu" className={styles.section}>
        <div className="container">
          <h2>What&apos;s on the menu?</h2>
          <MenuExplorer menu={menu} />
        </div>
      </section>
    </>
  );
}
