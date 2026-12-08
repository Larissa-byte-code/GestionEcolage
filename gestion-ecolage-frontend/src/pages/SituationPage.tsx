import { useState } from "react";
import { useSearchParams } from "react-router-dom";
import { useQuery } from "@tanstack/react-query";
import { GraduationCap, Search, Users } from "lucide-react";
import { useAuth } from "@/auth/AuthContext";
import { elevesApi, parentsApi } from "@/services/api";
import { Card, EmptyState, ErrorBox, Field, PageHeader, Segmented, Spinner } from "@/components/ui";
import { AnneeSelect, SearchPicker } from "@/components/pickers";
import { SituationView } from "@/components/data";
import { getErrorMessage } from "@/lib/http";
import type { EleveResponse, ParentResponse } from "@/types/api";

type Cible = "eleve" | "parent";

export default function SituationPage() {
  const { hasRole } = useAuth();
  const canSearch = hasRole("Direction", "Secretariat");
  const [params] = useSearchParams();
  const [cible, setCible] = useState<Cible>((params.get("type") as Cible) ?? "eleve");
  const [id, setId] = useState(params.get("id") ?? "");
  const [eleve, setEleve] = useState<EleveResponse | null>(null);
  const [parent, setParent] = useState<ParentResponse | null>(null);
  const [annee, setAnnee] = useState("");

  const targetId = canSearch ? (cible === "eleve" ? eleve?.id : parent?.id) ?? (id ? Number(id) : undefined) : id ? Number(id) : undefined;

  const q = useQuery({
    queryKey: ["situation", cible, targetId, annee],
    queryFn: () =>
      cible === "eleve" ? elevesApi.situation(targetId!, annee || undefined) : parentsApi.situation(targetId!, annee || undefined),
    enabled: !!targetId,
  });

  return (
    <>
      <PageHeader
        icon={Search}
        title="Situation financière"
        subtitle="Ce qui est dû, payé et en retard pour un élève ou une famille."
      />
      <div className="grid gap-6 lg:grid-cols-[380px_1fr]">
        <Card title="Rechercher">
          <div className="space-y-4">
            <Segmented
              value={cible}
              onChange={(v) => {
                setCible(v);
                setId("");
              }}
              options={[
                { value: "eleve", label: "Élève", icon: GraduationCap },
                { value: "parent", label: "Parent", icon: Users },
              ]}
            />
            {canSearch ? (
              cible === "eleve" ? (
                <Field label="Élève">
                  <SearchPicker<EleveResponse>
                    queryKey="eleves"
                    fetcher={(r) => elevesApi.lister({ recherche: r, pageSize: 10 }).then((x) => x.items)}
                    selected={eleve}
                    onSelect={(e) => {
                      setEleve(e);
                      setId("");
                    }}
                    placeholder="Nom, prénom ou matricule"
                    renderItem={(e) => (
                      <span>
                        <strong className="text-navy-950">{e.nom} {e.prenom}</strong>{" "}
                        <span className="text-slate-400">· {e.matricule}</span>
                      </span>
                    )}
                  />
                </Field>
              ) : (
                <Field label="Parent">
                  <SearchPicker<ParentResponse>
                    queryKey="parents"
                    fetcher={(r) => parentsApi.lister({ recherche: r, pageSize: 10 }).then((x) => x.items)}
                    selected={parent}
                    onSelect={(p) => {
                      setParent(p);
                      setId("");
                    }}
                    placeholder="Nom ou téléphone"
                    renderItem={(p) => (
                      <span>
                        <strong className="text-navy-950">{p.nom} {p.prenom}</strong>{" "}
                        <span className="text-slate-400">· {p.telephone}</span>
                      </span>
                    )}
                  />
                </Field>
              )
            ) : (
              <Field label={cible === "eleve" ? "ID de l'élève" : "ID du parent"} hint="Identifiant numérique (indiqué sur le reçu ou par le secrétariat).">
                <input className="input" type="number" min={1} value={id} onChange={(e) => setId(e.target.value)} />
              </Field>
            )}
            {canSearch && (
              <Field label="Année scolaire">
                <AnneeSelect value={annee} onChange={setAnnee} />
              </Field>
            )}
          </div>
        </Card>

        <div>
          {!targetId ? (
            <Card>
              <EmptyState title="Aucune sélection" description="Choisis un élève ou un parent pour afficher sa situation." />
            </Card>
          ) : q.isLoading ? (
            <Spinner />
          ) : q.error ? (
            <ErrorBox message={getErrorMessage(q.error)} />
          ) : q.data ? (
            <SituationView s={q.data} />
          ) : null}
        </div>
      </div>
    </>
  );
}
