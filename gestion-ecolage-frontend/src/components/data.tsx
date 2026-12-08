/* Composants d'affichage de données : tables auto, KPIs, situation financière, badges métier. */
import { AlertTriangle, CalendarClock, CheckCircle2, Wallet } from "lucide-react";
import { Badge, EmptyState, StatCard, Table } from "./ui";
import { formatAriary, formatValue, humanize, isMoneyKey } from "@/lib/format";
import { MODE_LABEL, STATUT_LABEL } from "@/lib/enums";
import type { ModePaiement, SituationFinanciereResponse, StatutEcheance } from "@/types/api";

type Row = Record<string, unknown>;

/** Table générique : colonnes déduites des clés des objets (utile pour les DTO d'états / import / audit). */
export function AutoTable({
  rows, hidden = [], emptyLabel = "Aucune donnée",
}: { rows: Row[]; hidden?: string[]; emptyLabel?: string }) {
  if (!rows?.length) return <EmptyState title={emptyLabel} />;
  const cols = Array.from(
    rows.slice(0, 20).reduce<Set<string>>((acc, r) => {
      Object.entries(r).forEach(([k, v]) => {
        if (!hidden.includes(k) && (v === null || typeof v !== "object" || Array.isArray(v))) acc.add(k);
      });
      return acc;
    }, new Set()),
  );
  return (
    <Table head={cols.map((c) => <th key={c} className="th">{humanize(c)}</th>)}>
      {rows.map((r, i) => (
        <tr key={(r.id as string) ?? i}>
          {cols.map((c) => (
            <td key={c} className={isMoneyKey(c) ? "td text-right font-semibold tabular-nums text-navy-900" : "td"}>
              {c.toLowerCase().includes("statut") && typeof r[c] === "string" ? (
                <StatutBadge statut={r[c] as StatutEcheance} />
              ) : c.toLowerCase() === "mode" && typeof r[c] === "string" ? (
                <ModeBadge mode={r[c] as ModePaiement} />
              ) : Array.isArray(r[c]) ? (
                (r[c] as unknown[]).map((x) => (typeof x === "object" ? JSON.stringify(x) : String(x))).join(", ")
              ) : (
                formatValue(c, r[c])
              )}
            </td>
          ))}
        </tr>
      ))}
    </Table>
  );
}

/** Sépare un objet de réponse en scalaires (KPIs) et tableaux (tables). */
export function splitResponse(data: Row | undefined) {
  const scalars: [string, unknown][] = [];
  const arrays: [string, Row[]][] = [];
  if (!data) return { scalars, arrays };
  for (const [k, v] of Object.entries(data)) {
    if (Array.isArray(v)) arrays.push([k, v as Row[]]);
    else if (v === null || typeof v !== "object") scalars.push([k, v]);
    else
      // objet imbriqué (ex: totaux) → on aplatit ses scalaires
      for (const [k2, v2] of Object.entries(v as Row)) if (typeof v2 !== "object") scalars.push([`${k}.${k2}`, v2]);
  }
  return { scalars, arrays };
}

export function ScalarStats({ entries }: { entries: [string, unknown][] }) {
  if (!entries.length) return null;
  return (
    <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
      {entries.map(([k, v]) => {
        const key = k.split(".").pop()!;
        const money = typeof v === "number" && isMoneyKey(key);
        return (
          <StatCard
            key={k}
            label={humanize(key)}
            value={formatValue(key, v)}
            tone={/impaye|reste|retard/i.test(key) ? "red" : money ? "gold" : "navy"}
          />
        );
      })}
    </div>
  );
}

export function SituationView({ s }: { s: SituationFinanciereResponse }) {
  const pct = s.totalDu > 0 ? Math.min(100, Math.round((s.totalPaye / s.totalDu) * 100)) : 0;
  return (
    <div className="space-y-5">
      <div className="rounded-2xl bg-gradient-to-br from-navy-900 via-navy-800 to-navy-700 p-6 text-white shadow-lg">
        <p className="text-xs font-semibold uppercase tracking-widest text-navy-200">
          Année {s.anneeScolaireLibelle}
        </p>
        <p className="mt-2 text-sm text-navy-200">Reste à payer</p>
        <p className="text-3xl font-extrabold tracking-tight text-gold-400">{formatAriary(s.resteAPayer)}</p>
        <div className="mt-5 h-2 overflow-hidden rounded-full bg-white/15">
          <div className="h-full rounded-full bg-gold-400 transition-all" style={{ width: `${pct}%` }} />
        </div>
        <p className="mt-2 text-xs text-navy-200">
          {pct}% réglé · {formatAriary(s.totalPaye)} payés sur {formatAriary(s.totalDu)}
        </p>
      </div>
      <div className="grid gap-4 sm:grid-cols-2">
        <StatCard label="Total dû" value={formatAriary(s.totalDu)} icon={Wallet} />
        <StatCard label="Total payé" value={formatAriary(s.totalPaye)} icon={CheckCircle2} tone="green" />
        <StatCard label="Échéances impayées" value={s.nombreEcheancesImpayees} icon={CalendarClock} tone="gold" />
        <StatCard label="Échéances en retard" value={s.nombreEcheancesEnRetard} icon={AlertTriangle} tone="red" />
      </div>
    </div>
  );
}

export function StatutBadge({ statut, retard }: { statut: StatutEcheance; retard?: boolean }) {
  if (statut === "Payee") return <Badge tone="green" dot>{STATUT_LABEL.Payee}</Badge>;
  if (statut === "Annulee") return <Badge tone="slate" dot>{STATUT_LABEL.Annulee}</Badge>;
  if (statut === "Impayee") return <Badge tone={retard ? "red" : "amber"} dot>{retard ? "En retard" : "Impayée"}</Badge>;
  return <Badge tone="slate">{String(statut)}</Badge>;
}

export function ModeBadge({ mode }: { mode: ModePaiement }) {
  return mode === "MobileMoney" ? <Badge tone="sky">{MODE_LABEL.MobileMoney}</Badge> : <Badge tone="gold">{MODE_LABEL[mode] ?? mode}</Badge>;
}
