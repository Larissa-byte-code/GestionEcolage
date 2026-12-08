import { useState, type FormEvent } from "react";
import { useQuery } from "@tanstack/react-query";
import { Plus, UserCog } from "lucide-react";
import { authApi } from "@/services/api";
import { useApiMutation } from "@/hooks/useApiMutation";
import { Badge, Button, Card, EmptyState, ErrorBox, Field, Modal, PageHeader, Spinner, Table } from "@/components/ui";
import { ROLE_LABEL, ROLES } from "@/lib/enums";
import { formatDateTime } from "@/lib/format";
import { getErrorMessage } from "@/lib/http";
import type { CreerUtilisateurRequest, RoleUtilisateur } from "@/types/api";

const ROLE_TONE = { Direction: "navy", Secretariat: "sky", Caissier: "gold" } as const;
const EMPTY: CreerUtilisateurRequest = { email: "", nomComplet: "", motDePasse: "", role: "Caissier" };

export default function UtilisateursPage() {
  const [open, setOpen] = useState(false);
  const [form, setForm] = useState(EMPTY);
  const q = useQuery({ queryKey: ["utilisateurs"], queryFn: authApi.listerUtilisateurs });
  const m = useApiMutation(authApi.creerUtilisateur, {
    invalidate: [["utilisateurs"]],
    success: (u) => `Compte ${u.email} créé`,
    onSuccess: () => { setOpen(false); setForm(EMPTY); },
  });
  const submit = (e: FormEvent) => { e.preventDefault(); m.mutate(form); };

  return (
    <>
      <PageHeader
        icon={UserCog}
        title="Utilisateurs"
        subtitle="Comptes Direction, Secrétariat et Caisse."
        actions={<Button icon={Plus} onClick={() => setOpen(true)}>Nouveau compte</Button>}
      />
      <Card padded={false}>
        {q.isLoading ? (
          <Spinner />
        ) : q.error ? (
          <div className="p-5"><ErrorBox message={getErrorMessage(q.error)} /></div>
        ) : !q.data?.length ? (
          <EmptyState title="Aucun utilisateur" />
        ) : (
          <Table
            head={
              <>
                <th className="th">Utilisateur</th>
                <th className="th">Rôle</th>
                <th className="th">Statut</th>
                <th className="th">Créé le</th>
              </>
            }
          >
            {q.data.map((u) => (
              <tr key={u.id}>
                <td className="td">
                  <div className="flex items-center gap-3">
                    <div className="flex size-9 items-center justify-center rounded-full bg-navy-900 text-xs font-bold text-gold-400">
                      {u.nomComplet.split(" ").map((p) => p[0]).slice(0, 2).join("").toUpperCase()}
                    </div>
                    <div>
                      <p className="font-semibold text-navy-950">{u.nomComplet}</p>
                      <p className="text-xs text-slate-500">{u.email}</p>
                    </div>
                  </div>
                </td>
                <td className="td"><Badge tone={ROLE_TONE[u.role] ?? "slate"}>{ROLE_LABEL[u.role] ?? u.role}</Badge></td>
                <td className="td">{u.estActif === false ? <Badge tone="slate" dot>Inactif</Badge> : <Badge tone="green" dot>Actif</Badge>}</td>
                <td className="td text-slate-500">{formatDateTime(u.dateCreationUtc)}</td>
              </tr>
            ))}
          </Table>
        )}
      </Card>

      <Modal
        open={open}
        onClose={() => setOpen(false)}
        title="Nouveau compte"
        footer={
          <>
            <Button variant="secondary" onClick={() => setOpen(false)}>Annuler</Button>
            <Button form="user-form" type="submit" loading={m.isPending}>Créer le compte</Button>
          </>
        }
      >
        <form id="user-form" onSubmit={submit} className="grid gap-4 sm:grid-cols-2">
          <Field label="Nom complet" required className="sm:col-span-2">
            <input className="input" required value={form.nomComplet} onChange={(e) => setForm({ ...form, nomComplet: e.target.value })} placeholder="Rasoanaivo Hanta" />
          </Field>
          <Field label="Email" required>
            <input className="input" type="email" required value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} placeholder="caisse@ecole.mg" />
          </Field>
          <Field label="Mot de passe" required>
            <input className="input" type="password" required minLength={8} value={form.motDePasse} onChange={(e) => setForm({ ...form, motDePasse: e.target.value })} />
          </Field>
          <div className="sm:col-span-2">
            <span className="label">Rôle *</span>
            <div className="grid grid-cols-3 gap-2">
              {ROLES.map((r: RoleUtilisateur) => (
                <button
                  key={r}
                  type="button"
                  onClick={() => setForm({ ...form, role: r })}
                  className={`rounded-xl border-2 px-3 py-2.5 text-sm font-semibold transition ${
                    form.role === r ? "border-navy-800 bg-navy-50 text-navy-950" : "border-slate-200 text-slate-500 hover:border-slate-300"
                  }`}
                >
                  {ROLE_LABEL[r]}
                </button>
              ))}
            </div>
          </div>
        </form>
      </Modal>
    </>
  );
}
