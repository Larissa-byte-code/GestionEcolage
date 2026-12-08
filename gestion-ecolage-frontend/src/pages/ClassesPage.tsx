import { useEffect, useState, type FormEvent } from "react";
import { Link } from "react-router-dom";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import { FileDown, Plus, School, Users } from "lucide-react";
import { anneesApi, classesApi, listerToutesLesPages } from "@/services/api";
import { useAuth } from "@/auth/AuthContext";
import { useApiMutation, safeDownload } from "@/hooks/useApiMutation";
import { Badge, Button, Card, EmptyState, ErrorBox, Field, Modal, PageHeader, Pagination, Spinner, Table } from "@/components/ui";
import { AnneeSelect } from "@/components/pickers";
import { CYCLE_LABEL, NIVEAU_LABEL, NIVEAUX, SECTIONS } from "@/lib/enums";
import { getErrorMessage } from "@/lib/http";
import type { ClasseResponse, EleveClasseResponse, Niveau, PagedResponse, Section } from "@/types/api";

async function listerClassesToutesAnnees(niveau: Niveau | ""): Promise<PagedResponse<ClasseResponse>> {
  const annees = await anneesApi.lister();
  const classesParAnnee = await Promise.all(
    annees.map(async (annee) => {
      const classes = await listerToutesLesPages((page, pageSize) =>
        classesApi.lister({ anneeScolaireId: annee.id, niveau, page, pageSize }),
      );
      return classes.items.map((classe) => ({
        ...classe,
        anneeScolaireLibelle: annee.libelle,
      }));
    }),
  );
  const items = classesParAnnee.flat();

  return {
    items,
    page: 1,
    pageSize: items.length,
    totalCount: items.length,
    totalPages: items.length === 0 ? 0 : 1,
  };
}

function NouvelleClasseModal({ open, onClose }: { open: boolean; onClose: () => void }) {
  const [annee, setAnnee] = useState("");
  const [niveau, setNiveau] = useState<Niveau>("CP");
  const [section, setSection] = useState<Section>("A");
  const m = useApiMutation(classesApi.creer, {
    invalidate: [["classes"]],
    success: (c) => `Classe ${c.nom} créée`,
    onSuccess: onClose,
  });
  const submit = (e: FormEvent) => {
    e.preventDefault();
    m.mutate({ anneeScolaireId: Number(annee), niveau, section });
  };
  return (
    <Modal
      open={open}
      onClose={onClose}
      title="Nouvelle classe"
      description={`Le nom est calculé automatiquement (ex. ${NIVEAU_LABEL[niveau]}${section}).`}
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>Annuler</Button>
          <Button form="classe-form" type="submit" loading={m.isPending} disabled={!annee}>Créer</Button>
        </>
      }
    >
      <form id="classe-form" onSubmit={submit} className="grid gap-4 sm:grid-cols-3">
        <Field label="Année scolaire" required className="sm:col-span-3">
          <AnneeSelect value={annee} onChange={setAnnee} allowEmpty={false} />
        </Field>
        <Field label="Niveau" required className="sm:col-span-2">
          <select className="input" value={niveau} onChange={(e) => setNiveau(e.target.value as Niveau)}>
            {NIVEAUX.map((n) => <option key={n} value={n}>{NIVEAU_LABEL[n]}</option>)}
          </select>
        </Field>
        <Field label="Section" required>
          <select className="input" value={section} onChange={(e) => setSection(e.target.value as Section)}>
            {SECTIONS.map((s) => <option key={s} value={s}>{s}</option>)}
          </select>
        </Field>
      </form>
    </Modal>
  );
}

function ElevesClasseModal({ classe, onClose }: { classe: ClasseResponse | null; onClose: () => void }) {
  const q = useQuery({ queryKey: ["classes", classe?.id, "eleves"], queryFn: () => classesApi.eleves(classe!.id), enabled: !!classe });
  const parentOf = (r: EleveClasseResponse) =>
    (r.parentPrincipal as string) ?? (r.nomParentPrincipal as string) ?? (r.nomParent as string) ?? "—";
  return (
    <Modal
      open={!!classe}
      onClose={onClose}
      size="xl"
      title={`Élèves de ${classe?.nom ?? ""}`}
      description={classe?.anneeScolaireLibelle}
      footer={
        <Button variant="gold" icon={FileDown} onClick={() => classe && safeDownload(() => classesApi.telechargerListe(classe.id, classe.nom))}>
          Liste PDF (signature)
        </Button>
      }
    >
      {q.isLoading ? (
        <Spinner />
      ) : q.error ? (
        <ErrorBox message={getErrorMessage(q.error)} />
      ) : !q.data?.length ? (
        <EmptyState title="Aucun élève inscrit" />
      ) : (
        <div className="-mx-6">
          <Table
            head={
              <>
                <th className="th">#</th>
                <th className="th">Élève</th>
                <th className="th">Parent principal</th>
                <th className="th">Téléphone</th>
                <th className="th">Adresse</th>
                <th className="th text-right">Inscription</th>
              </>
            }
          >
            {q.data.map((r, i) => (
              <tr key={(r.inscriptionId as number) ?? (r.eleveId as number) ?? i}>
                <td className="td text-slate-400">{i + 1}</td>
                <td className="td">
                  <p className="font-semibold text-navy-950">{r.nom} {r.prenom}</p>
                  {r.matricule && <p className="font-mono text-xs text-slate-400">{r.matricule}</p>}
                </td>
                <td className="td">{parentOf(r)}</td>
                <td className="td">{r.telephone ?? "—"}</td>
                <td className="td max-w-[220px] truncate text-slate-500">{r.adresse ?? "—"}</td>
                <td className="td text-right">
                  {r.inscriptionId ? (
                    <Link to={`/inscriptions?id=${r.inscriptionId}`} className="text-sm font-semibold text-navy-600 hover:text-navy-900">
                      #{r.inscriptionId} →
                    </Link>
                  ) : "—"}
                </td>
              </tr>
            ))}
          </Table>
        </div>
      )}
    </Modal>
  );
}

