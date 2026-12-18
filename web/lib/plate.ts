// Decorative plate colours: a stable pick per dish id, taken from the design palette.
export type PlateStyle = { bg: string; c1: string; c2: string; c3: string; rot: number };

const PALETTE: PlateStyle[] = [
  { bg: "#F0B323", c1: "#C9591E", c2: "#2F6B4F", c3: "#8E1F3F", rot: 0 },
  { bg: "#8E1F3F", c1: "#5A2A1E", c2: "#E39A4A", c3: "#2F6B4F", rot: 40 },
  { bg: "#9CC5A1", c1: "#F0D98A", c2: "#2F6B4F", c3: "#F5F5F7", rot: 80 },
  { bg: "#E8B4B8", c1: "#E39A4A", c2: "#F0D98A", c3: "#8E1F3F", rot: 120 },
  { bg: "#2F6B4F", c1: "#E39A4A", c2: "#F0B323", c3: "#F5F5F7", rot: 20 },
  { bg: "#DDE5D3", c1: "#F2E6C9", c2: "#E39A4A", c3: "#2F6B4F", rot: 200 },
  { bg: "#F0B323", c1: "#F7D26A", c2: "#2F6B4F", c3: "#8E1F3F", rot: 60 },
  { bg: "#5A2A1E", c1: "#2B1410", c2: "#E8B4B8", c3: "#F0B323", rot: 150 },
];

export function plateFor(id: string): PlateStyle {
  let hash = 0;
  for (const char of id) hash = (hash * 31 + char.charCodeAt(0)) >>> 0;
  return PALETTE[hash % PALETTE.length];
}
