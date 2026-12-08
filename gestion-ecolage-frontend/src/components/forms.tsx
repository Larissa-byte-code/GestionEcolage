/* Formulaires partagés entre plusieurs pages */
import { useState, type FormEvent } from "react";
import { elevesApi, inscriptionsApi } from "@/services/api";
import { useApiMutation } from "@/hooks/useApiMutation";
import { Button, Field } from "./ui";
import { AnneeSelect, ClasseSelect, SearchPicker } from "./pickers";
import { todayIso } from "@/lib/format";
import type { EleveResponse, InscriptionResponse } from "@/types/api";

/** POST /api/inscriptions — génère les 10 mensualités si le tarif du cycle existe */
export function InscriptionForm({
  eleveInitial = null, onDone,
}: { eleveInitial?: EleveResponse | null; onDone?: (i: InscriptionResponse) => void }) {
  const [eleve, setEleve] = useState<EleveResponse | null>(eleveInitial);
  const [annee, setAnnee] = useState("");
  const [classeId, setClasseId] = useState("");
  const [date, setDate] = useState(todayIso());

  const m = useApiMutation(inscriptionsApi.creer, {
    invalidate: [["classes"], ["inscription"]],
    success: (i) => `Inscription #${i.id} créée`,
    onSuccess: (i) => {
      onDone?.(i);
      if (!eleveInitial) setEleve(null);
      setClasseId("");
    },
  });

  const submit = (e: FormEvent) => {
    e.preventDefault();
    if (!eleve || !classeId) return;
    m.mutate({ eleveId: eleve.id, classeId: Number(classeId), dateInscription: date });
  };

  return (
    <form onSubmit={submit} className="space-y-4">
      {!eleveInitial && (
        <Field label="Élève" required>
          <SearchPicker<EleveResponse>
            queryKey="eleves"
            fetcher={(r) => elevesApi.lister({ recherche: r, estActif: true, pageSize: 10 }).then((x) => x.items)}
            selected={eleve}
            onSelect={setEleve}
            placeholder="Nom, prénom ou matricule"
            renderItem={(e) => (
              <span>
                <strong className="text-navy-950">{e.nom} {e.prenom}</strong> <span className="text-slate-400">· {e.matricule}</span>
              </span>
            )}
          />
        </Field>
      )}
      <div className="grid gap-4 sm:grid-cols-2">
        <Field label="Année scolaire">
          <AnneeSelect value={annee} onChange={(v) => { setAnnee(v); setClasseId(""); }} emptyLabel="Toutes les années" />
        </Field>
        <Field label="Classe" required>
          <ClasseSelect value={classeId} onChange={setClasseId} anneeScolaireId={annee || undefined} allowEmpty={false} />
        </Field>
      </div>
      <Field label="Date d'inscription" required>
        <input type="date" className="input" value={date} onChange={(e) => setDate(e.target.value)} required />
      </Field>
      <div className="flex justify-end">
        <Button type="submit" loading={m.isPending} disabled={!eleve || !classeId}>
          Inscrire l'élève
        </Button>
      </div>
    </form>
  );
}
