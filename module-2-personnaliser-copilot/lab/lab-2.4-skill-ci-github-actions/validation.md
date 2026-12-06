# Lab 2.4 — Validation

Le lab est validé quand tous les critères ci-dessous sont observables. Les commandes se lancent à la racine du dossier MiniBank, sur la branche `main` à jour (`git pull`).

| # | Critère | Comment le vérifier |
|---|---|---|
| 1 | Le skill est versionné | `git ls-files .github/skills/github-actions-dotnet` liste `SKILL.md` et `modeles/ci.yml` |
| 2 | Chaque action est épinglée par un SHA vérifié | Dans `.github/workflows/ci.yml`, chaque `uses` porte un SHA de 40 caractères et la version en commentaire. Chaque SHA est celui que renvoie `gh api repos/actions/<action>/commits/<version> --jq .sha` (fiche, partie 1) |
| 3 | Les droits sont minimaux | Le fichier porte `permissions: contents: read`, aucun autre droit, aucun `continue-on-error` et aucun `pull_request_target` |
| 4 | Le cache NuGet suit la convention | Une étape `actions/cache` sur `~/.nuget/packages`, avec une clé construite sur `Directory.Packages.props` et les `.csproj` ; aucun `packages.lock.json` dans le dépôt |
| 5 | Le job contrôle la couverture | Le job `build-test` enchaîne build, tests de Transfers avec couverture, test de bout en bout, résumé dans `$GITHUB_STEP_SUMMARY`, artefact du rapport, puis le seuil de 70 % en dernière étape |
| 6 | La CI est verte sur une PR saine | `gh pr checks <numéro de la PR de l'issue 5>` montre `build-test` réussi, et l'issue 5 est fermée par cette PR |
| 7 | La CI est obligatoire sur `main` | `gh ruleset check main` montre une règle de pull request et une règle de checks obligatoires qui exige `build-test` |
| 8 | Une PR qui fait baisser la couverture est bloquée | `gh pr view <numéro de la PR de démonstration> --json state,mergedAt` montre `CLOSED` et aucune date de fusion. `gh pr checks <ce numéro>` montre `build-test` en échec |
| 9 | La poussée directe sur `main` est refusée | La fiche, partie 4, contient le message de refus |
| 10 | Le livrable du module est complet | `git ls-files .github` liste les trois fichiers d'instructions, les trois commandes, les deux skills et `workflows/ci.yml` |

## Pour aller plus loin

Ce point est facultatif et n'entre pas dans la validation : `.github/dependabot.yml` surveille l'écosystème `github-actions` chaque semaine.
