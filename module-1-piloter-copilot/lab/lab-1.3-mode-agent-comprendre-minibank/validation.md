# Lab 1.3 — Validation

Le lab est validé quand tous les critères ci-dessous sont observables. Les commandes se lancent à la racine du dossier MiniBank.

| # | Critère | Comment le vérifier |
|---|---|---|
| 1 | Le plan a été relu, corrigé, puis validé avant toute modification | La fiche donne au moins une correction demandée et la réponse de l'agent |
| 2 | MiniBank a été démarré par l'agent, chaque commande approuvée | La fiche liste les commandes approuvées et refusées. Si le démarrage a dû être relancé à la main, la fiche l'indique |
| 3 | Un virement a été suivi dans le tableau de bord | La capture d'écran montre la trace du `POST /api/transfers` : Gateway, Transfers, puis ses appels à Accounts et à FxRates. La fiche donne les propriétés de la ligne de log du virement |
| 4 | `docs/architecture.md` est commité | `git --no-pager log --oneline -- docs/architecture.md` affiche au moins un commit |
| 5 | `docs/architecture.md` décrit correctement l'application | Il présente les quatre services (Gateway, Accounts, Transfers, FxRates), le frontend Web.Legacy, et le stockage en mémoire, sans persistance, remis à zéro à chaque lancement. Chaque point de la grille de la fiche est coché après vérification dans le code |
| 6 | L'arbre de travail est propre après la restauration | `git status --short` n'affiche rien, et `dotnet build MiniBank.slnx` réussit |

## Pour aller plus loin

Ce point est facultatif et n'entre pas dans la validation : la fiche nomme la métrique qui a changé après un virement refusé.
