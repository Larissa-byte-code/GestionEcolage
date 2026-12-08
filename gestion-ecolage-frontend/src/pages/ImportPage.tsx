import { useRef, useState, type DragEvent } from "react";
import { CheckCircle2, FileDown, FileSpreadsheet, FlaskConical, UploadCloud, XCircle } from "lucide-react";
import { importApi } from "@/services/api";
import { useApiMutation, safeDownload } from "@/hooks/useApiMutation";
import { Badge, Button, Card, Field, Modal, PageHeader } from "@/components/ui";
import { AnneeSelect } from "@/components/pickers";
import { AutoTable, ScalarStats, splitResponse } from "@/components/data";
import type { ImportElevesResponse } from "@/types/api";

export default function ImportPage() {
  const [fichier, setFichier] = useState<File | null>(null);
  const [annee, setAnnee] = useState("");
  const [drag, setDrag] = useState(false);
  const [confirm, setConfirm] = useState(false);
  const [result, setResult] = useState<{ simule: boolean; data: ImportElevesResponse } | null>(null);
  const inputRef = useRef<HTMLInputElement>(null);

  const m = useApiMutation(
    ({ simuler }: { simuler: boolean }) => importApi.importer(fichier!, simuler, annee || undefined),
    {
      invalidate: [["eleves"], ["parents"], ["classes"]],
      onSuccess: () => setConfirm(false),
    },
  );

  const run = (simuler: boolean) =>
    m.mutate({ simuler }, { onSuccess: (data) => setResult({ simule: simuler, data }) });

  const onDrop = (e: DragEvent) => {
    e.preventDefault();
    setDrag(false);
    const f = e.dataTransfer.files?.[0];
    if (f) { setFichier(f); setResult(null); }
  };

  const erreurs = result?.data.erreurs ?? [];
  const valides = result?.data.apercuValides ?? [];
  const { scalars } = splitResponse(
    result ? Object.fromEntries(Object.entries(result.data).filter(([k]) => k !== "simulation")) : undefined,
  );

  return (
    <>
      <PageHeader icon={FileSpreadsheet} title="Import Excel" subtitle="Élèves, parents et inscriptions en masse — avec simulation avant écriture." />

      <div className="grid gap-6 lg:grid-cols-3">
        <Card title="1 · Modèle">
          <p className="text-sm text-slate-500">Télécharge le fichier modèle, remplis une ligne par élève sans modifier les en-têtes.</p>
          <Button className="mt-4 w-full" variant="secondary" icon={FileDown} onClick={() => safeDownload(importApi.telechargerModele)}>
            Modele_Import_Eleves.xlsx
          </Button>
        </Card>

        <Card title="2 · Fichier" className="lg:col-span-2">
          <div
            onDragOver={(e) => { e.preventDefault(); setDrag(true); }}
            onDragLeave={() => setDrag(false)}
            onDrop={onDrop}
            onClick={() => inputRef.current?.click()}
            className={`flex cursor-pointer flex-col items-center justify-center rounded-2xl border-2 border-dashed px-6 py-10 text-center transition ${
              drag ? "border-navy-500 bg-navy-50" : "border-slate-200 hover:border-navy-300 hover:bg-slate-50"
            }`}
          >
            <UploadCloud className="size-10 text-navy-400" />
            {fichier ? (
              <p className="mt-3 font-semibold text-navy-950">{fichier.name} <span className="font-normal text-slate-400">· {(fichier.size / 1024).toFixed(0)} Ko</span></p>
            ) : (
              <p className="mt-3 text-sm text-slate-500"><strong className="text-navy-800">Clique</strong> ou glisse ton fichier .xlsx ici</p>
            )}
            <input
              ref={inputRef}
              type="file"
              hidden
              accept=".xlsx,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
              onChange={(e) => { setFichier(e.target.files?.[0] ?? null); setResult(null); e.target.value = ""; }}
            />
          </div>
          <div className="mt-4 grid gap-4 sm:grid-cols-[1fr_auto_auto] sm:items-end">
            <Field label="Année scolaire cible"><AnneeSelect value={annee} onChange={setAnnee} /></Field>
            <Button variant="secondary" icon={FlaskConical} disabled={!fichier} loading={m.isPending && m.variables?.simuler} onClick={() => run(true)}>
              Simuler
            </Button>
            <Button icon={UploadCloud} disabled={!fichier} onClick={() => setConfirm(true)}>Importer</Button>
          </div>
        </Card>
      </div>

      {result && (
        <div className="mt-8 space-y-6">
          <div className="flex items-center gap-3">
            <h2 className="text-lg font-bold text-navy-950">3 · Résultat</h2>
            {result.simule ? <Badge tone="sky">Simulation — rien n'a été écrit</Badge> : <Badge tone="green">Import réel effectué</Badge>}
          </div>
          {scalars.length > 0 ? (
            <ScalarStats entries={scalars} />
          ) : (
            <div className="grid gap-4 sm:grid-cols-2">
              <div className="flex items-center gap-3 rounded-2xl bg-emerald-50 p-5 text-emerald-700"><CheckCircle2 className="size-6" /><strong>{valides.length}</strong> ligne(s) valide(s)</div>
              <div className="flex items-center gap-3 rounded-2xl bg-rose-50 p-5 text-rose-700"><XCircle className="size-6" /><strong>{erreurs.length}</strong> erreur(s)</div>
            </div>
          )}
          {erreurs.length > 0 && (
            <Card title={<span className="text-rose-700">Erreurs ligne par ligne</span>} padded={false}>
              <AutoTable rows={erreurs} />
            </Card>
          )}
          <Card title="Aperçu des lignes valides" padded={false}>
            <AutoTable rows={valides} emptyLabel="Aucune ligne valide" />
          </Card>
          {result.simule && erreurs.length === 0 && valides.length > 0 && (
            <div className="flex justify-end">
              <Button icon={UploadCloud} onClick={() => setConfirm(true)}>Tout est bon : lancer l'import réel</Button>
            </div>
          )}
        </div>
      )}

      <Modal
        open={confirm}
        onClose={() => setConfirm(false)}
        size="sm"
        title="Lancer l'import réel ?"
        description="L'import est transactionnel : en cas d'erreur, rien n'est écrit. Pense à simuler d'abord."
        footer={
          <>
            <Button variant="secondary" onClick={() => setConfirm(false)}>Annuler</Button>
            <Button loading={m.isPending} onClick={() => run(false)}>Importer</Button>
          </>
        }
      >
        <p className="text-sm text-slate-600">Fichier : <strong className="text-navy-950">{fichier?.name}</strong></p>
      </Modal>
    </>
  );
}
