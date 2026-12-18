"use client";

export default function MenuError() {
  return (
    <main className="container" style={{ paddingBlock: 72 }}>
      <h2>The menu is unavailable</h2>
      <p>Check that MongoDB is running and seeded, and that the API is running on port 5100.</p>
    </main>
  );
}
