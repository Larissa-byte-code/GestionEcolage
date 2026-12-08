import { useEffect, useState, type FormEvent } from "react";
import { useSearchParams } from "react-router-dom";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import { Ban, Banknote, FileDown, Plus, ReceiptText, Smartphone } from "lucide-react";
import { anneesApi, classesApi, listerToutesLesPages, paiementsApi } from "@/services/api";
import { useApiMutation, safeDownload } from "@/hooks/useApiMutation";
import { useAuth } from "@/auth/AuthContext";
import { Can } from "@/auth/guards";
import {
  Badge, Button, Card, EmptyState, ErrorBox, Field, IconButton, Modal, PageHeader, Pagination, Spinner, Table,
} from "@/components/ui";
import { ClasseSelect } from "@/components/pickers";
import { ModeBadge } from "@/components/data";
import { formatAriary, formatDateTime } from "@/lib/format";
import { getErrorMessage } from "@/lib/http";
import type { EleveClasseResponse, ModePaiement, PaiementResponse } from "@/types/api";

interface EleveInscritOption {
  inscriptionId: number;
  nomComplet: string;
  classeNom: string;
  anneeScolaireLibelle: string;
  parentPrincipalNomComplet: string | null;
}

async function listerElevesInscrits(toutesLesAnnees: boolean): Promise<EleveInscritOption[]> {
  const classes = toutesLesAnnees
    ? (
      await Promise.all(
        (await anneesApi.lister()).map(async (annee) => {
          const page = await listerToutesLesPages((page, pageSize) =>
            classesApi.lister({ anneeScolaireId: annee.id, page, pageSize }),
          );
          return page.items.map((classe) => ({ ...classe, anneeScolaireLibelle: annee.libelle }));
        }),
      )
    ).flat()
    : (
      await listerToutesLesPages((page, pageSize) => classesApi.lister({ page, pageSize }))
    ).items.map((classe) => ({
      ...classe,
      anneeScolaireLibelle: classe.anneeScolaireLibelle ?? `Année #${classe.anneeScolaireId}`,
    }));

  const elevesParClasse = await Promise.all(
    classes.map(async (classe) => {
      const eleves: EleveClasseResponse[] = await classesApi.eleves(classe.id);
      return eleves.map((eleve) => ({
        inscriptionId: eleve.inscriptionId,
        nomComplet: `${eleve.nom} ${eleve.prenom}`,
        classeNom: classe.nom,
        anneeScolaireLibelle: classe.anneeScolaireLibelle,
        parentPrincipalNomComplet: eleve.parentPrincipalNomComplet ?? null,
      }));
    }),
  );

  return elevesParClasse.flat().sort((a, b) => a.nomComplet.localeCompare(b.nomComplet, "fr"));
}

