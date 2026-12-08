import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { AlertCircle, FileDown } from "lucide-react";
import { etatsApi } from "@/services/api";
import { safeDownload } from "@/hooks/useApiMutation";
import { Button, Card, ErrorBox, PageHeader, Spinner } from "@/components/ui";
import { ClasseSelect } from "@/components/pickers";
import { AutoTable, ScalarStats, splitResponse } from "@/components/data";
import { getErrorMessage } from "@/lib/http";
import { humanize } from "@/lib/format";
import { MOIS } from "@/lib/enums";

export default function ImpayesPage() {
  const [classeId, setClasseId] = useState("");
  const [mois, setMois] = useState("");
  const [annee, setAnnee] = useState("");
  const filtres = { classeId, mois, annee };

  const q = useQuery({ queryKey: ["etats", "impayes", filtres], queryFn: () => etatsApi.impayes(filtres) });
  const { scalars, arrays } = splitResponse(q.data);

  return (
    <>
      <PageHeader
        icon={AlertCircle}
        title="État des impayés"
        subtitle="Mensualités non réglées, par classe et par mois."
        actions={<Button variant="gold" icon={FileDown} onClick={() => safeDownload(() => etatsApi.impayesPdf(filtres))}>Exporter en PDF</Button>}
      />

      <div className="mb-6 grid gap-3 sm:grid-cols-3">
        <ClasseSelect value={classeId} onChange={setClasseId} />
        <select className="input" value={mois} onChange={(e) => setMois(e.target.value)}>
          <option value="">Tous les mois</option>
          {MOIS.map((m, i) => <option key={m} value={i + 1}>{m}</option>)}
        </select>
        <input className="input" type="number" min={2000} max={2100} placeholder="Année (ex. 2026)" value={annee} onChange={(e) => setAnnee(e.target.value)} />
      </div>

      {q.isLoading ? (
        <Spinner />
      ) : q.error ? (
        <ErrorBox message={getErrorMessage(q.error)} />
      ) : (
        <div className="space-y-6">
          <ScalarStats entries={scalars} />
          {arrays.map(([key, rows]) => (
            <Card key={key} title={humanize(key)} padded={false}>
              <AutoTable rows={rows} hidden={["id"]} emptyLabel="Aucun impayé 🎉" />
            </Card>
          ))}
        </div>
      )}
    </>
  );
}
