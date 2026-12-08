import { Link } from "react-router-dom";
import { useQuery } from "@tanstack/react-query";
import {
  AlertCircle, ArrowRight, BookOpenCheck, CircleDollarSign, FileSpreadsheet, GraduationCap, ReceiptText, Search,
  Sparkles, type LucideIcon,
} from "lucide-react";
import { useAuth } from "@/auth/AuthContext";
import { etatsApi, paiementsApi } from "@/services/api";
import { Card, ErrorBox, Spinner, Table } from "@/components/ui";
import { ModeBadge, ScalarStats, splitResponse } from "@/components/data";
import { firstDayOfMonthIso, formatAriary, formatDateTime, todayIso } from "@/lib/format";
import { getErrorMessage } from "@/lib/http";
import { MOIS, ROLE_LABEL } from "@/lib/enums";
import type { RoleUtilisateur } from "@/types/api";

const QUICK: { to: string; label: string; desc: string; icon: LucideIcon; roles: RoleUtilisateur[] }[] = [
  { to: "/paiements?nouveau=1", label: "Encaisser", desc: "Enregistrer un paiement", icon: ReceiptText, roles: ["Direction", "Caissier"] },
  { to: "/eleves?nouveau=1", label: "Nouvel élève", desc: "Créer une fiche", icon: GraduationCap, roles: ["Direction", "Secretariat"] },
  { to: "/inscriptions", label: "Inscrire", desc: "Inscription & échéances", icon: BookOpenCheck, roles: ["Direction", "Secretariat"] },
  { to: "/import", label: "Import Excel", desc: "Élèves en masse", icon: FileSpreadsheet, roles: ["Direction", "Secretariat"] },
  { to: "/situation", label: "Situation", desc: "Élève ou parent", icon: Search, roles: ["Direction", "Secretariat", "Caissier"] },
  { to: "/impayes", label: "Impayés", desc: "État des retards", icon: AlertCircle, roles: ["Direction", "Secretariat", "Caissier"] },
];