function EncaisserModal({ open, onClose, inscriptionInitiale }: { open: boolean; onClose: () => void; inscriptionInitiale: string }) {
  const { hasRole } = useAuth();
  const direction = hasRole("Direction");
  const peutListerClasses = hasRole("Direction", "Secretariat");
  const [inscriptionId, setInscriptionId] = useState(inscriptionInitiale);
  const [nombreMois, setNombreMois] = useState(1);
  const [mode, setMode] = useState<ModePaiement>("Especes");
  const [reference, setReference] = useState("");
  const [notes, setNotes] = useState("");
  const [recu, setRecu] = useState<PaiementResponse | null>(null);

  const eleves = useQuery({
    queryKey: ["classes", "eleves-encaissement", direction ? "toutes-annees" : "annee-courante"],
    queryFn: () => listerElevesInscrits(direction),
    enabled: open && peutListerClasses,
  });
  const inscriptionSelectionValide = eleves.data?.some((e) => String(e.inscriptionId) === inscriptionId) ?? false;
  const eleveSelectionne = eleves.data?.find((e) => String(e.inscriptionId) === inscriptionId);

  useEffect(() => {
    if (open) {
      setInscriptionId(inscriptionInitiale);
      setNombreMois(1); setMode("Especes"); setReference(""); setNotes(""); setRecu(null);
    }
  }, [open, inscriptionInitiale]);

  const m = useApiMutation(paiementsApi.encaisser, {
    invalidate: [["paiements"], ["dashboard"], ["inscription"], ["situation"]],
    success: (p) => `Paiement enregistré · reçu ${p.numeroRecu}`,
    onSuccess: setRecu,
  });

  const submit = (e: FormEvent) => {
    e.preventDefault();
    m.mutate({
      inscriptionId: Number(inscriptionId),
      parentId: null,
      nombreMois,
      mode,
      reference: mode === "MobileMoney" ? reference.trim() : null,
      notes: notes.trim() || null,
    });
  };

  if (recu) {
    return (
      <Modal open={open} onClose={onClose} title="Paiement enregistré" size="sm">
        <div className="text-center">
          <div className="mx-auto flex size-16 items-center justify-center rounded-full bg-emerald-50 text-emerald-600">
            <ReceiptText className="size-8" />
          </div>
          <p className="mt-4 text-sm text-slate-500">Reçu n°</p>
          <p className="font-mono text-2xl font-bold text-navy-950">{recu.numeroRecu}</p>
          <p className="mt-1 text-lg font-semibold text-gold-600">{formatAriary(recu.montantTotal ?? recu.montant)}</p>
          <div className="mt-6 flex justify-center gap-2">
            <Button variant="secondary" onClick={onClose}>Fermer</Button>
            <Button variant="gold" icon={FileDown} onClick={() => safeDownload(() => paiementsApi.telechargerRecu(recu.id, recu.numeroRecu))}>
              Imprimer le reçu
            </Button>
          </div>
        </div>
      </Modal>
    );
  }

  return (
    <Modal
      open={open}
      onClose={onClose}
      title="Encaisser un paiement"
      description="1 mois complet ou plusieurs mois d'avance. Les mensualités impayées les plus anciennes sont soldées en premier."
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>Annuler</Button>
          <Button form="pay-form" type="submit" variant="gold" loading={m.isPending} disabled={!inscriptionSelectionValide || eleves.isLoading || !!eleves.error || !peutListerClasses}>Encaisser</Button>
        </>
      }
    >
      <form id="pay-form" onSubmit={submit} className="space-y-5">
        <div className="grid gap-4 sm:grid-cols-2">
          <Field label="Élève" required>
            <select className="input" required value={inscriptionId} onChange={(e) => setInscriptionId(e.target.value)} disabled={eleves.isLoading || !!eleves.error || !peutListerClasses}>
              <option value="" disabled>
                {eleves.isLoading ? "Chargement des élèves…" : "Choisir un élève"}
              </option>
              {eleves.data?.map((eleve) => (
                <option key={eleve.inscriptionId} value={eleve.inscriptionId}>
                  {eleve.nomComplet} · {eleve.classeNom} · {eleve.anneeScolaireLibelle}
                  {eleve.parentPrincipalNomComplet ? ` · Parent : ${eleve.parentPrincipalNomComplet}` : ""}
                </option>
              ))}
            </select>
            {eleves.error && <div className="mt-2"><ErrorBox message={getErrorMessage(eleves.error)} /></div>}
            {!peutListerClasses && (
              <p className="mt-1.5 text-xs text-rose-600">Votre rôle ne permet pas de consulter les élèves des classes.</p>
            )}
            {!eleves.isLoading && !eleves.error && !eleves.data?.length && peutListerClasses && (
              <p className="mt-1.5 text-xs text-slate-500">Aucune inscription trouvée dans les classes disponibles.</p>
            )}
          </Field>
          <Field label="Nombre de mois" required>
            <div className="flex items-center gap-2">
              <input type="range" min={1} max={10} value={nombreMois} onChange={(e) => setNombreMois(Number(e.target.value))} className="flex-1 accent-navy-800" />
              <span className="flex size-10 items-center justify-center rounded-xl bg-navy-900 font-bold text-gold-400">{nombreMois}</span>
            </div>
          </Field>
        </div>

        <div>
          <span className="label">Mode de paiement *</span>
          <div className="grid grid-cols-2 gap-3">
            {([
              { v: "Especes", label: "Espèces", icon: Banknote },
              { v: "MobileMoney", label: "Mobile Money", icon: Smartphone },
            ] as const).map(({ v, label, icon: I }) => (
              <button
                type="button"
                key={v}
                onClick={() => setMode(v)}
                className={`flex items-center gap-3 rounded-xl border-2 p-3.5 text-left text-sm font-semibold transition ${
                  mode === v ? "border-navy-800 bg-navy-50 text-navy-950" : "border-slate-200 text-slate-600 hover:border-slate-300"
                }`}
              >
                <I className={`size-5 ${mode === v ? "text-gold-600" : "text-slate-400"}`} />
                {label}
              </button>
            ))}
          </div>
        </div>

        {mode === "MobileMoney" && (
          <Field label="Référence de la transaction" required hint="Obligatoire pour Mobile Money (MVola, Orange Money, Airtel Money).">
            <input className="input" required value={reference} onChange={(e) => setReference(e.target.value)} placeholder="MVOLA-987654321" />
          </Field>
        )}

        <Field label="Parent payeur" hint="Le contact principal de l'élève est associé automatiquement au paiement.">
          <div className="input flex items-center bg-slate-50 text-slate-600">
            {eleveSelectionne?.parentPrincipalNomComplet ?? (
              inscriptionSelectionValide ? "Aucun parent principal associé" : "Sélectionnez un élève"
            )}
          </div>
        </Field>
        <Field label="Notes">
          <textarea className="input min-h-20" value={notes} onChange={(e) => setNotes(e.target.value)} placeholder="Avance 1er trimestre" />
        </Field>
      </form>
    </Modal>
  );
}

