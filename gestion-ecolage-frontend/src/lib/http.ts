import axios, { AxiosError } from "axios";
import type { ProblemDetails } from "@/types/api";

export const API_URL: string = import.meta.env.VITE_API_URL ?? "http://localhost:5248";
const SESSION_KEY = "ge.session";

export const sessionStorageKey = SESSION_KEY;

export function readToken(): string | null {
  try {
    const raw = localStorage.getItem(SESSION_KEY);
    return raw ? (JSON.parse(raw).token as string) : null;
  } catch {
    return null;
  }
}

export const http = axios.create({ baseURL: API_URL });

http.interceptors.request.use((config) => {
  const token = readToken();
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

http.interceptors.response.use(
  (res) => res,
  async (error: AxiosError) => {
    // Les réponses d'erreur des téléchargements (responseType blob) arrivent en Blob :
    // on les reconvertit en JSON pour lire le ProblemDetails.
    const data = error.response?.data;
    if (data instanceof Blob && data.type.includes("json")) {
      try {
        error.response!.data = JSON.parse(await data.text());
      } catch {
        /* ignore */
      }
    }
    const isLogin = error.config?.url?.includes("/api/auth/login");
    if (error.response?.status === 401 && !isLogin) {
      localStorage.removeItem(SESSION_KEY);
      window.dispatchEvent(new Event("auth:expired"));
    }
    return Promise.reject(error);
  },
);

/** Supprime les paramètres vides pour ne pas envoyer ?classeId= */
export function cleanParams(params?: Record<string, unknown>) {
  if (!params) return undefined;
  return Object.fromEntries(
    Object.entries(params).filter(([, v]) => v !== undefined && v !== null && v !== ""),
  );
}

/** Transforme n'importe quelle erreur (ProblemDetails .NET inclus) en message lisible. */
export function getErrorMessage(err: unknown): string {
  if (axios.isAxiosError(err)) {
    if (!err.response) return "Serveur injoignable. Vérifie que l'API est démarrée.";
    const status = err.response.status;
    const pd = err.response.data as ProblemDetails | string | undefined;
    if (typeof pd === "string" && pd.trim()) return pd;
    if (pd && typeof pd === "object") {
      if (pd.errors) {
        const msgs = Object.values(pd.errors).flat();
        if (msgs.length) return msgs.join(" • ");
      }
      if (pd.detail) return pd.detail;
      if (pd.title) return pd.title;
    }
    if (status === 401) return "Session expirée, reconnecte-toi.";
    if (status === 403) return "Accès refusé : ton rôle ne permet pas cette action.";
    if (status === 404) return "Ressource introuvable.";
    if (status === 409) return "Conflit : cet élément existe déjà.";
    return `Erreur ${status}`;
  }
  return err instanceof Error ? err.message : "Erreur inattendue";
}
