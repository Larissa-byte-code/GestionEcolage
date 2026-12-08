import { useState, type FormEvent } from "react";
import { useQuery } from "@tanstack/react-query";
import { CalendarRange, CheckCircle2, Plus, Star } from "lucide-react";
import { anneesApi } from "@/services/api";
import { useApiMutation } from "@/hooks/useApiMutation";
import { Badge, Button, Card, EmptyState, ErrorBox, Field, Modal, PageHeader, Spinner } from "@/components/ui";
import { formatDate } from "@/lib/format";
import { getErrorMessage } from "@/lib/http";
import type { AnneeScolaireRequest } from "@/types/api";

function defaultAnnee(): AnneeScolaireRequest {
  const y = new Date().getMonth() >= 6 ? new Date().getFullYear() : new Date().getFullYear() - 1;
  return { libelle: `${y}-${y + 1}`, dateDebut: `${y}-09-01`, dateFin: `${y + 1}-06-30`, estCourante: true };
}

export default function AnneesPage() {
  const [open, setOpen] = useState(false);
  const [form, setForm] = useState<AnneeScolaireRequest>(defaultAnnee);
  const q = useQuery({ queryKey: ["annees"], queryFn: anneesApi.lister });

  const creer = useApiMutation(anneesApi.creer, {
    invalidate: [["annees"]],
    success: (a) => `Année ${a.libelle} créée`,
    onSuccess: () => setOpen(false),
  });
  const courante = useApiMutation((id: number) => anneesApi.definirCourante(id), {
    invalidate: [["annees"], ["tarifs"], ["dashboard"]],
    success: "Année courante mise à jour",
  });

  const submit = (e: FormEvent) => { e.preventDefault(); creer.mutate(form); };
  const sorted = [...(q.data ?? [])].sort((a, b) => b.dateDebut.localeCompare(a.dateDebut));

  return (
    <>
      <PageHeader
        icon={CalendarRange}
        title="Années scolaires"
        subtitle="L'année courante sert de valeur par défaut pour les tarifs, situations et états."
        actions={<Button icon={Plus} onClick={() => { setForm(defaultAnnee()); setOpen(true); }}>Nouvelle année</Button>}
      />

      {q.isLoading ? (
        <Spinner />
      ) : q.error ? (
        <ErrorBox message={getErrorMessage(q.error)} />
      ) : !sorted.length ? (
        <Card><EmptyState icon={CalendarRange} title="Aucune année scolaire" description="Commence par créer l'année en cours." /></Card>
      ) : (
        <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
          {sorted.map((a) => (
            <div
              key={a.id}
              className={`rounded-2xl border p-5 shadow-card transition ${
                a.estCourante ? "border-navy-800 bg-navy-950 text-white" : "border-slate-200/70 bg-white"
              }`}
            >
              <div className="flex items-start justify-between">
                <p className={`text-2xl font-extrabold tracking-tight ${a.estCourante ? "text-white" : "text-navy-950"}`}>{a.libelle}</p>
                {a.estCourante ? <Badge tone="gold"><Star className="size-3" /> Courante</Badge> : <Badge tone="slate">#{a.id}</Badge>}
              </div>
              <p className={`mt-2 text-sm ${a.estCourante ? "text-navy-200" : "text-slate-500"}`}>
                Du {formatDate(a.dateDebut)} au {formatDate(a.dateFin)}
              </p>
              {!a.estCourante && (
                <Button size="sm" variant="secondary" icon={CheckCircle2} className="mt-4" loading={courante.isPending && courante.variables === a.id} onClick={() => courante.mutate(a.id)}>
                  Définir comme courante
                </Button>
              )}
            </div>
          ))}
        </div>
      )}

      <Modal
        open={open}
        onClose={() => setOpen(false)}
        title="Nouvelle année scolaire"
        footer={
          <>
            <Button variant="secondary" onClick={() => setOpen(false)}>Annuler</Button>
            <Button form="annee-form" type="submit" loading={creer.isPending}>Créer</Button>
          </>
        }
      >
        <form id="annee-form" onSubmit={submit} className="grid gap-4 sm:grid-cols-2">
          <Field label="Libellé" required className="sm:col-span-2">
            <input className="input" required value={form.libelle} onChange={(e) => setForm({ ...form, libelle: e.target.value })} placeholder="2026-2027" />
          </Field>
          <Field label="Date de début" required>
            <input type="date" className="input" required value={form.dateDebut} onChange={(e) => setForm({ ...form, dateDebut: e.target.value })} />
          </Field>
          <Field label="Date de fin" required>
            <input type="date" className="input" required value={form.dateFin} onChange={(e) => setForm({ ...form, dateFin: e.target.value })} />
          </Field>
          <label className="flex cursor-pointer items-center gap-3 rounded-xl border border-slate-200 p-3.5 text-sm sm:col-span-2">
            <input type="checkbox" className="size-4 accent-navy-800" checked={form.estCourante} onChange={(e) => setForm({ ...form, estCourante: e.target.checked })} />
            Définir comme année courante
          </label>
        </form>
      </Modal>
    </>
  );
}