function AnnulerModal({ paiement, onClose }: { paiement: PaiementResponse | null; onClose: () => void }) {
  const [motif, setMotif] = useState("");
  useEffect(() => setMotif(""), [paiement]);
  const m = useApiMutation(() => paiementsApi.annuler(paiement!.id, { motifAnnulation: motif.trim() }), {
    invalidate: [["paiements"], ["dashboard"], ["inscription"], ["situation"]],
    success: "Paiement annulé, mensualités libérées",
    onSuccess: onClose,
  });
  return (
    <Modal
      open={!!paiement}
      onClose={onClose}
      size="sm"
      title="Annuler ce paiement ?"
      description={paiement ? `Reçu ${paiement.numeroRecu} · ${formatAriary(paiement.montantTotal ?? paiement.montant)}` : ""}
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>Retour</Button>
          <Button variant="danger" loading={m.isPending} disabled={!motif.trim()} onClick={() => m.mutate(undefined)}>Confirmer l'annulation</Button>
        </>
      }
    >
      <Field label="Motif d'annulation" required hint="Tracé dans le journal d'audit.">
        <textarea className="input min-h-24" value={motif} onChange={(e) => setMotif(e.target.value)} placeholder="Erreur de saisie sur la référence Mobile Money" />
      </Field>
    </Modal>
  );
}

