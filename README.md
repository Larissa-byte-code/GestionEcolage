# API Backend — Gestion de l'Écolage d'une École Privée (Madagascar)

API REST ASP.NET Core (.NET 10) avec SQL Server et Entity Framework Core permettant la gestion complète de la scolarité et de l'écolage en Ariary (Ar) : années scolaires, classes (TPS à Terminale, sections A et B), élèves, parents, inscriptions, import Excel en masse, tarification par cycle, échéanciers mensuels (Septembre à Juin), encaissements (Espèces et Mobile Money), génération de PDF officiels (QuestPDF), sécurité JWT par rôles et journal d'audit.

## 1. Prérequis

- **.NET SDK 10.0**
- **SQL Server** (Express ou Developer)
- **dotnet-ef** (`dotnet tool install --global dotnet-ef`)

## 2. Installation et configuration

1. **Cloner le dépôt et se placer dans le projet API :**
   ```bash
   cd GestionEcolage.Api
   ```

2. **Configurer la chaîne de connexion SQL Server** dans `appsettings.json` (`ConnectionStrings:DefaultConnection`).

3. **Initialiser les secrets JWT en local (jamais commités dans Git) :**
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "Jwt:Key" "CleSecreteSuperLongueEtComplexePourGestionEcolage2026!"
   dotnet user-secrets set "Jwt:Issuer" "GestionEcolage.Api"
   dotnet user-secrets set "Jwt:Audience" "GestionEcolage.Client"
   ```

4. **Appliquer les migrations SQL Server :**
   ```bash
   dotnet ef database update
   ```

5. **Lancer l'API :**
   ```bash
   dotnet run
   ```
   L'API démarre par défaut sur `http://localhost:5248`.

## 3. Compte initial et Rôles

Au premier démarrage, un compte **Direction** par défaut est créé automatiquement :
- **E-mail :** `direction@ecole.mg`
- **Mot de passe :** `Direction2026!`
- **Rôle :** `Direction`

### Matrice des droits (`RoleUtilisateur`)
- **`Direction`** : accès complet (années scolaires, tarifs par cycle, gestion des comptes utilisateurs, annulation de paiements, consultation du journal d'audit, tous les états et PDF).
- **`Secretariat`** : élèves, parents, inscriptions, changements de classe, import Excel, listes de classes PDF, consultation des paiements et impayés.
- **`Caissier`** : encaissement des paiements (Espèces / Mobile Money), téléchargement des reçus PDF en double exemplaire, consultation des paiements, encaissements et impayés.

## 4. Règles métier principales

- **Devise :** Ariary (`decimal` sans centimes).
- **Cycles tarifaires :** `PrescolairePrimaire` (TPS–CM2), `College` (6e–3e), `Lycee` (Seconde–Terminale).
- **Échéancier annuel :** 10 mensualités (Septembre à Juin), exigibles le **5 de chaque mois**.
- **Paiements :** règlement de 1 à N mois complets consécutifs dans l'ordre chronologique ; aucun paiement partiel ni trop-perçu autorisé ; référence transactionnelle obligatoire pour `MobileMoney` ; numérotation séquentielle sans trou `AAAA-NNNNNN`.
- **Reçus PDF :** format A4 contenant deux exemplaires sur une page (**Exemplaire Parent** et **Exemplaire École / Souche**).
