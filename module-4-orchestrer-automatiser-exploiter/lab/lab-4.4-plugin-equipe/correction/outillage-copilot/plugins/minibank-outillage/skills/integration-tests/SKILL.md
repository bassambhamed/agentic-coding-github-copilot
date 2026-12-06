---
name: integration-tests
description: Écrit des tests d'intégration WebApplicationFactory pour un service de MiniBank (Transfers en priorité), avec des doublures des services appelés, puis mesure la couverture de lignes et la compare au seuil de 70 %. À utiliser pour tester un endpoint, couvrir un refus métier ou un cas d'erreur d'API, traiter une issue de tests, ou faire monter la couverture.
---
# Tests d'intégration de MiniBank

Un test d'intégration démarre le service dans le processus du test avec `WebApplicationFactory`, remplace Accounts et FxRates par des doublures, puis l'appelle en HTTP. C'est le seul niveau de test qui fait monter la couverture des services.

## Démarche

1. Lis l'endpoint et le service applicatif visés ; liste leurs branches : succès, chaque refus, chaque code HTTP.
2. Si `tests/MiniBank.Transfers.Tests/Support/` n'existe pas, crée-le à partir des gabarits de [modeles/](modeles/) : `TransfersApiFactory.cs`, `FakeAccountsClient.cs`, `FakeFxRatesClient.cs`. Ajoute au projet de test les paquets `Microsoft.AspNetCore.Mvc.Testing` et `Microsoft.Testing.Extensions.CodeCoverage`, versions dans `Directory.Packages.props`.
3. Écris un test par branche, sur le modèle de [modeles/ExempleDeTest.cs](modeles/ExempleDeTest.cs) :
   - une fabrique par test, car le magasin de virements est en mémoire et le plafond journalier en dépend ;
   - les comptes et les taux déclarés dans les doublures ;
   - le code HTTP **et** le titre du ProblemDetails vérifiés.
4. Lance [scripts/coverage.sh](scripts/coverage.sh). Lis `coverage-report/SummaryGithub.md` et complète les branches non couvertes jusqu'au seuil.
5. Montre le résultat : tests ajoutés, couverture avant et après.

## Règles

- Jamais d'appel au vrai Accounts ou au vrai FxRates dans un test d'intégration ; jamais de `Thread.Sleep`.
- Un test d'historique a besoin de l'historique de démonstration : `new TransfersApiFactory(seedTransfers: 2_000)`.
- Ne modifie pas le code de production pour faire passer un test. Si un test révèle un comportement contraire à l'issue ou au code, arrête-toi et signale-le.
- Les tests de bout en bout (Aspire.Hosting.Testing) vont dans `tests/MiniBank.EndToEnd.Tests` : ils vérifient le système, pas la couverture.
