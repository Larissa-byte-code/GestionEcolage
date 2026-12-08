import { useEffect, useState, type FormEvent } from "react";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import { Mail, MapPin, Pencil, Phone, Plus, Search, Users, Wallet } from "lucide-react";
import { listerToutesLesPages, parentsApi } from "@/services/api";
import { useApiMutation } from "@/hooks/useApiMutation";
import { useDebounce } from "@/hooks/useDebounce";
import { Button, Card, EmptyState, ErrorBox, Field, IconButton, Modal, PageHeader, Pagination, Spinner, Table } from "@/components/ui";
import { SituationView } from "@/components/data";
import { getErrorMessage } from "@/lib/http";
import type { ParentRequest, ParentResponse } from "@/types/api";

const EMPTY: ParentRequest = { nom: "", prenom: "", adresse: "", telephone: "", telephone2: null, email: null };

function ParentFormModal({ parent, open, onClose }: { parent: ParentResponse | null; open: boolean; onClose: () => void }) {
  const [form, setForm] = useState<ParentRequest>(EMPTY);
  useEffect(() => {
    if (open)
      setForm(parent ? { nom: parent.nom, prenom: parent.prenom, adresse: parent.adresse, telephone: parent.telephone, telephone2: parent.telephone2, email: parent.email } : EMPTY);
  }, [open, parent]);
  const m = useApiMutation(
    (body: ParentRequest) => (parent ? parentsApi.modifier(parent.id, body) : parentsApi.creer(body)),
    { invalidate: [["parents"]], success: parent ? "Parent modifié" : "Parent créé", onSuccess: onClose },
  );
  const set = (k: keyof ParentRequest, v: string) => setForm((f) => ({ ...f, [k]: v }));
  const submit = (e: FormEvent) => {
    e.preventDefault();
    m.mutate({ ...form, telephone2: form.telephone2?.trim() || null, email: form.email?.trim() || null });
  };

  return (
    <Modal
      open={open}
      onClose={onClose}
      title={parent ? "Modifier le parent" : "Nouveau parent"}
      footer={
        <>
          <Button variant="secondary" onClick={onClose}>Annuler</Button>
          <Button form="parent-form" type="submit" loading={m.isPending}>Enregistrer</Button>
        </>
      }
    >
      <form id="parent-form" onSubmit={submit} className="grid gap-4 sm:grid-cols-2">
        <Field label="Nom" required><input className="input" required value={form.nom} onChange={(e) => set("nom", e.target.value)} /></Field>
        <Field label="Prénom" required><input className="input" required value={form.prenom} onChange={(e) => set("prenom", e.target.value)} /></Field>
        <Field label="Adresse" required className="sm:col-span-2">
          <input className="input" required value={form.adresse} onChange={(e) => set("adresse", e.target.value)} placeholder="Lot II M 45 Ambohibao Antananarivo" />
        </Field>
        <Field label="Téléphone" required><input className="input" required value={form.telephone} onChange={(e) => set("telephone", e.target.value)} placeholder="034 12 345 67" /></Field>
        <Field label="Téléphone 2"><input className="input" value={form.telephone2 ?? ""} onChange={(e) => set("telephone2", e.target.value)} /></Field>
        <Field label="Email" className="sm:col-span-2"><input type="email" className="input" value={form.email ?? ""} onChange={(e) => set("email", e.target.value)} /></Field>
      </form>
    </Modal>
  );
}

export default function ParentsPage() {
  const [recherche, setRecherche] = useState("");
  const [page, setPage] = useState(1);
  const dRecherche = useDebounce(recherche);
  const [formOpen, setFormOpen] = useState(false);
  const [editing, setEditing] = useState<ParentResponse | null>(null);
  const [situation, setSituation] = useState<ParentResponse | null>(null);
  useEffect(() => setPage(1), [dRecherche]);

  const q = useQuery({
    queryKey: ["parents", dRecherche, page],
    queryFn: () => listerToutesLesPages((page, pageSize) => parentsApi.lister({ recherche: dRecherche, page, pageSize })),
    placeholderData: keepPreviousData,
  });
  const sit = useQuery({
    queryKey: ["situation", "parent", situation?.id],
    queryFn: () => parentsApi.situation(situation!.id),
    enabled: !!situation,
  });

  return (
    <>
      <PageHeader
        icon={Users}
        title="Parents"
        subtitle="Contacts des familles et situation financière cumulée."
        actions={<Button icon={Plus} onClick={() => setFormOpen(true)}>Nouveau parent</Button>}
      />
      <Card padded={false}>
        <div className="border-b border-slate-100 p-4">
          <div className="relative">
            <Search className="pointer-events-none absolute left-3.5 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
            <input className="input pl-10" placeholder="Rechercher par nom, prénom ou téléphone…" value={recherche} onChange={(e) => setRecherche(e.target.value)} />
          </div>
        </div>
        {q.isLoading ? (
          <Spinner />
        ) : q.error ? (
          <div className="p-5"><ErrorBox message={getErrorMessage(q.error)} /></div>
        ) : !q.data?.items.length ? (
          <EmptyState title="Aucun parent" action={<Button icon={Plus} onClick={() => setFormOpen(true)}>Nouveau parent</Button>} />
        ) : (
          <>
            <Table
              head={
                <>
                  <th className="th">Parent</th>
                  <th className="th">Contact</th>
                  <th className="th">Adresse</th>
                  <th className="th text-right">Actions</th>
                </>
              }
            >
              {q.data.items.map((p) => (
                <tr key={p.id}>
                  <td className="td">
                    <p className="font-semibold text-navy-950">{p.nom} {p.prenom}</p>
                    <p className="text-xs text-slate-400">ID {p.id}</p>
                  </td>
                  <td className="td">
                    <p className="flex items-center gap-1.5"><Phone className="size-3.5 text-slate-400" />{p.telephone}{p.telephone2 ? ` · ${p.telephone2}` : ""}</p>
                    {p.email && <p className="mt-0.5 flex items-center gap-1.5 text-xs text-slate-500"><Mail className="size-3.5" />{p.email}</p>}
                  </td>
                  <td className="td max-w-xs truncate text-slate-500"><MapPin className="mr-1.5 inline size-3.5" />{p.adresse}</td>
                  <td className="td">
                    <div className="flex justify-end gap-0.5">
                      <IconButton icon={Pencil} label="Modifier" onClick={() => { setEditing(p); setFormOpen(true); }} />
                      <IconButton icon={Wallet} label="Situation financière" tone="gold" onClick={() => setSituation(p)} />
                    </div>
                  </td>
                </tr>
              ))}
            </Table>
            <Pagination page={q.data.page} totalPages={q.data.totalPages} totalCount={q.data.totalCount} onChange={setPage} />
          </>
        )}
      </Card>

      <ParentFormModal open={formOpen} parent={editing} onClose={() => { setFormOpen(false); setEditing(null); }} />
      <Modal open={!!situation} onClose={() => setSituation(null)} title="Situation financière de la famille" description={situation ? `${situation.nom} ${situation.prenom} — tous les enfants cumulés` : ""}>
        {sit.isLoading ? <Spinner /> : sit.error ? <ErrorBox message={getErrorMessage(sit.error)} /> : sit.data && <SituationView s={sit.data} />}
      </Modal>
    </>
  );
}
