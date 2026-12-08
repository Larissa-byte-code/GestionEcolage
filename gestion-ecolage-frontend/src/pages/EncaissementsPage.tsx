import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { CircleDollarSign, FileDown } from "lucide-react";
import { etatsApi } from "@/services/api";
import { safeDownload } from "@/hooks/useApiMutation";
import { Button, Card, ErrorBox, Field, PageHeader, Spinner } from "@/components/ui";
import { ClasseSelect } from "@/components/pickers";
import { AutoTable, ScalarStats, splitResponse } from "@/components/data";
import { firstDayOfMonthIso, humanize, todayIso } from "@/lib/format";
import { getErrorMessage } from "@/lib/http";

export default function EncaissementsPage() {
  const [dateDebut, setDateDebut] = useState(firstDayOfMonthIso());
  const [dateFin, setDateFin] = useState(todayIso());
  const [classeId, setClasseId] = useState("");
  const filtres = { dateDebut, dateFin, classeId };

  const q = useQuery({ queryKey: ["etats", "encaissements", filtres], queryFn: () => etatsApi.encaissements(filtres) });
  const { scalars, arrays } = splitResponse(q.data);

  return (
    <>
      <PageHeader
        icon={CircleDollarSign}
        title="Journal des encaissements"
        subtitle="Recettes sur la période, avec sous-totaux Espèces et Mobile Money."
        actions={<Button variant="gold" icon={FileDown} onClick={() => safeDownload(() => etatsApi.encaissementsPdf(filtres))}>Exporter en PDF</Button>}
      />

      <div className="mb-6 grid gap-3 sm:grid-cols-3">
        <Field label="Du"><input type="date" className="input" value={dateDebut} onChange={(e) => setDateDebut(e.target.value)} /></Field>
        <Field label="Au"><input type="date" className="input" value={dateFin} onChange={(e) => setDateFin(e.target.value)} /></Field>
        <Field label="Classe"><ClasseSelect value={classeId} onChange={setClasseId} /></Field>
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
              <AutoTable rows={rows} hidden={["id"]} emptyLabel="Aucun encaissement sur la période" />
            </Card>
          ))}
        </div>
      )}
    </>
  );
}
