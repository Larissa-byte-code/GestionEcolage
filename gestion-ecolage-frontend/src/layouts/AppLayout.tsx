import { useState } from "react";
import { NavLink, Outlet, useLocation } from "react-router-dom";
import { clsx } from "clsx";
import {
  AlertCircle, BookOpenCheck, CalendarRange, CircleDollarSign, FileSpreadsheet, GraduationCap,
  LayoutDashboard, LogOut, Menu, ReceiptText, School, ScrollText, Search, Tags, UserCog, Users, X,
  type LucideIcon,
} from "lucide-react";
import { useAuth } from "@/auth/AuthContext";
import { ROLE_LABEL } from "@/lib/enums";
import type { RoleUtilisateur } from "@/types/api";

const ALL: RoleUtilisateur[] = ["Direction", "Secretariat", "Caissier"];
const DS: RoleUtilisateur[] = ["Direction", "Secretariat"];
const DC: RoleUtilisateur[] = ["Direction", "Caissier"];
const D: RoleUtilisateur[] = ["Direction"];

interface NavItem { to: string; label: string; icon: LucideIcon; roles: RoleUtilisateur[] }
const NAV: { section: string; items: NavItem[] }[] = [
  {
    section: "Général",
    items: [
      { to: "/", label: "Tableau de bord", icon: LayoutDashboard, roles: ALL },
      { to: "/situation", label: "Situation financière", icon: Search, roles: ALL },
    ],
  },
  {
    section: "Scolarité",
    items: [
      { to: "/eleves", label: "Élèves", icon: GraduationCap, roles: DS },
      { to: "/parents", label: "Parents", icon: Users, roles: DS },
      { to: "/classes", label: "Classes", icon: School, roles: DS },
      { to: "/inscriptions", label: "Inscriptions", icon: BookOpenCheck, roles: DS },
      { to: "/import", label: "Import Excel", icon: FileSpreadsheet, roles: DS },
    ],
  },
  {
    section: "Finances",
    items: [
      { to: "/paiements", label: "Paiements", icon: ReceiptText, roles: ALL },
      { to: "/impayes", label: "Impayés", icon: AlertCircle, roles: ALL },
      { to: "/encaissements", label: "Encaissements", icon: CircleDollarSign, roles: DC },
    ],
  },
  {
    section: "Administration",
    items: [
      { to: "/annees", label: "Années scolaires", icon: CalendarRange, roles: D },
      { to: "/tarifs", label: "Tarifs", icon: Tags, roles: D },
      { to: "/utilisateurs", label: "Utilisateurs", icon: UserCog, roles: D },
      { to: "/audit", label: "Journal d'audit", icon: ScrollText, roles: D },
    ],
  },
];

function Sidebar({ onNavigate }: { onNavigate?: () => void }) {
  const { user, logout } = useAuth();
  const initials = (user?.nomComplet ?? "?")
    .split(" ")
    .map((p) => p[0])
    .slice(0, 2)
    .join("")
    .toUpperCase();

  return (
    <div className="flex h-full flex-col bg-navy-950 text-navy-100">
      <div className="flex items-center gap-3 px-6 py-6">
        <div className="flex size-10 items-center justify-center rounded-xl bg-gradient-to-br from-gold-300 to-gold-500 text-navy-950 shadow-lg shadow-gold-500/20">
          <GraduationCap className="size-5" />
        </div>
        <div>
          <p className="text-base font-extrabold tracking-tight text-white">GestionEcolage</p>
          <p className="text-[11px] font-medium uppercase tracking-widest text-navy-300">Espace école</p>
        </div>
      </div>

      <nav className="flex-1 space-y-6 overflow-y-auto px-3 pb-6">
        {NAV.map((group) => {
          const items = group.items.filter((i) => user && i.roles.includes(user.role));
          if (!items.length) return null;
          return (
            <div key={group.section}>
              <p className="mb-2 px-3 text-[11px] font-bold uppercase tracking-widest text-navy-400">
                {group.section}
              </p>
              <ul className="space-y-0.5">
                {items.map((item) => (
                  <li key={item.to}>
                    <NavLink
                      to={item.to}
                      end={item.to === "/"}
                      onClick={onNavigate}
                      className={({ isActive }) =>
                        clsx(
                          "group relative flex items-center gap-3 rounded-xl px-3 py-2.5 text-sm font-medium transition",
                          isActive
                            ? "bg-white/10 text-white"
                            : "text-navy-200 hover:bg-white/5 hover:text-white",
                        )
                      }
                    >
                      {({ isActive }) => (
                        <>
                          {isActive && (
                            <span className="absolute left-0 top-1/2 h-5 w-1 -translate-y-1/2 rounded-r-full bg-gold-400" />
                          )}
                          <item.icon className={clsx("size-[18px]", isActive ? "text-gold-400" : "text-navy-300")} />
                          {item.label}
                        </>
                      )}
                    </NavLink>
                  </li>
                ))}
              </ul>
            </div>
          );
        })}
      </nav>

      <div className="border-t border-white/10 p-4">
        <div className="flex items-center gap-3 rounded-xl bg-white/5 p-3">
          <div className="flex size-9 items-center justify-center rounded-full bg-navy-700 text-xs font-bold text-white">
            {initials}
          </div>
          <div className="min-w-0 flex-1">
            <p className="truncate text-sm font-semibold text-white">{user?.nomComplet}</p>
            <p className="truncate text-xs text-gold-300">{user ? ROLE_LABEL[user.role] : ""}</p>
          </div>
          <button
            onClick={logout}
            title="Se déconnecter"
            className="rounded-lg p-2 text-navy-300 transition hover:bg-white/10 hover:text-white"
          >
            <LogOut className="size-4" />
          </button>
        </div>
      </div>
    </div>
  );
}

export default function AppLayout() {
  const [mobileOpen, setMobileOpen] = useState(false);
  const location = useLocation();

  return (
    <div className="min-h-screen">
      {/* Sidebar desktop */}
      <aside className="fixed inset-y-0 left-0 z-30 hidden w-72 lg:block">
        <Sidebar />
      </aside>

      {/* Sidebar mobile */}
      {mobileOpen && (
        <div className="fixed inset-0 z-40 lg:hidden">
          <div className="absolute inset-0 animate-fade-in bg-navy-950/60" onClick={() => setMobileOpen(false)} />
          <div className="relative h-full w-72 animate-slide-up">
            <Sidebar onNavigate={() => setMobileOpen(false)} />
            <button
              onClick={() => setMobileOpen(false)}
              className="absolute right-3 top-6 rounded-lg p-1.5 text-navy-200 hover:bg-white/10"
            >
              <X className="size-5" />
            </button>
          </div>
        </div>
      )}

      <div className="lg:pl-72">
        <header className="sticky top-0 z-20 flex items-center gap-3 border-b border-slate-200/70 bg-white/80 px-4 py-3 backdrop-blur lg:hidden">
          <button onClick={() => setMobileOpen(true)} className="rounded-lg p-2 text-navy-900 hover:bg-slate-100">
            <Menu className="size-5" />
          </button>
          <span className="font-bold text-navy-950">GestionEcolage</span>
        </header>
        <main key={location.pathname} className="mx-auto max-w-7xl animate-fade-in px-4 py-8 sm:px-6 lg:px-10">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
