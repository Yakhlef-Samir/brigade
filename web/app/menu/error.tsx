"use client";

export default function MenuError() {
  return (
    <main style={{ maxWidth: 960, margin: "0 auto", padding: "48px 24px" }}>
      <h1>The menu is unavailable</h1>
      <p>Check that MongoDB is running and seeded, and that the API is running on port 5100.</p>
    </main>
  );
}