export default function ClassesPage() {
  const { hasRole } = useAuth();
  const isDirection = hasRole("Direction");
  const [annee, setAnnee] = useState("");
  const [niveau, setNiveau] = useState<Niveau | "">("");
  const [page, setPage] = useState(1);
  const [open, setOpen] = useState(false);
  const [voir, setVoir] = useState<ClasseResponse | null>(null);
  useEffect(() => setPage(1), [annee, niveau]);

  const q = useQuery({
    queryKey: ["classes", annee, niveau, page],
    queryFn: () => annee
      ? classesApi.lister({ anneeScolaireId: annee, niveau, page, pageSize: 24 })
      : isDirection
        ? listerClassesToutesAnnees(niveau)
        : listerToutesLesPages((page, pageSize) => classesApi.lister({ niveau, page, pageSize })),
    placeholderData: keepPreviousData,
  });

  return (
    <>
      <PageHeader
        icon={School}
        title="Classes"
        subtitle="Classes par année scolaire, listes d'élèves et PDF d'émargement."
        actions={<Button icon={Plus} onClick={() => setOpen(true)}>Nouvelle classe</Button>}
      />

      <div className="mb-6 grid gap-3 sm:grid-cols-2 lg:w-2/3">
        <AnneeSelect value={annee} onChange={setAnnee} emptyLabel="Toutes les années" />
        <select className="input" value={niveau} onChange={(e) => setNiveau(e.target.value as Niveau | "")}>
          <option value="">Tous les niveaux</option>
          {NIVEAUX.map((n) => <option key={n} value={n}>{NIVEAU_LABEL[n]}</option>)}
        </select>
      </div>

      {q.isLoading ? (
        <Spinner />
      ) : q.error ? (
        <ErrorBox message={getErrorMessage(q.error)} />
      ) : !q.data?.items.length ? (
        <Card><EmptyState title="Aucune classe" action={<Button icon={Plus} onClick={() => setOpen(true)}>Nouvelle classe</Button>} /></Card>
      ) : (
        <>
          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
            {q.data.items.map((c) => (
              <div key={c.id} className="group rounded-2xl border border-slate-200/70 bg-white p-5 shadow-card transition hover:-translate-y-0.5 hover:shadow-lg">
                <div className="flex items-start justify-between">
                  <div className="flex size-12 items-center justify-center rounded-2xl bg-navy-900 text-lg font-extrabold text-gold-400">
                    {c.nom}
                  </div>
                  {c.cycle && <Badge tone="navy">{CYCLE_LABEL[c.cycle] ?? c.cycle}</Badge>}
                </div>
                <p className="mt-4 text-sm font-semibold text-navy-950">
                  {NIVEAU_LABEL[c.niveau] ?? c.niveau} · Section {c.section}
                </p>
                <p className="text-xs text-slate-500">
                  {c.anneeScolaireLibelle ?? `Année #${c.anneeScolaireId}`}
                  {c.effectif !== undefined ? ` · ${c.effectif} élève(s)` : ""}
                </p>
                <div className="mt-4 flex gap-2">
                  <Button size="sm" variant="secondary" icon={Users} onClick={() => setVoir(c)} className="flex-1">Élèves</Button>
                  <Button size="sm" variant="ghost" icon={FileDown} onClick={() => safeDownload(() => classesApi.telechargerListe(c.id, c.nom))}>PDF</Button>
                </div>
              </div>
            ))}
          </div>
          <div className="mt-4 rounded-2xl bg-white">
            <Pagination page={q.data.page} totalPages={q.data.totalPages} totalCount={q.data.totalCount} onChange={setPage} />
          </div>
        </>
      )}

      <NouvelleClasseModal open={open} onClose={() => setOpen(false)} />
      <ElevesClasseModal classe={voir} onClose={() => setVoir(null)} />
    </>
  );
}
