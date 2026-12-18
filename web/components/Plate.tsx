import type { PlateStyle } from "@/lib/plate";

export function Plate({ style, size, label }: { style: PlateStyle; size: number; label: string }) {
  return (
    <svg viewBox="0 0 200 200" width={size} height={size} role="img" aria-label={label} style={{ maxWidth: "100%", height: "auto" }}>
      <circle cx="100" cy="100" r="96" fill="#F5F5F7" />
      <circle cx="100" cy="100" r="78" fill="#fff" opacity="0.7" />
      <g transform={`rotate(${style.rot} 100 100)`}>
        <ellipse cx="100" cy="100" rx="46" ry="30" fill={style.c1} />
        <circle cx="142" cy="74" r="14" fill={style.c2} />
        <circle cx="62" cy="134" r="12" fill={style.c2} />
        <circle cx="144" cy="136" r="7" fill={style.c3} />
        <circle cx="130" cy="148" r="7" fill={style.c3} />
        <circle cx="62" cy="68" r="7" fill={style.c3} />
      </g>
    </svg>
  );
}
