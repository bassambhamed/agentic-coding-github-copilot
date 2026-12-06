# Lab 3.1 — Validation

Le lab est validé quand tous les critères ci-dessous sont observables. Les commandes se lancent à la racine du dossier MiniBank, sur la branche `main` à jour (`git pull`), avec `APPELS` pointant sur le dossier `ressources/appels` copié.

| # | Critère | Comment le vérifier |
|---|---|---|
| 1 | Les hooks sont versionnés | `git ls-files .github/hooks` liste `garde-fous.json` et ses scripts ; le fichier déclare `preToolUse`, `postToolUse` et `postToolUseFailure` |
| 2 | Chaque action interdite est refusée avec sa raison | La boucle de l'étape 1 donne, pour les treize appels d'exemple, la décision attendue du tableau du README ; chaque refus porte une `permissionDecisionReason` |
| 3 | Le commit sur tests rouges est refusé | Avec un test en échec, l'appel `06-commit.json` est refusé et la raison nomme le test ; tests au vert, il est autorisé en moins de 100 secondes |
| 4 | Les refus ont été constatés en session | La fiche, partie 3, contient pour les quatre demandes la raison affichée par Copilot CLI |
| 5 | Le journal d'audit est alimenté, hors du dépôt | `tail -n 5 ~/.minibank/journal/<date du jour>.jsonl \| jq -c '{evenement, outil}'` montre des actions et des refus ; `git status --short` n'en montre rien ; aucune valeur de clé n'y apparaît en clair |
| 6 | Plus aucun secret dans le dépôt | `uvx detect-secrets scan \| jq '.results'` renvoie `{}` |
| 7 | L'application et les tests fonctionnent sans le secret versionné | L'application démarre avec la valeur des user-secrets, sans rien demander ; `dotnet test --solution MiniBank.slnx` est vert |
| 8 | L'issue 6 est livrée | `gh pr checks <numéro de la PR>` montre `build-test` réussi, et l'issue 6 est fermée par cette PR |
| 9 | La protection des pushs est active | `gh api repos/{owner}/{repo} --jq '.security_and_analysis.secret_scanning_push_protection.status'` renvoie `enabled` |
| 10 | Le push d'un vrai jeton a été bloqué | La fiche, partie 5, contient le code d'erreur du refus ; `git ls-remote --heads origin test/protection-push` ne renvoie rien ; le jeton est révoqué |

## Pour aller plus loin

Ces points sont facultatifs et n'entrent pas dans la validation : l'essai du délai à 5 secondes, et la comparaison du journal entre Copilot CLI et VS Code.
