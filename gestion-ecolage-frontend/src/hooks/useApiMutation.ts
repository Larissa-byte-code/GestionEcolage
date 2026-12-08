import { useMutation, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";
import { getErrorMessage } from "@/lib/http";

/**
 * useMutation + toast d'erreur ProblemDetails + invalidation des requêtes liées.
 */
export function useApiMutation<TVars, TData = unknown>(
  fn: (vars: TVars) => Promise<TData>,
  opts: { invalidate?: string[][]; success?: string | ((d: TData) => string); onSuccess?: (d: TData) => void } = {},
) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: fn,
    onSuccess: (data) => {
      opts.invalidate?.forEach((key) => qc.invalidateQueries({ queryKey: key }));
      if (opts.success) toast.success(typeof opts.success === "function" ? opts.success(data) : opts.success);
      opts.onSuccess?.(data);
    },
    onError: (err) => toast.error(getErrorMessage(err)),
  });
}

/** Lance un téléchargement avec un toast d'erreur. */
export async function safeDownload(fn: () => Promise<void>) {
  const id = toast.loading("Préparation du fichier…");
  try {
    await fn();
    toast.success("Téléchargement lancé", { id });
  } catch (err) {
    toast.error(getErrorMessage(err), { id });
  }
}
