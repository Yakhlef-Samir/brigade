import Link from "next/link";
import styles from "./SiteNav.module.css";

export function SiteNav() {
  return (
    <header className={styles.bar}>
      <nav className={`container ${styles.inner}`} aria-label="Main">
        <Link href="/menu" className={styles.logo}>Brigade</Link>
        <div className={styles.links}>
          <Link href="/menu" className={styles.link}>Menu</Link>
          <Link href="/chef" className={styles.link}>Chef AI</Link>
        </div>
      </nav>
    </header>
  );
}
