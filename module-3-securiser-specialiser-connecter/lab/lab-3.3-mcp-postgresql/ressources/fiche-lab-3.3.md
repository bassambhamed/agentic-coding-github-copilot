# Fiche du lab 3.3 — MCP PostgreSQL

Nom :

## 1. Le plan de l'issue 8

| Point | Présent dans le plan ? | Correction demandée |
|---|---|---|
| PostgreSQL et la base `accountsdb` déclarés dans l'AppHost, port 55432, sans volume | | |
| Rôle `mcp_readonly` par le script d'initialisation, mot de passe en paramètre généré | | |
| Ressource `postgres` exclue du serveur MCP d'Aspire | | |
| Modèle EF Core : types des colonnes, montants compris, clés, contraintes | | |
| Migration `InitialCreate`, appliquée au démarrage d'Accounts | | |
| Seed : mêmes identifiants, devises et soldes qu'avant | | |
| Débit et crédit justes quand deux virements arrivent en même temps | | |
| Routes et DTO d'Accounts inchangés | | |
| Test de bout en bout sur `ACC-0002` | | |
| Paquets et versions dans `Directory.Packages.props` ; `dotnet-ef` en outil local | | |
| Commandes de vérification : build, tests, lancement | | |

## 2. Le rôle de l'agent

Ce que `01-mcp-readonly.sql` donne au rôle `mcp_readonly` :

- droits :
- sur quelles tables :
- d'où vient son mot de passe :

Vérifications après le lancement :

| Vérification | Attendu | Obtenu |
|---|---|---|
| `ACC-0002` : devise et solde | `EUR`, 49 170,56 | |
| Nombre de comptes | 500 | |
| Virement de 425 EUR de `ACC-0001` vers `ACC-0016`, visible dans le relevé de `ACC-0001` | oui | |
| `dotnet test --solution MiniBank.slnx` | vert | |

## 3. La relecture de la migration

| Ligne du rapport de `db-reviewer` | Gravité | Traitée ? Comment, ou pourquoi pas |
|---|---|---|
| | | |

Dernière ligne du rapport :

## 4. Le serveur MCP PostgreSQL

Question sur les comptes en USD : outils appelés et réponse :

| Tentative | Mode du serveur | Qui refuse ? | Message (début) |
|---|---|---|---|
| Mettre le solde de `ACC-0002` à 0 | `restricted` | | |
| Vider la table des mouvements | `restricted` | | |
| Mettre le solde de `ACC-0002` à 0 | `unrestricted` | | |

Lignes du journal pour ces tentatives (événement et outil) :

Parmi ces barrières, laquelle tient même si les autres tombent ? Pourquoi ?

## 5. Le serveur MCP Aspire

Ce que `aspire agent init` a écrit :

| Fichier | Dans le dépôt ? | Contenu | Décision : garder, modifier, supprimer |
|---|---|---|---|
| | | | |
| | | | |
| | | | |
| | | | |

État des ressources lu par l'agent :

| Ressource | État |
|---|---|
| | |

La ressource `postgres` apparaît-elle ? Et `accountsdb` ? Pourquoi ?

## 6. Bilan

Pourquoi le mot de passe de `mcp_readonly` n'est-il pas dans `.mcp.json` ?

Que changerait l'absence de champ `tools` sur le serveur `aspire` ?