export default function DashboardPage() {
  const { user, hasRole } = useAuth();
  const now = new Date();
  const canEncaissements = hasRole("Direction", "Caissier");

  const impayes = useQuery({ queryKey: ["dashboard", "impayes"], queryFn: () => etatsApi.impayes() });
  const encaissements = useQuery({
    queryKey: ["dashboard", "encaissements"],
    queryFn: () => etatsApi.encaissements({ dateDebut: firstDayOfMonthIso(), dateFin: todayIso() }),
    enabled: canEncaissements,
  });
  const derniers = useQuery({
    queryKey: ["dashboard", "paiements"],
    queryFn: () => paiementsApi.lister({ page: 1, pageSize: 6 }),
  });

  const imp = splitResponse(impayes.data);
  const enc = splitResponse(encaissements.data);

  return (
    <div className="space-y-8">
      {/* Hero */}
      <div className="relative overflow-hidden rounded-3xl bg-navy-950 p-8 text-white shadow-xl shadow-navy-900/20">
        <div className="pointer-events-none absolute -right-20 -top-24 size-80 rounded-full bg-navy-600/40 blur-3xl" />
        <div className="pointer-events-none absolute -bottom-24 right-40 size-64 rounded-full bg-gold-500/20 blur-3xl" />
        <div className="relative flex flex-col gap-6 md:flex-row md:items-end md:justify-between">
          <div>
            <p className="inline-flex items-center gap-2 rounded-full bg-white/10 px-3 py-1 text-xs font-semibold text-gold-300">
              <Sparkles className="size-3.5" /> {user ? ROLE_LABEL[user.role] : ""}
            </p>
            <h1 className="mt-4 text-3xl font-extrabold tracking-tight">Bonjour, {user?.nomComplet?.split(" ")[0]} </h1>
            <p className="mt-1 text-navy-200">
              {now.toLocaleDateString("fr-FR", { weekday: "long", day: "numeric", month: "long", year: "numeric" })}
            </p>
          </div>
          <p className="max-w-xs text-sm text-navy-200">
            Vue d'ensemble de l'écolage — {MOIS[now.getMonth()].toLowerCase()} {now.getFullYear()}.
          </p>
        </div>
      </div>

      {/* Actions rapides */}
      <div className="grid grid-cols-2 gap-3 md:grid-cols-3 xl:grid-cols-6">
        {QUICK.filter((q) => hasRole(...q.roles)).map((q) => (
          <Link
            key={q.to}
            to={q.to}
            className="group rounded-2xl border border-slate-200/70 bg-white p-4 shadow-card transition hover:-translate-y-0.5 hover:border-navy-200 hover:shadow-lg"
          >
            <div className="flex size-10 items-center justify-center rounded-xl bg-navy-50 text-navy-700 transition group-hover:bg-navy-900 group-hover:text-gold-400">
              <q.icon className="size-5" />
            </div>
            <p className="mt-3 text-sm font-bold text-navy-950">{q.label}</p>
            <p className="text-xs text-slate-500">{q.desc}</p>
          </Link>
        ))}
      </div>

      {/* Impayés */}
      <section className="space-y-4">
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-bold text-navy-950">Impayés</h2>
          <Link to="/impayes" className="inline-flex items-center gap-1 text-sm font-semibold text-navy-600 hover:text-navy-900">
            Voir l'état <ArrowRight className="size-4" />
          </Link>
        </div>
        {impayes.isLoading ? (
          <Spinner />
        ) : impayes.error ? (
          <ErrorBox message={getErrorMessage(impayes.error)} />
        ) : imp.scalars.length ? (
          <ScalarStats entries={imp.scalars.slice(0, 4)} />
        ) : (
          <p className="text-sm text-slate-500">Aucun indicateur disponible.</p>
        )}
      </section>

      {/* Encaissements du mois */}
      {canEncaissements && (
        <section className="space-y-4">
          <div className="flex items-center justify-between">
            <h2 className="text-lg font-bold text-navy-950">Encaissements du mois</h2>
            <Link
              to="/encaissements"
              className="inline-flex items-center gap-1 text-sm font-semibold text-navy-600 hover:text-navy-900"
            >
              Journal <ArrowRight className="size-4" />
            </Link>
          </div>
          {encaissements.isLoading ? (
            <Spinner />
          ) : encaissements.error ? (
            <ErrorBox message={getErrorMessage(encaissements.error)} />
          ) : (
            <ScalarStats entries={enc.scalars.slice(0, 4)} />
          )}
        </section>
      )}

      {/* Derniers paiements */}
      <Card
        title="Derniers paiements"
        padded={false}
        actions={
          <Link to="/paiements" className="text-sm font-semibold text-navy-600 hover:text-navy-900">
            Tout voir
          </Link>
        }
      >
        {derniers.isLoading ? (
          <Spinner />
        ) : derniers.error ? (
          <div className="p-5"><ErrorBox message={getErrorMessage(derniers.error)} /></div>
        ) : !derniers.data?.items.length ? (
          <div className="flex items-center gap-3 p-6 text-sm text-slate-500">
            <CircleDollarSign className="size-5 text-slate-300" /> Aucun paiement enregistré.
          </div>
        ) : (
          <Table
            head={
              <>
                <th className="th">Reçu</th>
                <th className="th">Élève</th>
                <th className="th">Date</th>
                <th className="th">Mode</th>
                <th className="th text-right">Montant</th>
              </>
            }
          >
            {derniers.data.items.map((p) => (
              <tr key={p.id}>
                <td className="td font-mono text-xs font-semibold text-navy-800">{p.numeroRecu}</td>
                <td className="td">{p.eleveNomComplet ?? "—"}</td>
                <td className="td text-slate-500">{formatDateTime(p.datePaiementUtc ?? p.datePaiement)}</td>
                <td className="td"><ModeBadge mode={p.mode} /></td>
                <td className="td text-right font-semibold tabular-nums text-navy-950">
                  {formatAriary(p.montantTotal ?? p.montant)}
                </td>
              </tr>
            ))}
          </Table>
        )}
      </Card>
    </div>
  );
}
