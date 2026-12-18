import { ChefChat } from "./ChefChat";
import styles from "./chef.module.css";

export const metadata = { title: "Chef AI · Brigade" };

export default function ChefPage() {
  return (
    <main className={styles.page}>
      <div className="container">
        <h1>Ask the rulebook.</h1>
        <p className={styles.lead}>
          Hygiene, temperatures and allergens, answered from the kitchen&apos;s own rules. Every answer shows its sources, and off-topic questions are refused.
        </p>
        <ChefChat />
      </div>
    </main>
  );
}
