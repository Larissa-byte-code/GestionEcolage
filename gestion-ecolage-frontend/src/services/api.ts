/* =====================================================================
 * Couche d'accès à l'API — les 37 endpoints, regroupés par module.
 * ===================================================================== */
import { http, cleanParams } from "@/lib/http";
import { downloadFile } from "@/lib/download";
import type {
  AnneeScolaireRequest, AnneeScolaireResponse, AnnulerPaiementRequest, ChangerClasseRequest,
  ClasseRequest, ClasseResponse, CreerUtilisateurRequest, EcheanceResponse, EleveClasseResponse,
  EleveParentResponse, EleveRequest, EleveResponse, EtatImpayesResponse, ImportElevesResponse,
  InscriptionRequest, InscriptionResponse, JournalAudit, JournalEncaissementsResponse, LoginRequest,
  LoginResponse, Niveau, PagedResponse, PaiementRequest, PaiementResponse, ParentRequest,
  ParentResponse, RattacherParentRequest, SituationFinanciereResponse, TarifRequest, TarifResponse,
  UtilisateurResponse,
} from "@/types/api";

type Id = number | string;

export async function listerToutesLesPages<T>(
  lister: (page: number, pageSize: number) => Promise<PagedResponse<T>>,
): Promise<PagedResponse<T>> {
  const pageSize = 50;
  const firstPage = await lister(1, pageSize);
  const items = [...firstPage.items];

  for (let page = 2; page <= firstPage.totalPages; page += 1) {
    const result = await lister(page, pageSize);
    items.push(...result.items);
  }

  return {
    ...firstPage,
    items,
    page: 1,
    pageSize: items.length,
    totalPages: firstPage.totalCount === 0 ? 0 : 1,
  };
}

/* ---------- Module 1 : Auth, utilisateurs & audit (4) ---------- */
export const authApi = {
  login: (body: LoginRequest) => http.post<LoginResponse>("/api/auth/login", body).then((r) => r.data),
  creerUtilisateur: (body: CreerUtilisateurRequest) =>
    http.post<UtilisateurResponse>("/api/auth/utilisateurs", body).then((r) => r.data),
  listerUtilisateurs: () => http.get<UtilisateurResponse[]>("/api/auth/utilisateurs").then((r) => r.data),
  audit: (limite = 50) =>
    http.get<JournalAudit[]>("/api/auth/audit", { params: { limite } }).then((r) => r.data),
};

/* ---------- Module 2 : Années scolaires (3) ---------- */
export const anneesApi = {
  creer: (body: AnneeScolaireRequest) =>
    http.post<AnneeScolaireResponse>("/api/annees-scolaires", body).then((r) => r.data),
  lister: () => http.get<AnneeScolaireResponse[]>("/api/annees-scolaires").then((r) => r.data),
  definirCourante: (id: Id) => http.put(`/api/annees-scolaires/${id}/courante`).then((r) => r.data),
};

/* ---------- Module 3 : Classes (4) ---------- */
export interface ClassesQuery { anneeScolaireId?: Id; niveau?: Niveau | ""; page?: number; pageSize?: number }
export const classesApi = {
  creer: (body: ClasseRequest) => http.post<ClasseResponse>("/api/classes", body).then((r) => r.data),
  lister: (q: ClassesQuery = {}) =>
    http.get<PagedResponse<ClasseResponse>>("/api/classes", { params: cleanParams({ ...q }) }).then((r) => r.data),
  eleves: (id: Id) => http.get<EleveClasseResponse[]>(`/api/classes/${id}/eleves`).then((r) => r.data),
  telechargerListe: (id: Id, nom = "classe") => downloadFile(`/api/classes/${id}/liste`, `Liste_Classe_${nom}.pdf`),
};

/* ---------- Module 4 : Élèves (6) ---------- */
export interface ElevesQuery { recherche?: string; estActif?: boolean | ""; page?: number; pageSize?: number }
export const elevesApi = {
  creer: (body: EleveRequest) => http.post<EleveResponse>("/api/eleves", body).then((r) => r.data),
  lister: (q: ElevesQuery = {}) =>
    http.get<PagedResponse<EleveResponse>>("/api/eleves", { params: cleanParams({ ...q }) }).then((r) => r.data),
  modifier: (id: Id, body: EleveRequest) => http.put<EleveResponse>(`/api/eleves/${id}`, body).then((r) => r.data),
  archiver: (id: Id) => http.put(`/api/eleves/${id}/archiver`).then((r) => r.data),
  rattacherParent: (id: Id, body: RattacherParentRequest) =>
    http.post<EleveParentResponse>(`/api/eleves/${id}/parents`, body).then((r) => r.data),
  situation: (id: Id, anneeScolaireId?: Id) =>
    http
      .get<SituationFinanciereResponse>(`/api/eleves/${id}/situation`, { params: cleanParams({ anneeScolaireId }) })
      .then((r) => r.data),
};

