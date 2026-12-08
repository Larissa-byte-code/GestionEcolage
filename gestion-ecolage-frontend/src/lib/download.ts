import { http, cleanParams } from "./http";

function filenameFromDisposition(header?: string): string | null {
  if (!header) return null;
  const star = /filename\*\s*=\s*(?:UTF-8'')?([^;]+)/i.exec(header);
  if (star) return decodeURIComponent(star[1].trim().replace(/^"|"$/g, ""));
  const plain = /filename\s*=\s*"?([^";]+)"?/i.exec(header);
  return plain ? plain[1].trim() : null;
}

/** Télécharge un fichier (PDF / XLSX) en respectant le nom envoyé par Content-Disposition. */
export async function downloadFile(
  url: string,
  fallbackName: string,
  params?: Record<string, unknown>,
) {
  const res = await http.get<Blob>(url, { params: cleanParams(params), responseType: "blob" });
  const name = filenameFromDisposition(res.headers["content-disposition"]) ?? fallbackName;
  const blobUrl = URL.createObjectURL(res.data);
  const a = document.createElement("a");
  a.href = blobUrl;
  a.download = name;
  document.body.appendChild(a);
  a.click();
  a.remove();
  setTimeout(() => URL.revokeObjectURL(blobUrl), 1000);
}
