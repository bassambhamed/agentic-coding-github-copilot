# Lab 2.1 — Validation

Le lab est validé quand tous les critères ci-dessous sont observables. Les commandes se lancent à la racine du dossier MiniBank, sur la branche `main` à jour (`git pull`).

| # | Critère | Comment le vérifier |
|---|---|---|
| 1 | Les trois fichiers d'instructions sont sur `main` | `git ls-files .github` liste `.github/copilot-instructions.md`, `.github/instructions/tests.instructions.md` et `.github/instructions/web.instructions.md` |
| 2 | Les instructions générales portent les décisions de l'équipe | `copilot-instructions.md` contient les trois commandes exactes, `decimal` pour les montants, les minimal APIs, `ServiceDefaults`, les ProblemDetails, la gestion centralisée des paquets et les règles de livraison |
| 3 | Chaque commande des instructions fonctionne | Les commandes de build, de lancement et de test du fichier s'exécutent telles quelles |
| 4 | Les instructions par chemin ciblent les bons fichiers | `tests.instructions.md` porte `applyTo: "tests/**"`, et `web.instructions.md` porte `applyTo: "src/MiniBank.Web*/**"`. Aucune décision générale n'y est recopiée |
| 5 | Le chargement est vérifié sur les deux surfaces | La fiche, partie 2, montre les trois fichiers dans `/instructions`, et `tests.instructions.md` dans les références d'une réponse VS Code avec un fichier de tests ouvert |
| 6 | Les questions de contrôle ont la bonne réponse sur les deux surfaces | La fiche, partie 3, est remplie et toutes les réponses sont justes, au besoin après correction des instructions |
| 7 | Le travail est livré par une PR | `gh pr list --state merged` montre la PR des instructions |

## Pour aller plus loin

Ce point est facultatif et n'entre pas dans la validation : l'effet d'une instruction personnelle est observé sur les deux surfaces, puis le fichier personnel est supprimé.
