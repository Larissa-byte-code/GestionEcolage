const nf = new Intl.NumberFormat("fr-FR", { maximumFractionDigits: 0 });

export const formatAriary = (n?: number | null) =>
  n === undefined || n === null || Number.isNaN(Number(n)) ? "—" : `${nf.format(Number(n))} Ar`;

export const formatNumber = (n?: number | null) => (n === undefined || n === null ? "—" : nf.format(n));

/** DateOnly "2026-09-01" → "01/09/2026" (sans décalage de fuseau) */
export function formatDate(iso?: string | null) {
  if (!iso) return "—";
  const m = /^(\d{4})-(\d{2})-(\d{2})/.exec(iso);
  if (!m) return iso;
  return `${m[3]}/${m[2]}/${m[1]}`;
}

/** DateTime UTC ISO → date + heure locale */
export function formatDateTime(iso?: string | null) {
  if (!iso) return "—";
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return iso;
  return d.toLocaleString("fr-FR", { dateStyle: "short", timeStyle: "short" });
}

export const todayIso = () => {
  const d = new Date();
  const p = (x: number) => String(x).padStart(2, "0");
  return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}`;
};

export const firstDayOfMonthIso = () => todayIso().slice(0, 8) + "01";

/** "nombreEcheancesEnRetard" → "Nombre echeances en retard" */
export function humanize(key: string) {
  const s = key
    .replace(/Utc$/, "")
    .replace(/([a-z0-9])([A-Z])/g, "$1 $2")
    .replace(/_/g, " ")
    .toLowerCase();
  return s.charAt(0).toUpperCase() + s.slice(1);
}

const MONEY_HINT = /(montant|total|reste|paye|du$|impaye|especes|mobile|encaiss|solde|somme)/i;
const COUNT_HINT = /^(nombre|nb|count|effectif)|count$/i;

export function isMoneyKey(key: string) {
  return MONEY_HINT.test(key) && !COUNT_HINT.test(key);
}

/** Formatage générique d'une valeur selon sa clé */
export function formatValue(key: string, v: unknown): string {
  if (v === null || v === undefined || v === "") return "—";
  if (typeof v === "boolean") return v ? "Oui" : "Non";
  if (typeof v === "number") return isMoneyKey(key) ? formatAriary(v) : formatNumber(v);
  if (typeof v === "string") {
    if (/^\d{4}-\d{2}-\d{2}T/.test(v)) return formatDateTime(v);
    if (/^\d{4}-\d{2}-\d{2}$/.test(v)) return formatDate(v);
    return v;
  }
  if (Array.isArray(v)) return `${v.length} élément(s)`;
  return JSON.stringify(v);
}
