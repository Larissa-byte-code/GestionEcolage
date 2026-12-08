import { useEffect, type ButtonHTMLAttributes, type ComponentType, type ReactNode } from "react";
import { createPortal } from "react-dom";
import { clsx } from "clsx";
import { ChevronLeft, ChevronRight, Inbox, Loader2, X, type LucideProps } from "lucide-react";

type Icon = ComponentType<LucideProps>;

/* ---------------- Button ---------------- */
type Variant = "primary" | "secondary" | "ghost" | "danger" | "gold";
const variants: Record<Variant, string> = {
  primary:
    "bg-navy-900 text-white hover:bg-navy-800 shadow-sm shadow-navy-900/20 focus-visible:ring-navy-200",
  secondary:
    "bg-white text-navy-900 border border-slate-200 hover:bg-slate-50 hover:border-slate-300 focus-visible:ring-navy-100",
  ghost: "text-slate-600 hover:bg-slate-100 hover:text-navy-900 focus-visible:ring-navy-100",
  danger: "bg-rose-600 text-white hover:bg-rose-700 focus-visible:ring-rose-200",
  gold: "bg-gold-400 text-navy-950 hover:bg-gold-300 shadow-sm shadow-gold-500/30 focus-visible:ring-gold-200",
};

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: Variant;
  size?: "sm" | "md";
  loading?: boolean;
  icon?: Icon;
}

export function Button({
  variant = "primary", size = "md", loading, icon: IconCmp, className, children, disabled, ...rest
}: ButtonProps) {
  return (
    <button
      {...rest}
      disabled={disabled || loading}
      className={clsx(
        "inline-flex items-center justify-center gap-2 rounded-xl font-semibold transition",
        "focus-visible:outline-none focus-visible:ring-4 disabled:cursor-not-allowed disabled:opacity-60",
        size === "sm" ? "px-3 py-1.5 text-xs" : "px-4 py-2.5 text-sm",
        variants[variant],
        className,
      )}
    >
      {loading ? (
        <Loader2 className="size-4 animate-spin" />
      ) : IconCmp ? (
        <IconCmp className={size === "sm" ? "size-3.5" : "size-4"} />
      ) : null}
      {children}
    </button>
  );
}

export function IconButton({
  icon: IconCmp, label, tone = "default", ...rest
}: { icon: Icon; label: string; tone?: "default" | "danger" | "gold" } & ButtonHTMLAttributes<HTMLButtonElement>) {
  return (
    <button
      {...rest}
      title={label}
      aria-label={label}
      className={clsx(
        "inline-flex size-8 items-center justify-center rounded-lg transition disabled:opacity-40",
        tone === "danger" && "text-rose-500 hover:bg-rose-50",
        tone === "gold" && "text-gold-600 hover:bg-gold-50",
        tone === "default" && "text-slate-500 hover:bg-navy-50 hover:text-navy-800",
      )}
    >
      <IconCmp className="size-4" />
    </button>
  );
}

/* ---------------- Layout blocks ---------------- */
export function PageHeader({
  title, subtitle, actions, icon: IconCmp,
}: { title: string; subtitle?: string; actions?: ReactNode; icon?: Icon }) {
  return (
    <div className="mb-6 flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between">
      <div className="flex items-center gap-3">
        {IconCmp && (
          <div className="flex size-11 items-center justify-center rounded-2xl bg-navy-900 text-gold-400 shadow-lg shadow-navy-900/20">
            <IconCmp className="size-5" />
          </div>
        )}
        <div>
          <h1 className="text-2xl font-bold tracking-tight text-navy-950">{title}</h1>
          {subtitle && <p className="mt-0.5 text-sm text-slate-500">{subtitle}</p>}
        </div>
      </div>
      {actions && <div className="flex flex-wrap items-center gap-2">{actions}</div>}
    </div>
  );
}

export function Card({
  children, className, title, actions, padded = true,
}: { children: ReactNode; className?: string; title?: ReactNode; actions?: ReactNode; padded?: boolean }) {
  return (
    <section className={clsx("rounded-2xl border border-slate-200/70 bg-white shadow-card", className)}>
      {(title || actions) && (
        <header className="flex items-center justify-between gap-3 border-b border-slate-100 px-5 py-4">
          <h2 className="text-sm font-bold text-navy-950">{title}</h2>
          {actions}
        </header>
      )}
      <div className={clsx(padded && "p-5")}>{children}</div>
    </section>
  );
}

