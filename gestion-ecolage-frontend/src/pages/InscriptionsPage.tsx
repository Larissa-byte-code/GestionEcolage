import { useState, type FormEvent } from "react";
import { Link, useSearchParams } from "react-router-dom";
import { useQuery } from "@tanstack/react-query";
import { ArrowLeftRight, BookOpenCheck, CalendarPlus, ReceiptText, Search } from "lucide-react";
import { inscriptionsApi } from "@/services/api";
import { useApiMutation } from "@/hooks/useApiMutation";
import { useAuth } from "@/auth/AuthContext";
import { Button, Card, EmptyState, ErrorBox, Field, Modal, PageHeader, Spinner, StatCard, Table } from "@/components/ui";
import { ClasseSelect } from "@/components/pickers";
import { StatutBadge } from "@/components/data";
import { InscriptionForm } from "@/components/forms";
import { formatAriary, formatDate } from "@/lib/format";
import { getErrorMessage } from "@/lib/http";
import { MOIS } from "@/lib/enums";
import type { EcheanceResponse } from "@/types/api";

function libelleEcheance(e: EcheanceResponse) {
  if (e.libelle) return e.libelle;
  if (typeof e.mois === "number") return `${MOIS[e.mois - 1] ?? e.mois}${e.annee ? ` ${e.annee}` : ""}`;
  if (typeof e.mois === "string") return e.mois;
  return `Échéance #${e.id}`;
}
const dateEcheance = (e: EcheanceResponse) => (e.dateEcheance ?? e.dateLimite ?? e.dateExigibilite) as string | undefined;
const montantEcheance = (e: EcheanceResponse) => (e.montant ?? e.montantDu) as number | undefined;

function ChangerClasseModal({ id, open, onClose }: { id: number; open: boolean; onClose: () => void }) {
  const [classeId, setClasseId] = useState("");
  const [motif, setMotif] = useState("");
  const m = useApiMutation(() => inscriptionsApi.changerClasse(id, { nouvelleClasseId: Number(classeId), motif }), {
    invalidate: [["inscription", String(id)], ["classes"]],
    success: (i) => `Élève transféré${i.classeNom ? ` en ${i.classeNom}` : ""}`,
    onSuccess: () => { setClasseId(""); setMotif(""); onClose(); },
  });
  const submit = (e: FormEvent) => { e.preventDefault(); m.mutate(undefined); };
  return (
    <Modal
      open={open}
      onClose={onClose}
      title="Changer de classe"
      description="Le changement est enregistré dans l'historique de l'inscription."
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>Annuler</Button>
          <Button form="chg-form" type="submit" loading={m.isPending} disabled={!classeId || !motif.trim()}>Transférer</Button>
        </>
      }
    >
      <form id="chg-form" onSubmit={submit} className="space-y-4">
        <Field label="Nouvelle classe" required>
          <ClasseSelect value={classeId} onChange={setClasseId} allowEmpty={false} />
        </Field>
        <Field label="Motif" required>
          <textarea className="input min-h-24" required value={motif} onChange={(e) => setMotif(e.target.value)} placeholder="Rééquilibrage des effectifs" />
        </Field>
      </form>
    </Modal>
  );
}

