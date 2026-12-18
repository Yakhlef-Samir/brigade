"use client";

import { useState } from "react";
import { askChef, knowledgeUrl, type ChefAnswer } from "@/lib/api";
import styles from "./chef.module.css";

const SUGGESTIONS = [
  "How fast must I cool cooked food?",
  "Which allergens must I declare?",
  "What temperature must a fridge hold?",
];

export function ChefChat() {
  const [question, setQuestion] = useState("");
  const [answer, setAnswer] = useState<ChefAnswer | null>(null);
  const [error, setError] = useState(false);
  const [busy, setBusy] = useState(false);

  async function ask(text: string) {
    if (!text.trim() || busy) return;
    setQuestion(text);
    setBusy(true);
    setError(false);
    try {
      setAnswer(await askChef(text));
    } catch {
      setAnswer(null);
      setError(true);
    } finally {
      setBusy(false);
    }
  }

  return (
    <>
      <form
        className={styles.form}
        onSubmit={(e) => {
          e.preventDefault();
          void ask(question);
        }}
      >
        <label htmlFor="question" className={styles.visuallyHidden}>Your question</label>
        <input
          id="question"
          type="text"
          value={question}
          onChange={(e) => setQuestion(e.target.value)}
          placeholder="Ask about hygiene, temperatures or allergens…"
          className={styles.input}
        />
        <button type="submit" className={`btn ${styles.ask}`} disabled={busy}>
          {busy ? "Thinking…" : "Ask"}
        </button>
      </form>

      <div role="group" aria-label="Example questions" className={styles.chips}>
        {SUGGESTIONS.map((s) => (
          <button key={s} type="button" className={styles.chip} disabled={busy} onClick={() => void ask(s)}>
            {s}
          </button>
        ))}
      </div>

      <div aria-live="polite" className={styles.result}>
        {error && (
          <p role="alert" className={styles.error}>
            The chef could not answer. Check that the API, MongoDB and Ollama are running.
          </p>
        )}
        {answer && (
          <article className={answer.refused ? styles.refused : styles.answer}>
            <p className={styles.text}>{answer.text}</p>
            {answer.citations.length > 0 && (
              <>
                <h2 className={styles.sourcesTitle}>Sources</h2>
                <ul className={styles.sources}>
                  {answer.citations.map((c) => (
                    <li key={c.source}>
                      <a href={knowledgeUrl(c.source)} target="_blank" rel="noreferrer">{c.source}</a>
                      <span className={styles.excerpt}>{c.excerpt}</span>
                    </li>
                  ))}
                </ul>
              </>
            )}
          </article>
        )}
      </div>
    </>
  );
}
