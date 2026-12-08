import { useEffect, useState, type FormEvent } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import { Archive, BookOpenCheck, GraduationCap, Link2, Pencil, Plus, Search, Wallet } from "lucide-react";
import { elevesApi, listerToutesLesPages, parentsApi } from "@/services/api";
import { useApiMutation } from "@/hooks/useApiMutation";
import { useDebounce } from "@/hooks/useDebounce";
import {
  Badge, Button, Card, EmptyState, ErrorBox, Field, IconButton, Modal, PageHeader, Pagination, Spinner, Table,
} from "@/components/ui";
import { SearchPicker } from "@/components/pickers";
import { SituationView } from "@/components/data";
import { InscriptionForm } from "@/components/forms";
import { formatDate } from "@/lib/format";
import { getErrorMessage } from "@/lib/http";
import { LIEN_LABEL, LIENS, SEXE_LABEL, SEXES } from "@/lib/enums";
import type { EleveRequest, EleveResponse, LienParente, ParentResponse } from "@/types/api";

const EMPTY: EleveRequest = { matricule: "", nom: "", prenom: "", dateNaissance: "", sexe: "Masculin" };

function EleveFormModal({ eleve, open, onClose }: { eleve: EleveResponse | null; open: boolean; onClose: () => void }) {
  const [form, setForm] = useState<EleveRequest>(EMPTY);
  useEffect(() => {
    if (open) setForm(eleve ? { matricule: eleve.matricule, nom: eleve.nom, prenom: eleve.prenom, dateNaissance: eleve.dateNaissance, sexe: eleve.sexe } : EMPTY);
  }, [open, eleve]);

  const m = useApiMutation(
    (body: EleveRequest) => (eleve ? elevesApi.modifier(eleve.id, body) : elevesApi.creer(body)),
    { invalidate: [["eleves"]], success: eleve ? "Élève modifié" : "Élève créé", onSuccess: onClose },
  );
  const set = <K extends keyof EleveRequest>(k: K, v: EleveRequest[K]) => setForm((f) => ({ ...f, [k]: v }));
  const submit = (e: FormEvent) => {
    e.preventDefault();
    m.mutate(form);
  };

  return (
    <Modal
      open={open}
      onClose={onClose}
      title={eleve ? "Modifier l'élève" : "Nouvel élève"}
      description="Les champs marqués * sont obligatoires."
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>Annuler</Button>
          <Button form="eleve-form" type="submit" loading={m.isPending}>Enregistrer</Button>
        </>
      }
    >
      <form id="eleve-form" onSubmit={submit} className="grid gap-4 sm:grid-cols-2">
        <Field label="Matricule" required className="sm:col-span-2">
          <input className="input" required value={form.matricule} onChange={(e) => set("matricule", e.target.value)} placeholder="EL-2026-001" />
        </Field>
        <Field label="Nom" required>
          <input className="input" required value={form.nom} onChange={(e) => set("nom", e.target.value)} />
        </Field>
        <Field label="Prénom" required>
          <input className="input" required value={form.prenom} onChange={(e) => set("prenom", e.target.value)} />
        </Field>
        <Field label="Date de naissance" required>
          <input type="date" className="input" required value={form.dateNaissance} onChange={(e) => set("dateNaissance", e.target.value)} />
        </Field>
        <Field label="Sexe" required>
          <select className="input" value={form.sexe} onChange={(e) => set("sexe", e.target.value as EleveRequest["sexe"])}>
            {SEXES.map((s) => <option key={s} value={s}>{SEXE_LABEL[s]}</option>)}
          </select>
        </Field>
      </form>
    </Modal>
  );
}

