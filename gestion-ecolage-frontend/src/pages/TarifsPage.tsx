import { useEffect, useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { Baby, BookOpen, GraduationCap, Save, Tags, type LucideIcon } from "lucide-react";
import { anneesApi, tarifsApi } from "@/services/api";
import { useApiMutation } from "@/hooks/useApiMutation";
import { Button, ErrorBox, Field, PageHeader, Spinner } from "@/components/ui";
import { AnneeSelect } from "@/components/pickers";
import { CYCLE_LABEL, CYCLE_NIVEAUX, CYCLES } from "@/lib/enums";
import { formatAriary } from "@/lib/format";
import { getErrorMessage } from "@/lib/http";
import type { CycleScolaire } from "@/types/api";

const ICONS: Record<CycleScolaire, LucideIcon> = { PrescolairePrimaire: Baby, College: BookOpen, Lycee: GraduationCap };

function TarifCard({ cycle, anneeId, montantActuel }: { cycle: CycleScolaire; anneeId?: number; montantActuel?: number }) {
  const [montant, setMontant] = useState(montantActuel ? String(montantActuel) : "");
  useEffect(() => setMontant(montantActuel ? String(montantActuel) : ""), [montantActuel]);
  const m = useApiMutation(
    () => tarifsApi.enregistrer({ anneeScolaireId: anneeId!, cycle, montantMensuel: Number(montant) }),
    { invalidate: [["tarifs"]], success: `Tarif ${CYCLE_LABEL[cycle]} enregistré` },
  );
  const I = ICONS[cycle];
  const dirty = Number(montant) !== (montantActuel ?? 0);

  return (
    <div className="flex flex-col rounded-2xl border border-slate-200/70 bg-white p-6 shadow-card">
      <div className="flex items-center gap-3">
        <div className="flex size-12 items-center justify-center rounded-2xl bg-navy-900 text-gold-400"><I className="size-6" /></div>
        <div>
          <p className="font-bold text-navy-950">{CYCLE_LABEL[cycle]}</p>
          <p className="text-xs text-slate-500">{CYCLE_NIVEAUX[cycle]}</p>
        </div>
      </div>
      <p className="mt-6 text-xs font-semibold uppercase tracking-wide text-slate-500">Mensualité actuelle</p>
      <p className="text-3xl font-extrabold tracking-tight text-navy-950">{montantActuel ? formatAriary(montantActuel) : <span className="text-slate-300">Non défini</span>}</p>
      <p className="text-xs text-slate-400">{montantActuel ? `soit ${formatAriary(montantActuel * 10)} / an (10 mois)` : "Requis pour générer les échéances"}</p>
      <div className="mt-6 flex items-end gap-2">
        <Field label="Nouveau montant (Ar)" className="flex-1">
          <input className="input" type="number" min={0} step={1000} value={montant} onChange={(e) => setMontant(e.target.value)} placeholder="100000" />
        </Field>
        <Button icon={Save} disabled={!anneeId || !montant || !dirty} loading={m.isPending} onClick={() => m.mutate(undefined)}>OK</Button>
      </div>
    </div>
  );
}

export default function TarifsPage() {
  const [annee, setAnnee] = useState("");
  const annees = useQuery({ queryKey: ["annees"], queryFn: anneesApi.lister });
  const anneeId = annee ? Number(annee) : annees.data?.find((a) => a.estCourante)?.id;
  const q = useQuery({ queryKey: ["tarifs", annee], queryFn: () => tarifsApi.lister(annee || undefined) });

  return (
    <>
      <PageHeader icon={Tags} title="Tarifs d'écolage" subtitle="Montant mensuel par cycle — 10 mensualités de septembre à juin." />
      <div className="mb-6 max-w-xs">
        <AnneeSelect value={annee} onChange={setAnnee} />
      </div>
      {q.isLoading || annees.isLoading ? (
        <Spinner />
      ) : q.error ? (
        <ErrorBox message={getErrorMessage(q.error)} />
      ) : (
        <>
          {!anneeId && <div className="mb-4"><ErrorBox message="Aucune année courante : crée ou sélectionne une année scolaire." /></div>}
          <div className="grid gap-5 md:grid-cols-3">
            {CYCLES.map((c) => (
              <TarifCard key={`${c}-${anneeId}`} cycle={c} anneeId={anneeId} montantActuel={q.data?.find((t) => t.cycle === c)?.montantMensuel} />
            ))}
          </div>
        </>
      )}
    </>
  );
}
