/* Sélecteurs métier qui tiennent compte des rôles autorisés par l'API. */
import { useEffect, useRef, useState, type ReactNode } from "react";
import { useQuery } from "@tanstack/react-query";
import { Loader2, Search, X } from "lucide-react";
import { anneesApi, classesApi } from "@/services/api";
import { useAuth } from "@/auth/AuthContext";
import { useDebounce } from "@/hooks/useDebounce";

/**
 * Années scolaires.
 * GET /api/annees-scolaires est réservé à la Direction : pour le Secrétariat on
 * déduit les années à partir des classes existantes.
 */
export function useAnneesOptions() {
  const { hasRole } = useAuth();
  const isDirection = hasRole("Direction");
  const canClasses = hasRole("Direction", "Secretariat");

  const annees = useQuery({ queryKey: ["annees"], queryFn: anneesApi.lister, enabled: isDirection });
  const classes = useQuery({
    queryKey: ["classes", "all-for-annees"],
    queryFn: () => classesApi.lister({ pageSize: 100 }),
    enabled: !isDirection && canClasses,
  });

  if (isDirection) {
    return {
      loading: annees.isLoading,
      options: (annees.data ?? []).map((a) => ({ id: a.id, label: a.libelle, courante: a.estCourante })),
    };
  }
  const map = new Map<number, string>();
  classes.data?.items.forEach((c) => map.set(c.anneeScolaireId, c.anneeScolaireLibelle ?? `Année #${c.anneeScolaireId}`));
  return {
    loading: classes.isLoading,
    options: [...map.entries()].map(([id, label]) => ({ id, label, courante: false })),
  };
}

export function AnneeSelect({
  value, onChange, allowEmpty = true, emptyLabel = "Année courante",
}: { value: string; onChange: (v: string) => void; allowEmpty?: boolean; emptyLabel?: string }) {
  const { options, loading } = useAnneesOptions();
  return (
    <select className="input" value={value} onChange={(e) => onChange(e.target.value)} disabled={loading}>
      {allowEmpty && <option value="">{emptyLabel}</option>}
      {!allowEmpty && !value && <option value="">— Choisir —</option>}
      {options.map((o) => (
        <option key={o.id} value={o.id}>
          {o.label}
          {o.courante ? " (courante)" : ""}
        </option>
      ))}
    </select>
  );
}

/** Classes — masqué pour le rôle Caissier (pas d'accès à GET /api/classes). */
export function ClasseSelect({
  value, onChange, anneeScolaireId, emptyLabel = "Toutes les classes", allowEmpty = true,
}: {
  value: string;
  onChange: (v: string) => void;
  anneeScolaireId?: string;
  emptyLabel?: string;
  allowEmpty?: boolean;
}) {
  const { hasRole } = useAuth();
  const enabled = hasRole("Direction", "Secretariat");
  const { data, isLoading } = useQuery({
    queryKey: ["classes", "select", anneeScolaireId ?? ""],
    queryFn: () => classesApi.lister({ anneeScolaireId, pageSize: 100 }),
    enabled,
  });
  if (!enabled) return null;
  return (
    <select className="input" value={value} onChange={(e) => onChange(e.target.value)} disabled={isLoading}>
      {allowEmpty ? <option value="">{emptyLabel}</option> : <option value="">— Choisir une classe —</option>}
      {data?.items.map((c) => (
        <option key={c.id} value={c.id}>
          {c.nom}
          {c.anneeScolaireLibelle ? ` · ${c.anneeScolaireLibelle}` : ""}
        </option>
      ))}
    </select>
  );
}

export function canListClasses(role?: string) {
  return role === "Direction" || role === "Secretariat";
}

/** Champ de recherche avec liste déroulante (élèves, parents…) */
export function SearchPicker<T extends { id: number }>({
  queryKey, fetcher, renderItem, selected, onSelect, placeholder = "Rechercher…",
}: {
  queryKey: string;
  fetcher: (q: string) => Promise<T[]>;
  renderItem: (item: T) => ReactNode;
  selected: T | null;
  onSelect: (item: T | null) => void;
  placeholder?: string;
}) {
  const [q, setQ] = useState("");
  const [open, setOpen] = useState(false);
  const dq = useDebounce(q);
  const ref = useRef<HTMLDivElement>(null);
  const { data, isFetching } = useQuery({
    queryKey: [queryKey, "picker", dq],
    queryFn: () => fetcher(dq),
    enabled: open,
  });

  useEffect(() => {
    const h = (e: MouseEvent) => ref.current && !ref.current.contains(e.target as Node) && setOpen(false);
    document.addEventListener("mousedown", h);
    return () => document.removeEventListener("mousedown", h);
  }, []);

  if (selected) {
    return (
      <div className="flex items-center justify-between gap-3 rounded-xl border border-navy-200 bg-navy-50/60 px-3.5 py-2.5">
        <div className="min-w-0 text-sm">{renderItem(selected)}</div>
        <button type="button" onClick={() => onSelect(null)} className="text-slate-400 hover:text-rose-500">
          <X className="size-4" />
        </button>
      </div>
    );
  }

  return (
    <div className="relative" ref={ref}>
      <Search className="pointer-events-none absolute left-3.5 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
      <input
        className="input pl-10"
        placeholder={placeholder}
        value={q}
        onFocus={() => setOpen(true)}
        onChange={(e) => {
          setQ(e.target.value);
          setOpen(true);
        }}
      />
      {open && (
        <div className="absolute z-20 mt-1.5 max-h-64 w-full overflow-y-auto rounded-xl border border-slate-200 bg-white p-1 shadow-pop">
          {isFetching && (
            <div className="flex items-center gap-2 px-3 py-2 text-sm text-slate-500">
              <Loader2 className="size-4 animate-spin" /> Recherche…
            </div>
          )}
          {!isFetching && !data?.length && <div className="px-3 py-2 text-sm text-slate-400">Aucun résultat</div>}
          {data?.map((item) => (
            <button
              type="button"
              key={item.id}
              onClick={() => {
                onSelect(item);
                setOpen(false);
                setQ("");
              }}
              className="block w-full rounded-lg px-3 py-2 text-left text-sm hover:bg-navy-50"
            >
              {renderItem(item)}
            </button>
          ))}
        </div>
      )}
    </div>
  );
}
