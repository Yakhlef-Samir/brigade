"use client";

import { useState } from "react";
import { Plate } from "@/components/Plate";
import type { MenuItem } from "@/lib/api";
import { plateFor } from "@/lib/plate";
import styles from "./menu.module.css";

const FILTERS = [
  { id: "all", label: "All", keep: () => true },
  { id: "none", label: "No allergen", keep: (d: MenuItem) => d.allergens.length === 0 },
  { id: "low", label: "Food cost under 20 %", keep: (d: MenuItem) => d.foodCostPercent < 20 },
  { id: "high", label: "Food cost over 35 %", keep: (d: MenuItem) => d.foodCostPercent > 35 },
];

export function MenuExplorer({ menu }: { menu: MenuItem[] }) {
  const [filter, setFilter] = useState("all");
  const [query, setQuery] = useState("");

  const keep = FILTERS.find((f) => f.id === filter)!.keep;
  const text = query.trim().toLowerCase();
  const shown = menu.filter((d) => keep(d) && (!text || d.name.toLowerCase().includes(text)));

  return (
    <>
      <div className={styles.controls}>
        <label htmlFor="q" className={styles.visuallyHidden}>Search a dish</label>
        <input
          id="q"
          type="search"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          placeholder="Search a dish…"
          className={styles.search}
        />
        <div role="group" aria-label="Filter the menu" className={styles.chips}>
          {FILTERS.map((f) => (
            <button
              key={f.id}
              type="button"
              aria-pressed={filter === f.id}
              onClick={() => setFilter(f.id)}
              className={filter === f.id ? styles.chipOn : styles.chip}
            >
              {f.label}
            </button>
          ))}
        </div>
      </div>

      {shown.length === 0 && (
        <p className={styles.empty}>No dish matches. Try another word or choose &ldquo;All&rdquo;.</p>
      )}

      <ul className={styles.list}>
        {shown.map((item) => {
          const plate = plateFor(item.id);
          return (
            <li key={item.id} className={styles.card}>
              <div className={styles.tile} style={{ background: plate.bg }}>
                <Plate style={plate} size={170} label={item.name} />
              </div>
              <div className={styles.body}>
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
              </div>
            </li>
          );
        })}
      </ul>
    </>
  );
}
