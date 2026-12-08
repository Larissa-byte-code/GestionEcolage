import { Navigate, Outlet, useLocation } from "react-router-dom";
import { ShieldAlert } from "lucide-react";
import { useAuth } from "./AuthContext";
import type { RoleUtilisateur } from "@/types/api";
import { EmptyState } from "@/components/ui";

export function RequireAuth() {
  const { isAuthenticated } = useAuth();
  const location = useLocation();
  if (!isAuthenticated) return <Navigate to="/login" replace state={{ from: location }} />;
  return <Outlet />;
}

export function RequireRole({ roles }: { roles: RoleUtilisateur[] }) {
  const { hasRole } = useAuth();
  if (!hasRole(...roles)) {
    return (
      <EmptyState
        icon={ShieldAlert}
        title="Accès refusé"
        description="Ton rôle ne permet pas d'accéder à cette page."
      />
    );
  }
  return <Outlet />;
}

/** Affiche ses enfants seulement si l'utilisateur a l'un des rôles */
export function Can({ roles, children }: { roles: RoleUtilisateur[]; children: React.ReactNode }) {
  const { hasRole } = useAuth();
  return hasRole(...roles) ? <>{children}</> : null;
}