export default function InscriptionsPage() {
  const { hasRole } = useAuth();
  const [params, setParams] = useSearchParams();
  const currentId = params.get("id") ?? "";
  const [saisie, setSaisie] = useState(currentId);
  const [chgOpen, setChgOpen] = useState(false);

  const ech = useQuery({
    queryKey: ["inscription", currentId, "echeances"],
    queryFn: () => inscriptionsApi.echeances(currentId),
    enabled: !!currentId,
  });

  const gen = useApiMutation(() => inscriptionsApi.genererEcheances(currentId), {
    invalidate: [["inscription", currentId]],
    success: (l) => `${l.length} mensualités générées`,
  });

  const open = (id: string) => {
    setSaisie(id);
    setParams(id ? { id } : {});
  };

  const list = ech.data ?? [];
  const totalDu = list.filter((e) => e.statut !== "Annulee").reduce((s, e) => s + (montantEcheance(e) ?? 0), 0);
  const totalPaye = list.filter((e) => e.statut === "Payee").reduce((s, e) => s + (montantEcheance(e) ?? 0), 0);
  const impayees = list.filter((e) => e.statut === "Impayee").length;

  return (
    <>
      <PageHeader icon={BookOpenCheck} title="Inscriptions & échéances" subtitle="Inscrire un élève, générer ses 10 mensualités (sept. → juin, payables le 5) et suivre leur statut." />

      <div className="grid gap-6 xl:grid-cols-[420px_1fr]">
        <Card title="Nouvelle inscription">
          <InscriptionForm onDone={(i) => open(String(i.id))} />
        </Card>

        <div className="space-y-6">
          <Card title="Gérer une inscription">
            <form
              className="flex gap-2"
              onSubmit={(e) => {
                e.preventDefault();
                open(saisie.trim());
              }}
            >
              <input className="input" type="number" min={1} placeholder="N° d'inscription (ex. 12)" value={saisie} onChange={(e) => setSaisie(e.target.value)} />
              <Button type="submit" icon={Search}>Ouvrir</Button>
            </form>
            <p className="mt-2 text-xs text-slate-400">
              Astuce : le n° d'inscription est visible dans la liste des élèves d'une classe.
            </p>
          </Card>

          {currentId && (
            <Card
              title={`Inscription #${currentId}`}
              padded={false}
              actions={
                <div className="flex flex-wrap gap-2">
                  <Button size="sm" variant="secondary" icon={ArrowLeftRight} onClick={() => setChgOpen(true)}>Changer de classe</Button>
                  <Button size="sm" variant="secondary" icon={CalendarPlus} loading={gen.isPending} onClick={() => gen.mutate(undefined)}>Générer les échéances</Button>
                  {hasRole("Direction", "Caissier") && (
                    <Link to={`/paiements?nouveau=1&inscriptionId=${currentId}`}>
                      <Button size="sm" variant="gold" icon={ReceiptText}>Encaisser</Button>
                    </Link>
                  )}
                </div>
              }
            >
              {ech.isLoading ? (
                <Spinner />
              ) : ech.error ? (
                <div className="p-5"><ErrorBox message={getErrorMessage(ech.error)} /></div>
              ) : !list.length ? (
                <EmptyState
                  icon={CalendarPlus}
                  title="Aucune échéance"
                  description="Le tarif du cycle n'était peut-être pas configuré lors de l'inscription. Configure-le puis génère les mensualités."
                  action={<Button icon={CalendarPlus} loading={gen.isPending} onClick={() => gen.mutate(undefined)}>Générer les 10 mensualités</Button>}
                />
              ) : (
                <>
                  <div className="grid gap-4 border-b border-slate-100 p-5 sm:grid-cols-3">
                    <StatCard label="Total dû" value={formatAriary(totalDu)} />
                    <StatCard label="Payé" value={formatAriary(totalPaye)} tone="green" />
                    <StatCard label="Mensualités impayées" value={impayees} tone="red" />
                  </div>
                  <Table
                    head={
                      <>
                        <th className="th">Mensualité</th>
                        <th className="th">Échéance</th>
                        <th className="th text-right">Montant</th>
                        <th className="th">Statut</th>
                      </>
                    }
                  >
                    {list.map((e) => (
                      <tr key={e.id}>
                        <td className="td font-semibold text-navy-950">{libelleEcheance(e)}</td>
                        <td className="td">{formatDate(dateEcheance(e))}</td>
                        <td className="td text-right tabular-nums">{formatAriary(montantEcheance(e))}</td>
                        <td className="td"><StatutBadge statut={e.statut} retard={!!e.estEnRetard} /></td>
                      </tr>
                    ))}
                  </Table>
                </>
              )}
            </Card>
          )}
        </div>
      </div>

      {currentId && <ChangerClasseModal id={Number(currentId)} open={chgOpen} onClose={() => setChgOpen(false)} />}
    </>
  );
}
