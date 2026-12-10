---
name: postgres-aspire
description: Persiste un service de MiniBank dans PostgreSQL avec Aspire et EF Core - base déclarée dans l'AppHost, rôle en lecture seule pour les agents, migration, seed, tests - puis prépare la relecture de la migration. À utiliser pour passer un service de la mémoire à une base, créer ou relire une migration, ou donner aux agents un accès en lecture à la base.
---
# PostgreSQL avec Aspire, la façon de l'équipe

## Les choix de l'équipe

| Sujet | Choix | Raison |
|---|---|---|
| Serveur | `builder.AddPostgres("postgres", port: 55432)`, sans volume de données | Port fixe pour le serveur MCP. La base est recréée à chaque lancement, comme l'étaient les données en mémoire |
| Base | `.AddDatabase("<service>db")`, par exemple `accountsdb` ; le service la reçoit par `WithReference` et l'attend par `WaitFor` | Une base par service |
| Rôle des agents | `mcp_readonly`, créé par `src/MiniBank.AppHost/postgres-init/01-mcp-readonly.sql`, branché par `.WithInitFiles("./postgres-init")` | Le rôle existe dès la création du conteneur, avant toute table |
| Mot de passe du rôle | Paramètre `mcp-readonly-password` : `new GenerateParameterDefault { MinLength = 24, Special = false }`, `secret: true`, `persist: true` ; passé au conteneur par `.WithEnvironment("MCP_READONLY_PASSWORD", …)` | Généré au premier lancement, gardé dans les user-secrets de l'AppHost : rien dans le dépôt |
| Ressource cachée | `.ExcludeFromMcp()` sur la ressource `postgres` | Le serveur MCP d'Aspire ne montre ni le conteneur, ni ses variables |
| Service | `builder.AddNpgsqlDbContext<…DbContext>("<service>db")` ; `UseSnakeCaseNamingConvention()` | Chaîne de connexion, health check et télémétrie fournis par Aspire ; noms en snake_case |
| Schéma | Une migration EF Core, dans `src/<Service>/Data/Migrations`, appliquée au démarrage du service | Le schéma évolue par des fichiers relus en PR |
| Outil `dotnet ef` | Outil local, dans `dotnet-tools.json` ; le service a une fabrique `IDesignTimeDbContextFactory` pour `dotnet ef` hors exécution | Même version pour toute l'équipe |
| Données | Seed par `UseSeeding` et `UseAsyncSeeding`, rejoué seulement sur une base vide, à partir des données en mémoire d'avant : mêmes identifiants, devises et soldes | Tests et démonstrations s'appuient sur ces valeurs |
| Montants | `numeric(19,4)` ; un solde ne devient jamais négatif, garanti par une contrainte `CHECK` | La base garantit ce qu'elle peut garantir |
| Accès concurrents | Une opération qui lit puis écrit un solde le fait par une mise à jour conditionnelle, dans la même transaction que son mouvement | Deux virements simultanés ne doivent pas fausser un solde |
| Contrats | Routes et DTO du service inchangés | Les autres services et le frontend n'ont rien à modifier |
| Tests | Le projet de bout en bout démarre l'application une fois pour tous ses tests (fixture d'assemblage), PostgreSQL compris | Les tests d'intégration passent par la vraie base |

Versions, alignées sur Aspire 13.6.5 et .NET 10 :

| Paquet ou outil | Version | Projet |
|---|---|---|
| `Aspire.Hosting.PostgreSQL` | 13.6.5 | AppHost |
| `Aspire.Npgsql.EntityFrameworkCore.PostgreSQL` | 13.6.5 | Service |
| `EFCore.NamingConventions` | 10.0.1 | Service |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.15, `PrivateAssets="all"` | Service |
| `dotnet-ef` | 10.0.15 | Outil local |

## Démarche

1. **Le rôle des agents.** Copie le modèle [modeles/01-mcp-readonly.sql](modeles/01-mcp-readonly.sql) dans `src/MiniBank.AppHost/postgres-init/`. Il ne donne que `SELECT`, sur les tables que les migrations créeront.
2. **L'AppHost**, puis **le service** : paquets dans `Directory.Packages.props`, `DbContext`, fabrique, seed, accès aux données, selon le tableau.
3. **La migration** :

   ```bash
   dotnet tool restore
   dotnet ef migrations add InitialCreate --project src/<Service> --output-dir Data/Migrations
   ```

4. **Préparer sa relecture.** Lance [scripts/script-migration.sh](scripts/script-migration.sh), avec le projet en argument : il écrit dans `.revue/migration.sql` le script SQL de toutes les migrations, que `db-reviewer` lit sans rien exécuter.
5. **Vérifier** : l'application démarre, les valeurs de référence sont là, `dotnet test --solution MiniBank.slnx` est vert. Le test de bout en bout démarre son propre PostgreSQL : compter une trentaine de secondes.
6. **Rendre à l'humain** ce qui lui revient :
   - la déclaration du serveur MCP `postgres` dans `.mcp.json` : un agent n'écrit pas ce fichier ;
   - la ligne de `.github/copilot-instructions.md` qui décrit la base, ses migrations et l'accès des agents.

## Ce que ce skill ne fait jamais

- Lire, afficher ou recopier le mot de passe du rôle, ou la chaîne de connexion.
- Donner au rôle des agents un autre droit que `SELECT`.
- Appliquer une migration à la main dans la base : elle s'applique au démarrage du service, après relecture.
