# Conventions de l'équipe MiniBank

Les décisions ci-dessous ont été prises par l'équipe. Elles ne sont écrites nulle part dans le code : c'est pour cela que Copilot ne les connaît pas. À vous de les transcrire dans les bons fichiers d'instructions.

## Commandes

- Compiler : `dotnet build MiniBank.slnx`.
- Lancer l'application : `dotnet run --project src/MiniBank.AppHost`. Le Gateway répond sur http://localhost:5080 et le tableau de bord Aspire sur http://localhost:15080.
- Lancer les tests : `dotnet test --solution MiniBank.slnx`, ou `dotnet test --project tests/<Projet>` pour un seul projet.
- Le moteur de test est Microsoft.Testing.Platform : la forme `dotnet test <chemin>` ne fonctionne pas.

## Code

- Les montants sont en `decimal`, jamais en `double` ni en `float`. Tout arrondi est explicite et précise son `MidpointRounding`. Seules les métriques OpenTelemetry convertissent un montant en `double`, au moment de l'enregistrer.
- Les API sont des minimal APIs, regroupées par fonction dans le dossier `Endpoints/` de chaque service, avec `MapGroup`. Pas de contrôleur MVC.
- La logique métier va dans le service applicatif. L'endpoint ne fait que traduire le résultat en réponse HTTP.
- Chaque service appelle `builder.AddServiceDefaults()` et `app.MapDefaultEndpoints()`.
- Les erreurs d'API sont des ProblemDetails (RFC 9457), produits par `Results.Problem`, avec un titre court en français et le code HTTP qui convient.
- Un service en appelle un autre par un client HTTP typé, à l'adresse `https+http://<service>`, résolue par Aspire.

## Paquets

- La gestion des paquets est centralisée : les versions sont dans `Directory.Packages.props`, jamais dans un `.csproj`.
- Toute nouvelle dépendance est annoncée dans le plan, avec sa raison.

## Livraison

- Une branche par issue, nommée `<type>/<numéro>-<résumé>`, avec `feat`, `fix`, `test`, `ci`, `docs` ou `chore`.
- Les commits suivent les commits conventionnels, en français et à l'impératif : `docs(readme): préciser la commande de lancement`.
- La description de PR a quatre parties : Quoi, Pourquoi, Vérifié comment, Points d'attention. Elle se termine par `Closes #<numéro>`.
- On ne modifie rien hors du périmètre de l'issue. Ce qu'on remarque en passant est signalé, pas corrigé.

## Tests

Ces décisions ne concernent que les fichiers sous `tests/`.

- Framework : xUnit v3 (paquet `xunit.v3`), sur Microsoft.Testing.Platform.
- Un projet de tests par service, `tests/MiniBank.<Service>.Tests`, et un projet `tests/MiniBank.EndToEnd.Tests` pour les tests de bout en bout.
- Nommage des tests : `Sujet_condition_resultat`, en anglais. Exemple : `Post_above_the_balance_returns_409`.
- Chaque test suit Arrange, Act, Assert, trois blocs séparés par une ligne vide, et n'a qu'une raison d'échouer.
- Les appels asynchrones reçoivent `TestContext.Current.CancellationToken`.
- Un test d'API vérifie le code HTTP et, pour une erreur, le titre du ProblemDetails.
- On ne crée pas de projet avec `dotnet new xunit` tel quel : il produit un projet xUnit v2, avec des versions de paquets dans le `.csproj`.

## Frontend

Ces décisions ne concernent que `src/MiniBank.Web.Legacy`.

- Le frontend est en AngularJS 1.8, servi en fichiers statiques. On n'ajoute ni framework, ni étape de build JavaScript.
- Les appels d'API passent par des chemins relatifs `/api/...`, servis par le Gateway.
- Les textes de l'interface sont en français, et chaque montant est affiché avec sa devise.
- On ne modifie pas un contrat d'API pour arranger l'affichage : on adapte la vue.
