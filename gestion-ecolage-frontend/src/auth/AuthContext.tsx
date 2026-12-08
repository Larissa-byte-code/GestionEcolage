import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from "react";
import { useQueryClient } from "@tanstack/react-query";
import { authApi } from "@/services/api";
import { sessionStorageKey } from "@/lib/http";
import type { LoginResponse, RoleUtilisateur } from "@/types/api";

interface AuthContextValue {
  user: LoginResponse | null;
  isAuthenticated: boolean;
  login: (email: string, motDePasse: string) => Promise<LoginResponse>;
  logout: () => void;
  hasRole: (...roles: RoleUtilisateur[]) => boolean;
}

const AuthContext = createContext<AuthContextValue | null>(null);

function loadSession(): LoginResponse | null {
  try {
    const raw = localStorage.getItem(sessionStorageKey);
    if (!raw) return null;
    const s = JSON.parse(raw) as LoginResponse;
    if (new Date(s.expirationUtc).getTime() <= Date.now()) {
      localStorage.removeItem(sessionStorageKey);
      return null;
    }
    return s;
  } catch {
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<LoginResponse | null>(loadSession);
  const qc = useQueryClient();

  const logout = useCallback(() => {
    localStorage.removeItem(sessionStorageKey);
    setUser(null);
    qc.clear();
  }, [qc]);

  const login = useCallback(async (email: string, motDePasse: string) => {
    const res = await authApi.login({ email, motDePasse });
    localStorage.setItem(sessionStorageKey, JSON.stringify(res));
    setUser(res);
    return res;
  }, []);

  // Déconnexion automatique à l'expiration du JWT ou sur 401
  useEffect(() => {
    const onExpired = () => logout();
    window.addEventListener("auth:expired", onExpired);
    let timer: number | undefined;
    if (user) {
      const ms = new Date(user.expirationUtc).getTime() - Date.now();
      // setTimeout déborde au-delà de ~24,8 jours (2^31-1 ms) et se déclencherait tout de suite
      if (ms <= 0) logout();
      else if (ms < 2_147_483_647) timer = window.setTimeout(logout, ms);
    }
    return () => {
      window.removeEventListener("auth:expired", onExpired);
      if (timer) clearTimeout(timer);
    };
  }, [user, logout]);

  const value = useMemo<AuthContextValue>(
    () => ({
      user,
      isAuthenticated: !!user,
      login,
      logout,
      hasRole: (...roles) => !!user && roles.includes(user.role),
    }),
    [user, login, logout],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

// eslint-disable-next-line react-refresh/only-export-components
export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth doit être utilisé dans <AuthProvider>");
  return ctx;
}
