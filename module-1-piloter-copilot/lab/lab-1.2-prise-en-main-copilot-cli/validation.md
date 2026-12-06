# Lab 1.2 — Validation

Le lab est validé quand tous les critères ci-dessous sont observables. Les commandes se lancent à la racine du dossier MiniBank, dans le terminal ou avec `!` dans Copilot CLI.

| # | Critère | Comment le vérifier |
|---|---|---|
| 1 | Le dossier MiniBank est un dépôt Git, sur la branche `main` | `git branch --show-current` affiche `main` |
| 2 | Le dépôt a un premier commit, à votre nom | `git --no-pager log --format="%h %an %s"` affiche un commit « Import initial de MiniBank », à votre nom |
| 3 | Aucun artefact de build ni fichier d'IDE n'est versionné | `git ls-files "*/bin/*" "*/obj/*" "*.user" ".vs/*" "*.DS_Store"` n'affiche rien |
| 4 | L'arbre de travail est propre | `git status --short` n'affiche rien, et `brouillon.txt` n'existe plus |
| 5 | Le build a été lancé par l'agent, puis analysé | Dans la session, la commande `dotnet build` a été proposée par Copilot et approuvée par vous. Le journal contient l'analyse des avertissements et une affirmation vérifiée |
| 6 | `rm` est refusé sans demande d'approbation | La capture d'écran montre une session lancée avec `--deny-tool 'shell(rm)'` et le refus de la suppression |
| 7 | La consommation est comparée avec VS Code | Le journal contient les chiffres de `/usage`, ceux de VS Code et une explication de l'écart |

## Pour aller plus loin

Ce point est facultatif et n'entre pas dans la validation : le journal décrit ce qu'a fait `copilot -p`, avec et sans `--allow-tool`.
