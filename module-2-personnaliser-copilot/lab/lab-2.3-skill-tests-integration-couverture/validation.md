# Lab 2.3 — Validation

Le lab est validé quand tous les critères ci-dessous sont observables. Les commandes se lancent à la racine du dossier MiniBank, sur la branche `main` à jour (`git pull`). Sous Windows, le script se lance depuis Git Bash.

| # | Critère | Comment le vérifier |
|---|---|---|
| 1 | Le skill est complet et versionné | `git ls-files .github/skills/integration-tests` liste `SKILL.md`, les gabarits de `modeles/` et `scripts/coverage.sh` |
| 2 | Le skill se charge seul | Son en-tête n'a pas `disable-model-invocation`. La fiche, partie 2, donne un prompt qui ne nomme pas le skill, et l'endroit de la trace où son chargement est visible |
| 3 | Les tests passent | `dotnet test --solution MiniBank.slnx` réussit, test de bout en bout compris |
| 4 | Les refus de l'issue 4 sont testés | Un test d'intégration couvre chacun des trois refus : plafond journalier dépassé, devise non supportée, solde insuffisant. Chacun vérifie le code HTTP et le titre du ProblemDetails |
| 5 | La couverture atteint le seuil | `bash .github/skills/integration-tests/scripts/coverage.sh` affiche une couverture de lignes de `MiniBank.Transfers` d'au moins 0,70 et se termine avec le code 0 |
| 6 | Le script sait échouer | `bash .github/skills/integration-tests/scripts/coverage.sh 0.99` se termine avec le code 1 |
| 7 | Le test de bout en bout passe par le Gateway | `tests/MiniBank.EndToEnd.Tests` contient un test qui envoie un virement en devise au Gateway et attend un 201 avec une cotation de change |
| 8 | L'écart de couverture est expliqué | La fiche, parties 1 et 3, montre une couverture de Transfers inchangée par le test de bout en bout, et l'explique |
| 9 | Le code de production n'a pas été modifié pour les tests | `gh pr view <numéro de la PR> --json files --jq '.files[].path'` ne liste aucun fichier sous `src/`, sauf décision notée dans la fiche, partie 4 |
| 10 | L'issue 4 est fermée par sa PR | `gh issue view 4 --json state,closedByPullRequestsReferences` montre l'issue fermée par une PR fusionnée |

## Pour aller plus loin

Ce point est facultatif et n'entre pas dans la validation : des tests unitaires couvrent `AccountsClient` et `FxRatesClient`, avec un `HttpMessageHandler` de test.