export function Field({
  label, children, hint, required, className,
}: { label: string; children: ReactNode; hint?: string; required?: boolean; className?: string }) {
  return (
    <label className={clsx("block", className)}>
      <span className="label">
        {label} {required && <span className="text-rose-500">*</span>}
      </span>
      {children}
      {hint && <span className="mt-1 block text-xs text-slate-400">{hint}</span>}
    </label>
  );
}

/* ---------------- Badge ---------------- */
type Tone = "navy" | "green" | "red" | "amber" | "slate" | "gold" | "sky";
const tones: Record<Tone, string> = {
  navy: "bg-navy-50 text-navy-700 ring-navy-200",
  green: "bg-emerald-50 text-emerald-700 ring-emerald-200",
  red: "bg-rose-50 text-rose-700 ring-rose-200",
  amber: "bg-amber-50 text-amber-700 ring-amber-200",
  slate: "bg-slate-100 text-slate-600 ring-slate-200",
  gold: "bg-gold-50 text-gold-700 ring-gold-200",
  sky: "bg-sky-50 text-sky-700 ring-sky-200",
};
export function Badge({ tone = "navy", children, dot }: { tone?: Tone; children: ReactNode; dot?: boolean }) {
  return (
    <span
      className={clsx(
        "inline-flex items-center gap-1.5 rounded-full px-2.5 py-0.5 text-xs font-semibold ring-1 ring-inset",
        tones[tone],
      )}
    >
      {dot && <span className="size-1.5 rounded-full bg-current" />}
      {children}
    </span>
  );
}

/* ---------------- Stat card ---------------- */
export function StatCard({
  label, value, icon: IconCmp, tone = "navy", hint,
}: { label: string; value: ReactNode; icon?: Icon; tone?: "navy" | "gold" | "green" | "red"; hint?: string }) {
  const toneCls = {
    navy: "bg-navy-50 text-navy-700",
    gold: "bg-gold-100 text-gold-700",
    green: "bg-emerald-50 text-emerald-600",
    red: "bg-rose-50 text-rose-600",
  }[tone];
  return (
    <div className="rounded-2xl border border-slate-200/70 bg-white p-5 shadow-card">
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0">
          <p className="truncate text-xs font-semibold uppercase tracking-wide text-slate-500">{label}</p>
          <p className="mt-2 truncate text-2xl font-bold tracking-tight text-navy-950">{value}</p>
          {hint && <p className="mt-1 text-xs text-slate-400">{hint}</p>}
        </div>
        {IconCmp && (
          <div className={clsx("flex size-10 shrink-0 items-center justify-center rounded-xl", toneCls)}>
            <IconCmp className="size-5" />
          </div>
        )}
      </div>
    </div>
  );
}

/* ---------------- Feedback ---------------- */
export function Spinner({ label = "Chargement…" }: { label?: string }) {
  return (
    <div className="flex items-center justify-center gap-3 py-12 text-sm text-slate-500">
      <Loader2 className="size-5 animate-spin text-navy-500" />
      {label}
    </div>
  );
}

export function EmptyState({
  icon: IconCmp = Inbox, title, description, action,
}: { icon?: Icon; title: string; description?: string; action?: ReactNode }) {
  return (
    <div className="flex flex-col items-center justify-center px-6 py-14 text-center">
      <div className="mb-4 flex size-14 items-center justify-center rounded-2xl bg-navy-50 text-navy-400">
        <IconCmp className="size-7" />
      </div>
      <p className="font-semibold text-navy-950">{title}</p>
      {description && <p className="mt-1 max-w-sm text-sm text-slate-500">{description}</p>}
      {action && <div className="mt-5">{action}</div>}
    </div>
  );
}

export function ErrorBox({ message }: { message: string }) {
  return (
    <div className="rounded-xl border border-rose-200 bg-rose-50 px-4 py-3 text-sm text-rose-700">{message}</div>
  );
}

