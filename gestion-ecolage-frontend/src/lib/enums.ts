import type {
  CycleScolaire, LienParente, ModePaiement, Niveau, RoleUtilisateur, Section, Sexe, StatutEcheance,
} from "@/types/api";

export const ROLES: RoleUtilisateur[] = ["Direction", "Secretariat", "Caissier"];
export const ROLE_LABEL: Record<RoleUtilisateur, string> = {
  Direction: "Direction",
  Secretariat: "Secrétariat",
  Caissier: "Caissier",
};

export const NIVEAUX: Niveau[] = [
  "TPS", "PS", "MS", "GS", "CP", "CE1", "CE2", "CM1", "CM2",
  "Sixieme", "Cinquieme", "Quatrieme", "Troisieme", "Seconde", "Premiere", "Terminale",
];
export const NIVEAU_LABEL: Record<Niveau, string> = {
  TPS: "TPS", PS: "PS", MS: "MS", GS: "GS", CP: "CP", CE1: "CE1", CE2: "CE2", CM1: "CM1", CM2: "CM2",
  Sixieme: "6ème", Cinquieme: "5ème", Quatrieme: "4ème", Troisieme: "3ème",
  Seconde: "2nde", Premiere: "1ère", Terminale: "Terminale",
};

export const SECTIONS: Section[] = ["A", "B"];
export const SEXES: Sexe[] = ["Masculin", "Feminin"];
export const SEXE_LABEL: Record<Sexe, string> = { Masculin: "Masculin", Feminin: "Féminin" };

export const LIENS: LienParente[] = ["Pere", "Mere", "Tuteur"];
export const LIEN_LABEL: Record<LienParente, string> = { Pere: "Père", Mere: "Mère", Tuteur: "Tuteur" };

export const CYCLES: CycleScolaire[] = ["PrescolairePrimaire", "College", "Lycee"];
export const CYCLE_LABEL: Record<CycleScolaire, string> = {
  PrescolairePrimaire: "Préscolaire & Primaire",
  College: "Collège",
  Lycee: "Lycée",
};
export const CYCLE_NIVEAUX: Record<CycleScolaire, string> = {
  PrescolairePrimaire: "TPS → CM2",
  College: "6ème → 3ème",
  Lycee: "2nde → Terminale",
};

export const STATUT_LABEL: Record<StatutEcheance, string> = {
  Impayee: "Impayée",
  Payee: "Payée",
  Annulee: "Annulée",
};

export const MODES: ModePaiement[] = ["Especes", "MobileMoney"];
export const MODE_LABEL: Record<ModePaiement, string> = { Especes: "Espèces", MobileMoney: "Mobile Money" };

export const MOIS = [
  "Janvier", "Février", "Mars", "Avril", "Mai", "Juin",
  "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre",
];
