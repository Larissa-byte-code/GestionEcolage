import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { ScrollText } from "lucide-react";
import { authApi } from "@/services/api";
import { Card, ErrorBox, PageHeader, Spinner } from "@/components/ui";
import { AutoTable } from "@/components/data";
import { getErrorMessage } from "@/lib/http";

export default function AuditPage() {
  const [limite, setLimite] = useState(50);
  const q = useQuery({ queryKey: ["audit", limite], queryFn: () => authApi.audit(limite) });

  return (
    <>
      <PageHeader
        icon={ScrollText}
        title="Journal d'audit"
        subtitle="Opérations sensibles : connexions, annulations, imports, changements de classe…"
        actions={
          <select className="input w-44" value={limite} onChange={(e) => setLimite(Number(e.target.value))}>
            {[20, 50, 100, 200].map((n) => <option key={n} value={n}>{n} dernières</option>)}
          </select>
        }
      />
      <Card padded={false}>
        {q.isLoading ? <Spinner /> : q.error ? <div className="p-5"><ErrorBox message={getErrorMessage(q.error)} /></div> : <AutoTable rows={q.data ?? []} emptyLabel="Journal vide" />}
      </Card>
    </>
  );
}