function RattacherParentModal({ eleve, onClose }: { eleve: EleveResponse | null; onClose: () => void }) {
  const [parent, setParent] = useState<ParentResponse | null>(null);
  const [lien, setLien] = useState<LienParente>("Pere");
  const [principal, setPrincipal] = useState(true);
  useEffect(() => { setParent(null); setLien("Pere"); setPrincipal(true); }, [eleve]);

  const m = useApiMutation(
    () => elevesApi.rattacherParent(eleve!.id, { parentId: parent!.id, lien, estContactPrincipal: principal }),
    { invalidate: [["eleves"], ["classes"]], success: "Parent rattaché", onSuccess: onClose },
  );

  return (
    <Modal
      open={!!eleve}
      onClose={onClose}
      title="Rattacher un parent"
      description={eleve ? `${eleve.nom} ${eleve.prenom} · ${eleve.matricule}` : ""}
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>Annuler</Button>
          <Button onClick={() => m.mutate(undefined)} loading={m.isPending} disabled={!parent}>Rattacher</Button>
        </>
      }
    >
      <div className="space-y-4">
        <Field label="Parent" required hint="Le parent doit exister : crée-le d'abord dans la page Parents si besoin.">
          <SearchPicker<ParentResponse>
            queryKey="parents"
            fetcher={(r) => parentsApi.lister({ recherche: r, pageSize: 10 }).then((x) => x.items)}
            selected={parent}
            onSelect={setParent}
            placeholder="Nom ou téléphone du parent"
            renderItem={(p) => (
              <span><strong className="text-navy-950">{p.nom} {p.prenom}</strong> <span className="text-slate-400">· {p.telephone}</span></span>
            )}
          />
        </Field>
        <Field label="Lien de parenté" required>
          <select className="input" value={lien} onChange={(e) => setLien(e.target.value as LienParente)}>
            {LIENS.map((l) => <option key={l} value={l}>{LIEN_LABEL[l]}</option>)}
          </select>
        </Field>
        <label className="flex cursor-pointer items-center gap-3 rounded-xl border border-slate-200 p-3.5 text-sm">
          <input type="checkbox" className="size-4 accent-navy-800" checked={principal} onChange={(e) => setPrincipal(e.target.checked)} />
          <span><strong className="text-navy-950">Contact principal</strong><br /><span className="text-slate-500">Utilisé par défaut pour les reçus et la liste de classe.</span></span>
        </label>
      </div>
    </Modal>
  );
}

function SituationModal({ eleve, onClose }: { eleve: EleveResponse | null; onClose: () => void }) {
  const q = useQuery({ queryKey: ["situation", "eleve", eleve?.id], queryFn: () => elevesApi.situation(eleve!.id), enabled: !!eleve });
  return (
    <Modal open={!!eleve} onClose={onClose} title="Situation financière" description={eleve ? `${eleve.nom} ${eleve.prenom}` : ""}>
      {q.isLoading ? <Spinner /> : q.error ? <ErrorBox message={getErrorMessage(q.error)} /> : q.data && <SituationView s={q.data} />}
    </Modal>
  );
}