/* ---------------- Table ---------------- */
export function Table({ head, children }: { head: ReactNode; children: ReactNode }) {
  return (
    <div className="overflow-x-auto">
      <table className="min-w-full divide-y divide-slate-100">
        <thead className="bg-slate-50/70">
          <tr>{head}</tr>
        </thead>
        <tbody className="divide-y divide-slate-100 [&>tr]:transition [&>tr:hover]:bg-navy-50/40">{children}</tbody>
      </table>
    </div>
  );
}

export function Pagination({
  page, totalPages, totalCount, onChange,
}: { page: number; totalPages: number; totalCount: number; onChange: (p: number) => void }) {
  if (totalCount === 0) return null;
  return (
    <div className="flex items-center justify-between gap-3 border-t border-slate-100 px-5 py-3 text-sm">
      <span className="text-slate-500">
        <strong className="text-navy-900">{totalCount}</strong> résultat(s) · page {page} / {Math.max(totalPages, 1)}
      </span>
      <div className="flex gap-1">
        <IconButton icon={ChevronLeft} label="Précédent" disabled={page <= 1} onClick={() => onChange(page - 1)} />
        <IconButton
          icon={ChevronRight}
          label="Suivant"
          disabled={page >= totalPages}
          onClick={() => onChange(page + 1)}
        />
      </div>
    </div>
  );
}

/* ---------------- Segmented control ---------------- */
export function Segmented<T extends string>({
  value, onChange, options,
}: { value: T; onChange: (v: T) => void; options: { value: T; label: string; icon?: Icon }[] }) {
  return (
    <div className="inline-flex rounded-xl bg-slate-100 p-1">
      {options.map((o) => (
        <button
          key={o.value}
          type="button"
          onClick={() => onChange(o.value)}
          className={clsx(
            "inline-flex items-center gap-2 rounded-lg px-3.5 py-1.5 text-sm font-semibold transition",
            value === o.value ? "bg-white text-navy-900 shadow-sm" : "text-slate-500 hover:text-navy-800",
          )}
        >
          {o.icon && <o.icon className="size-4" />}
          {o.label}
        </button>
      ))}
    </div>
  );
}

/* ---------------- Modal ---------------- */
export function Modal({
  open, onClose, title, description, children, footer, size = "md",
}: {
  open: boolean;
  onClose: () => void;
  title: string;
  description?: string;
  children: ReactNode;
  footer?: ReactNode;
  size?: "sm" | "md" | "lg" | "xl";
}) {
  useEffect(() => {
    if (!open) return;
    const onKey = (e: KeyboardEvent) => e.key === "Escape" && onClose();
    document.addEventListener("keydown", onKey);
    document.body.style.overflow = "hidden";
    return () => {
      document.removeEventListener("keydown", onKey);
      document.body.style.overflow = "";
    };
  }, [open, onClose]);

  if (!open) return null;
  const width = { sm: "max-w-md", md: "max-w-xl", lg: "max-w-3xl", xl: "max-w-5xl" }[size];

  return createPortal(
    <div className="fixed inset-0 z-50 flex items-start justify-center overflow-y-auto p-4 sm:items-center">
      <div className="fixed inset-0 animate-fade-in bg-navy-950/50 backdrop-blur-sm" onClick={onClose} />
      <div className={clsx("relative w-full animate-slide-up rounded-2xl bg-white shadow-pop", width)}>
        <div className="flex items-start justify-between gap-4 border-b border-slate-100 px-6 py-5">
          <div>
            <h3 className="text-lg font-bold text-navy-950">{title}</h3>
            {description && <p className="mt-0.5 text-sm text-slate-500">{description}</p>}
          </div>
          <IconButton icon={X} label="Fermer" onClick={onClose} />
        </div>
        <div className="max-h-[70vh] overflow-y-auto px-6 py-5">{children}</div>
        {footer && (
          <div className="flex justify-end gap-2 rounded-b-2xl border-t border-slate-100 bg-slate-50/60 px-6 py-4">
            {footer}
          </div>
        )}
      </div>
    </div>,
    document.body,
  );
}
