# MiniBank — consignes pour Copilot

MiniBank est une banque fictive de formation : .NET 10, Aspire 13, microservices Gateway (YARP), Accounts, Transfers et FxRates, frontend AngularJS dans `src/MiniBank.Web.Legacy`, en cours de migration vers Angular dans `src/MiniBank.Web`. Les services tournent en processus natifs. Accounts garde ses données dans PostgreSQL, lancé en conteneur par l'AppHost (Docker requis) ; Transfers les garde en mémoire. Tout repart de zéro à chaque lancement.

## Commandes

- Compiler : `dotnet build MiniBank.slnx`.
- Lancer : `dotnet run --project src/MiniBank.AppHost`. Gateway sur http://localhost:5080, tableau de bord Aspire sur http://localhost:15080. Une fois par poste : `dotnet user-secrets set "Parameters:fx-api-key" "<clé>" --project src/MiniBank.AppHost`.
- Base d'Accounts : migrations EF Core dans `src/MiniBank.Accounts/Data/Migrations`, appliquées au démarrage du service ; seed dans `SeedData`, identique à chaque création. Nouvelle migration : `dotnet tool restore`, puis `dotnet ef migrations add <Nom> --project src/MiniBank.Accounts --output-dir Data/Migrations`.
- Serveurs MCP (`.mcp.json`) : PostgreSQL en lecture seule avec le rôle `mcp_readonly`, dont le mot de passe vient de la variable `MCP_READONLY_PASSWORD` ; Aspire avec la CLI `aspire` ; Playwright, limité à localhost:4200 et localhost:5080.
- Tests de parité du frontend : application lancée, puis `npm ci` et `npx playwright test` dans `tests/MiniBank.Web.Parity`.
- Tester : `dotnet test --solution MiniBank.slnx`, ou `dotnet test --project tests/<Projet>`. Le moteur est Microsoft.Testing.Platform : `dotnet test <chemin>` ne fonctionne pas.

## Code

- Montants : `decimal`, jamais `double` ni `float` ; arrondi explicite, avec un `MidpointRounding` choisi. Seules les métriques OpenTelemetry convertissent en `double` à l'enregistrement.
- API : minimal APIs regroupées par fonction dans `Endpoints/`, avec `MapGroup` ; pas de contrôleur MVC. La logique métier va dans le service applicatif, pas dans le lambda de l'endpoint.
- Chaque service appelle `builder.AddServiceDefaults()` et `app.MapDefaultEndpoints()`.
- Erreurs : `Results.Problem` (ProblemDetails, RFC 9457), avec un titre court en français et le code HTTP qui convient.
- Appels entre services : clients HTTP typés, adresses `https+http://<service>` résolues par Aspire.
- Données : accès par EF Core et `AccountsDbContext` ; schéma modifié seulement par une migration, jamais à la main.
- Secrets : jamais dans un fichier du dépôt. Paramètre Aspire (`builder.AddParameter("<nom>", secret: true)`) transmis au service par variable d'environnement ; valeur locale dans les user-secrets de l'AppHost (`Parameters:<nom>`).

## Paquets

- Gestion centralisée : les versions sont dans `Directory.Packages.props`, jamais dans un `.csproj`.
- Toute nouvelle dépendance est annoncée dans le plan, avec sa raison.

## Livraison

- Une branche par issue : `<type>/<numéro>-<résumé>`, avec `feat`, `fix`, `test`, `ci`, `docs` ou `chore`.
- Commits conventionnels en français : `docs(readme): préciser la commande de lancement`.
- PR décrite en quatre parties (Quoi, Pourquoi, Vérifié comment, Points d'attention) et liée par `Closes #<numéro>`.
- Rien hors du périmètre de l'issue : signaler ce qu'on remarque, sans le corriger.