export default function ElevesPage() {
  const navigate = useNavigate();
  const [params, setParams] = useSearchParams();
  const [recherche, setRecherche] = useState("");
  const [statut, setStatut] = useState<"true" | "false" | "">("true");
  const [page, setPage] = useState(1);
  const dRecherche = useDebounce(recherche);

  const [formOpen, setFormOpen] = useState(params.get("nouveau") === "1");
  const [editing, setEditing] = useState<EleveResponse | null>(null);
  const [rattacher, setRattacher] = useState<EleveResponse | null>(null);
  const [inscrire, setInscrire] = useState<EleveResponse | null>(null);
  const [situation, setSituation] = useState<EleveResponse | null>(null);
  const [archiver, setArchiver] = useState<EleveResponse | null>(null);

  useEffect(() => setPage(1), [dRecherche, statut]);

  const q = useQuery({
    queryKey: ["eleves", dRecherche, statut, page],
    queryFn: () => {
      const estActif: boolean | "" = statut === "" ? "" : statut === "true";
      const filters = { recherche: dRecherche, estActif };
      return statut === ""
        ? listerToutesLesPages((page, pageSize) => elevesApi.lister({ ...filters, page, pageSize }))
        : elevesApi.lister({ ...filters, page, pageSize: 15 });
    },
    placeholderData: keepPreviousData,
  });

  const archiveM = useApiMutation((id: number) => elevesApi.archiver(id), {
    invalidate: [["eleves"]],
    success: "Élève archivé",
    onSuccess: () => setArchiver(null),
  });

  const closeForm = () => {
    setFormOpen(false);
    setEditing(null);
    if (params.get("nouveau")) setParams({});
  };

  return (
    <>
      <PageHeader
        icon={GraduationCap}
        title="Élèves"
        subtitle="Fiches élèves, parents rattachés et inscriptions."
        actions={<Button icon={Plus} onClick={() => setFormOpen(true)}>Nouvel élève</Button>}
      />

      <Card padded={false}>
        <div className="flex flex-col gap-3 border-b border-slate-100 p-4 sm:flex-row">
          <div className="relative flex-1">
            <Search className="pointer-events-none absolute left-3.5 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
            <input className="input pl-10" placeholder="Rechercher par nom, prénom ou matricule…" value={recherche} onChange={(e) => setRecherche(e.target.value)} />
          </div>
          <select className="input sm:w-48" value={statut} onChange={(e) => setStatut(e.target.value as typeof statut)}>
            <option value="true">Actifs</option>
            <option value="false">Archivés</option>
            <option value="">Tous</option>
          </select>
        </div>

        {q.isLoading ? (
          <Spinner />
        ) : q.error ? (
          <div className="p-5"><ErrorBox message={getErrorMessage(q.error)} /></div>
        ) : !q.data?.items.length ? (
          <EmptyState title="Aucun élève" description="Ajoute un élève ou importe un fichier Excel." action={<Button icon={Plus} onClick={() => setFormOpen(true)}>Nouvel élève</Button>} />
        ) : (
          <>
            <Table
              head={
                <>
                  <th className="th">Matricule</th>
                  <th className="th">Élève</th>
                  <th className="th">Sexe</th>
                  <th className="th">Naissance</th>
                  <th className="th">Statut</th>
                  <th className="th text-right">Actions</th>
                </>
              }
            >
              {q.data.items.map((e) => (
                <tr key={e.id}>
                  <td className="td font-mono text-xs font-semibold text-navy-700">{e.matricule}</td>
                  <td className="td">
                    <div className="flex items-center gap-3">
                      <div className="flex size-9 items-center justify-center rounded-full bg-navy-100 text-xs font-bold text-navy-800">
                        {e.nom[0]}{e.prenom[0]}
                      </div>
                      <div>
                        <p className="font-semibold text-navy-950">{e.nom} {e.prenom}</p>
                        <p className="text-xs text-slate-400">ID {e.id}</p>
                      </div>
                    </div>
                  </td>
                  <td className="td">{SEXE_LABEL[e.sexe] ?? e.sexe}</td>
                  <td className="td">{formatDate(e.dateNaissance)}</td>
                  <td className="td">{e.estActif ? <Badge tone="green" dot>Actif</Badge> : <Badge tone="slate" dot>Archivé</Badge>}</td>
                  <td className="td">
                    <div className="flex justify-end gap-0.5">
                      <IconButton icon={Pencil} label="Modifier" onClick={() => { setEditing(e); setFormOpen(true); }} />
                      <IconButton icon={Link2} label="Rattacher un parent" onClick={() => setRattacher(e)} />
                      <IconButton icon={BookOpenCheck} label="Inscrire dans une classe" disabled={!e.estActif} onClick={() => setInscrire(e)} />
                      <IconButton icon={Wallet} label="Situation financière" tone="gold" onClick={() => setSituation(e)} />
                      <IconButton icon={Archive} label="Archiver" tone="danger" disabled={!e.estActif} onClick={() => setArchiver(e)} />
                    </div>
                  </td>
                </tr>
              ))}
            </Table>
            <Pagination page={q.data.page} totalPages={q.data.totalPages} totalCount={q.data.totalCount} onChange={setPage} />
          </>
        )}
      </Card>

      <EleveFormModal open={formOpen} eleve={editing} onClose={closeForm} />
      <RattacherParentModal eleve={rattacher} onClose={() => setRattacher(null)} />
      <SituationModal eleve={situation} onClose={() => setSituation(null)} />

      <Modal open={!!inscrire} onClose={() => setInscrire(null)} title="Inscrire dans une classe" description={inscrire ? `${inscrire.nom} ${inscrire.prenom}` : ""}>
        {inscrire && (
          <InscriptionForm
            eleveInitial={inscrire}
            onDone={(i) => {
              setInscrire(null);
              navigate(`/inscriptions?id=${i.id}`);
            }}
          />
        )}
      </Modal>

      <Modal
        open={!!archiver}
        onClose={() => setArchiver(null)}
        size="sm"
        title="Archiver cet élève ?"
        description="Suppression logique : l'élève n'apparaîtra plus dans les actifs, son historique est conservé."
        footer={
          <>
            <Button variant="secondary" onClick={() => setArchiver(null)}>Annuler</Button>
            <Button variant="danger" loading={archiveM.isPending} onClick={() => archiver && archiveM.mutate(archiver.id)}>Archiver</Button>
          </>
        }
      >
        <p className="text-sm text-slate-600">
          <strong className="text-navy-950">{archiver?.nom} {archiver?.prenom}</strong> ({archiver?.matricule})
        </p>
      </Modal>
    </>
  );
}