/* ---------- Module 5 : Parents (4) ---------- */
export interface ParentsQuery { recherche?: string; page?: number; pageSize?: number }
export const parentsApi = {
  creer: (body: ParentRequest) => http.post<ParentResponse>("/api/parents", body).then((r) => r.data),
  lister: (q: ParentsQuery = {}) =>
    http.get<PagedResponse<ParentResponse>>("/api/parents", { params: cleanParams({ ...q }) }).then((r) => r.data),
  modifier: (id: Id, body: ParentRequest) => http.put<ParentResponse>(`/api/parents/${id}`, body).then((r) => r.data),
  situation: (id: Id, anneeScolaireId?: Id) =>
    http
      .get<SituationFinanciereResponse>(`/api/parents/${id}/situation`, { params: cleanParams({ anneeScolaireId }) })
      .then((r) => r.data),
};

/* ---------- Module 6 : Inscriptions & échéances (4) ---------- */
export const inscriptionsApi = {
  creer: (body: InscriptionRequest) =>
    http.post<InscriptionResponse>("/api/inscriptions", body).then((r) => r.data),
  changerClasse: (id: Id, body: ChangerClasseRequest) =>
    http.put<InscriptionResponse>(`/api/inscriptions/${id}/classe`, body).then((r) => r.data),
  genererEcheances: (id: Id) =>
    http.post<EcheanceResponse[]>(`/api/inscriptions/${id}/generer-echeances`).then((r) => r.data),
  echeances: (id: Id) => http.get<EcheanceResponse[]>(`/api/inscriptions/${id}/echeances`).then((r) => r.data),
};

/* ---------- Module 7 : Import Excel (2) ---------- */
export const importApi = {
  telechargerModele: () => downloadFile("/api/import/eleves/modele", "Modele_Import_Eleves.xlsx"),
  importer: (fichier: File, simuler: boolean, anneeScolaireId?: Id) => {
    const form = new FormData();
    form.append("fichier", fichier);
    return http
      .post<ImportElevesResponse>("/api/import/eleves", form, {
        params: cleanParams({ simuler, anneeScolaireId }),
      })
      .then((r) => r.data);
  },
};

/* ---------- Module 8 : Tarifs (2) ---------- */
export const tarifsApi = {
  enregistrer: (body: TarifRequest) => http.put<TarifResponse>("/api/tarifs", body).then((r) => r.data),
  lister: (anneeScolaireId?: Id) =>
    http.get<TarifResponse[]>("/api/tarifs", { params: cleanParams({ anneeScolaireId }) }).then((r) => r.data),
};

/* ---------- Module 9 : Paiements & reçus (4) ---------- */
export interface PaiementsQuery {
  classeId?: Id;
  dateDebut?: string;
  dateFin?: string;
  inclureAnnules?: boolean;
  page?: number;
  pageSize?: number;
}
export const paiementsApi = {
  encaisser: (body: PaiementRequest) => http.post<PaiementResponse>("/api/paiements", body).then((r) => r.data),
  lister: (q: PaiementsQuery = {}) =>
    http
      .get<PagedResponse<PaiementResponse>>("/api/paiements", { params: cleanParams({ ...q }) })
      .then((r) => r.data),
  annuler: (id: Id, body: AnnulerPaiementRequest) =>
    http.post<PaiementResponse>(`/api/paiements/${id}/annuler`, body).then((r) => r.data),
  telechargerRecu: (id: Id, numero?: string) =>
    downloadFile(`/api/paiements/${id}/recu`, `Recu_${numero ?? id}.pdf`),
};

/* ---------- Module 10 : États financiers (4) ---------- */
export interface ImpayesQuery { classeId?: Id; mois?: Id; annee?: Id }
export interface EncaissementsQuery { dateDebut?: string; dateFin?: string; classeId?: Id }
export const etatsApi = {
  impayes: (q: ImpayesQuery = {}) =>
    http.get<EtatImpayesResponse>("/api/etats/impayes", { params: cleanParams({ ...q }) }).then((r) => r.data),
  impayesPdf: (q: ImpayesQuery = {}) =>
    downloadFile("/api/etats/impayes/pdf", "Etat_Impayes.pdf", { ...q }),
  encaissements: (q: EncaissementsQuery = {}) =>
    http
      .get<JournalEncaissementsResponse>("/api/etats/encaissements", { params: cleanParams({ ...q }) })
      .then((r) => r.data),
  encaissementsPdf: (q: EncaissementsQuery = {}) =>
    downloadFile("/api/etats/encaissements/pdf", "Journal_Encaissements.pdf", { ...q }),
};