export default function PaiementsPage() {
  const { hasRole } = useAuth();
  const [params, setParams] = useSearchParams();
  const [classeId, setClasseId] = useState("");
  const [dateDebut, setDateDebut] = useState("");
  const [dateFin, setDateFin] = useState("");
  const [inclureAnnules, setInclureAnnules] = useState(false);
  const [page, setPage] = useState(1);
  const [annuler, setAnnuler] = useState<PaiementResponse | null>(null);
  const encaisserOpen = params.get("nouveau") === "1" && hasRole("Direction", "Caissier");
  useEffect(() => setPage(1), [classeId, dateDebut, dateFin, inclureAnnules]);

  const q = useQuery({
    queryKey: ["paiements", classeId, dateDebut, dateFin, inclureAnnules, page],
    queryFn: () => paiementsApi.lister({ classeId, dateDebut, dateFin, inclureAnnules, page, pageSize: 15 }),
    placeholderData: keepPreviousData,
  });

  return (
    <>
      <PageHeader
        icon={ReceiptText}
        title="Paiements"
        subtitle="Historique des encaissements, reçus et annulations."
        actions={
          <Can roles={["Direction", "Caissier"]}>
            <Button variant="gold" icon={Plus} onClick={() => setParams({ nouveau: "1" })}>Encaisser</Button>
          </Can>
        }
      />

      <Card padded={false}>
        <div className="grid gap-3 border-b border-slate-100 p-4 sm:grid-cols-2 lg:grid-cols-4">
          <ClasseSelect value={classeId} onChange={setClasseId} />
          <input type="date" className="input" value={dateDebut} onChange={(e) => setDateDebut(e.target.value)} title="Du" />
          <input type="date" className="input" value={dateFin} onChange={(e) => setDateFin(e.target.value)} title="Au" />
          <label className="flex items-center gap-2 rounded-xl border border-slate-200 px-3.5 text-sm text-slate-600">
            <input type="checkbox" className="size-4 accent-navy-800" checked={inclureAnnules} onChange={(e) => setInclureAnnules(e.target.checked)} />
            Inclure les annulés
          </label>
        </div>

        {q.isLoading ? (
          <Spinner />
        ) : q.error ? (
          <div className="p-5"><ErrorBox message={getErrorMessage(q.error)} /></div>
        ) : !q.data?.items.length ? (
          <EmptyState title="Aucun paiement" description="Aucun paiement ne correspond à ces filtres." />
        ) : (
          <>
            <Table
              head={
                <>
                  <th className="th">Reçu</th>
                  <th className="th">Date</th>
                  <th className="th">Élève</th>
                  <th className="th">Classe</th>
                  <th className="th">Mode</th>
                  <th className="th text-right">Montant</th>
                  <th className="th">Statut</th>
                  <th className="th text-right">Actions</th>
                </>
              }
            >
              {q.data.items.map((p) => (
                <tr key={p.id} className={p.estAnnule ? "opacity-60" : ""}>
                  <td className="td font-mono text-xs font-semibold text-navy-800">{p.numeroRecu}</td>
                  <td className="td text-slate-500">{formatDateTime(p.datePaiementUtc ?? p.datePaiement)}</td>
                  <td className="td font-semibold text-navy-950">{p.eleveNomComplet ?? "—"}</td>
                  <td className="td">{p.classeNom ?? "—"}</td>
                  <td className="td">
                    <ModeBadge mode={p.mode} />
                    {p.reference && <p className="mt-1 font-mono text-[11px] text-slate-400">{p.reference}</p>}
                  </td>
                  <td className="td text-right font-semibold tabular-nums text-navy-950">{formatAriary(p.montantTotal ?? p.montant)}</td>
                  <td className="td">
                    {p.estAnnule ? (
                      <span title={p.motifAnnulation ?? ""}><Badge tone="red" dot>Annulé</Badge></span>
                    ) : (
                      <Badge tone="green" dot>Validé</Badge>
                    )}
                  </td>
                  <td className="td">
                    <div className="flex justify-end gap-0.5">
                      <Can roles={["Direction", "Caissier"]}>
                        <IconButton icon={FileDown} label="Reçu PDF" tone="gold" onClick={() => safeDownload(() => paiementsApi.telechargerRecu(p.id, p.numeroRecu))} />
                      </Can>
                      <Can roles={["Direction"]}>
                        <IconButton icon={Ban} label="Annuler" tone="danger" disabled={!!p.estAnnule} onClick={() => setAnnuler(p)} />
                      </Can>
                    </div>
                  </td>
                </tr>
              ))}
            </Table>
            <Pagination page={q.data.page} totalPages={q.data.totalPages} totalCount={q.data.totalCount} onChange={setPage} />
          </>
        )}
      </Card>

      <EncaisserModal open={encaisserOpen} inscriptionInitiale={params.get("inscriptionId") ?? ""} onClose={() => setParams({})} />
      <AnnulerModal paiement={annuler} onClose={() => setAnnuler(null)} />
    </>
  );
}
