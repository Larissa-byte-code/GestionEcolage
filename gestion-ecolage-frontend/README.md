# GestionEcolage — Frontend

Interface web de gestion de l'écolage, branchée sur l'API ASP.NET Core (.NET 10).

**Stack :** React 19 · TypeScript · Vite 8 · Tailwind CSS 4 · TanStack Query · React Router 7 · Axios · lucide-react · sonner
**Thème :** navy (`navy-50` → `navy-950`) + accent or (`gold-*`), police Plus Jakarta Sans — défini dans `src/index.css` (`@theme`).

## Démarrage

```bash
npm install
cp .env.example .env        # VITE_API_URL=http://localhost:5248
npm run dev                 # http://localhost:5173
```

Compte initial : `direction@ecole.mg` / `Direction2026!`

> **CORS** : l'API doit autoriser l'origine `http://localhost:5173` (et exposer `Content-Disposition`, déjà fait côté backend).

Build de production : `npm run build` → dossier `dist/`.

## Structure

```
src/
├── types/api.ts          # Types du contrat d'API (enums, requêtes, réponses)
├── services/api.ts       # Les 37 endpoints, regroupés par module
├── lib/
│   ├── http.ts           # Axios + JWT Bearer + gestion 401 + ProblemDetails → message
│   ├── download.ts       # Téléchargement PDF/XLSX avec nom issu de Content-Disposition
│   ├── format.ts         # Ariary, dates DateOnly/DateTime
│   └── enums.ts          # Libellés FR des énumérations
├── auth/                 # AuthContext (session, expiration JWT) + gardes de rôle
├── components/
│   ├── ui/               # Design system (Button, Card, Modal, Table, Badge…)
│   ├── data.tsx          # AutoTable, KPIs, SituationView, badges métier
│   ├── pickers.tsx       # Sélecteurs Année / Classe / recherche, sensibles au rôle
│   └── forms.tsx         # Formulaire d'inscription partagé
├── layouts/AppLayout.tsx # Sidebar navy + navigation filtrée par rôle
└── pages/                # Une page par module
```

## Pages ↔ endpoints

| Page | Rôles | Endpoints |
|---|---|---|
| Connexion | public | `POST /api/auth/login` |
| Tableau de bord | tous | impayés, encaissements du mois, derniers paiements |
| Situation financière | tous | `GET /api/eleves/{id}/situation`, `GET /api/parents/{id}/situation` |
| Élèves | Direction, Secrétariat | CRUD élèves, archiver, rattacher parent, inscrire |
| Parents | Direction, Secrétariat | CRUD parents, situation famille |
| Classes | Direction, Secrétariat | créer, lister, élèves de la classe, PDF liste |
| Inscriptions | Direction, Secrétariat | inscrire, changer de classe, générer / lister échéances |
| Import Excel | Direction, Secrétariat | modèle `.xlsx`, simulation, import réel |
| Paiements | tous (encaisser : Direction/Caissier, annuler : Direction) | encaisser, lister, annuler, reçu PDF |
| Impayés | tous | `GET /api/etats/impayes` (+ PDF) |
| Encaissements | Direction, Caissier | `GET /api/etats/encaissements` (+ PDF) |
| Années scolaires | Direction | créer, lister, définir courante |
| Tarifs | Direction | lister, créer/mettre à jour par cycle |
| Utilisateurs / Audit | Direction | créer, lister comptes, journal d'audit |

## À ajuster selon tes DTO

La doc ne détaillait pas toutes les réponses. Les noms de champs suivants sont **supposés** dans `src/types/api.ts` :

- `PaiementResponse` : `numeroRecu`, `datePaiementUtc`, `montantTotal`, `eleveNom`, `classeNom`, `estAnnule`, `motifAnnulation`
- `EcheanceResponse` : `mois`, `libelle`, `dateEcheance`, `montant`, `statut`, `estEnRetard`
- `ClasseResponse` : `anneeScolaireLibelle`, `cycle`, `effectif`
- `EleveClasseResponse` : `inscriptionId`, `parentPrincipal`, `adresse`, `telephone`

Les états (impayés, encaissements), l'import et l'audit utilisent un affichage **générique** (`AutoTable` + `ScalarStats`) : ils s'adaptent automatiquement à la forme réelle du JSON.

**Recommandé côté API** : comme le Caissier n'a pas accès à `GET /api/eleves` ni aux classes, il encaisse avec le n° d'inscription. Un endpoint de recherche d'inscription accessible au Caissier simplifierait la caisse.
