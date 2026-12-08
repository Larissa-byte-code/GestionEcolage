/* =====================================================================
 * Contrat d'API GestionEcolage — types TypeScript
 * Les corps de requête suivent exactement la doc. Les réponses dont la
 * forme n'était pas détaillée dans la doc sont typées avec des champs
 * optionnels : ajuste-les si tes DTO .NET diffèrent.
 * ===================================================================== */

export type RoleUtilisateur = "Direction" | "Secretariat" | "Caissier";
export type Niveau =
  | "TPS" | "PS" | "MS" | "GS" | "CP" | "CE1" | "CE2" | "CM1" | "CM2"
  | "Sixieme" | "Cinquieme" | "Quatrieme" | "Troisieme"
  | "Seconde" | "Premiere" | "Terminale";
export type Section = "A" | "B";
export type Sexe = "Masculin" | "Feminin";
export type LienParente = "Pere" | "Mere" | "Tuteur";
export type CycleScolaire = "PrescolairePrimaire" | "College" | "Lycee";
export type StatutEcheance = "Impayee" | "Payee" | "Annulee";
export type ModePaiement = "Especes" | "MobileMoney";

export interface PagedResponse<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
  errors?: Record<string, string[]>;
}

/* ---------- Auth ---------- */
export interface LoginRequest { email: string; motDePasse: string }
export interface LoginResponse {
  token: string;
  expirationUtc: string;
  utilisateurId: number;
  email: string;
  nomComplet: string;
  role: RoleUtilisateur;
}
export interface CreerUtilisateurRequest {
  email: string;
  nomComplet: string;
  motDePasse: string;
  role: RoleUtilisateur;
}
export interface UtilisateurResponse {
  id: number;
  email: string;
  nomComplet: string;
  role: RoleUtilisateur;
  estActif?: boolean;
  dateCreationUtc?: string;
}
export type JournalAudit = Record<string, unknown> & { id?: number };

/* ---------- Années scolaires ---------- */
export interface AnneeScolaireRequest {
  libelle: string;
  dateDebut: string;
  dateFin: string;
  estCourante: boolean;
}
export interface AnneeScolaireResponse extends AnneeScolaireRequest { id: number }

/* ---------- Classes ---------- */
export interface ClasseRequest { anneeScolaireId: number; niveau: Niveau; section: Section }
export interface ClasseResponse {
  id: number;
  anneeScolaireId: number;
  anneeScolaireLibelle?: string;
  niveau: Niveau;
  section: Section;
  nom: string;
  cycle?: CycleScolaire;
  effectif?: number;
}
export interface EleveClasseResponse {
  inscriptionId: number;
  eleveId: number;
  matricule: string;
  nom: string;
  prenom: string;
  parentPrincipalNomComplet?: string | null;
  sexe?: Sexe;
  dateNaissance?: string;
  parentPrincipal?: string;
  nomParentPrincipal?: string;
  adresse?: string;
  telephone?: string;
  [key: string]: unknown;
}

/* ---------- Élèves ---------- */
export interface EleveRequest {
  matricule: string;
  nom: string;
  prenom: string;
  dateNaissance: string;
  sexe: Sexe;
}
export interface EleveResponse extends EleveRequest {
  id: number;
  estActif: boolean;
}
export interface RattacherParentRequest {
  parentId: number;
  lien: LienParente;
  estContactPrincipal: boolean;
}
export type EleveParentResponse = Record<string, unknown>;

export interface SituationFinanciereResponse {
  anneeScolaireLibelle: string;
  totalDu: number;
  totalPaye: number;
  resteAPayer: number;
  nombreEcheancesImpayees: number;
  nombreEcheancesEnRetard: number;
  [key: string]: unknown;
}

/* ---------- Parents ---------- */
export interface ParentRequest {
  nom: string;
  prenom: string;
  adresse: string;
  telephone: string;
  telephone2: string | null;
  email: string | null;
}
export interface ParentResponse extends ParentRequest { id: number }

/* ---------- Inscriptions ---------- */
export interface InscriptionRequest { eleveId: number; classeId: number; dateInscription: string }
export interface ChangerClasseRequest { nouvelleClasseId: number; motif: string }
export interface InscriptionResponse {
  id: number;
  eleveId: number;
  classeId: number;
  eleveMatricule: string;
  eleveNomComplet: string;
  dateInscription: string;
  classeNom: string;
  anneeScolaireId: number;
  anneeScolaireLibelle: string;
  [key: string]: unknown;
}
export interface EcheanceResponse {
  id: number;
  mois?: number | string;
  annee?: number;
  libelle?: string;
  dateEcheance?: string;
  montant?: number;
  statut: StatutEcheance;
  estEnRetard?: boolean;
  [key: string]: unknown;
}

/* ---------- Import ---------- */
export interface ImportElevesResponse {
  simulation?: boolean;
  apercuValides?: Record<string, unknown>[];
  erreurs?: Record<string, unknown>[];
  [key: string]: unknown;
}

/* ---------- Tarifs ---------- */
export interface TarifRequest { anneeScolaireId: number; cycle: CycleScolaire; montantMensuel: number }
export interface TarifResponse extends TarifRequest { id?: number; anneeScolaireLibelle?: string }

/* ---------- Paiements ---------- */
export interface PaiementRequest {
  inscriptionId: number;
  parentId: number | null;
  nombreMois: number;
  mode: ModePaiement;
  reference: string | null;
  notes: string | null;
}
export interface PaiementResponse {
  id: number;
  numeroRecu: string;
  inscriptionId: number;
  datePaiementUtc?: string;
  datePaiement?: string;
  montant?: number;
  montantTotal?: number;
  nombreMois?: number;
  mode: ModePaiement;
  reference?: string | null;
  notes?: string | null;
  eleveMatricule: string;
  eleveNomComplet: string;
  classeNom: string;
  parentNom?: string;
  estAnnule?: boolean;
  motifAnnulation?: string | null;
  [key: string]: unknown;
}
export interface AnnulerPaiementRequest { motifAnnulation: string }

/* ---------- États ---------- */
export type EtatImpayesResponse = Record<string, unknown>;
export type JournalEncaissementsResponse = Record<string, unknown>;
