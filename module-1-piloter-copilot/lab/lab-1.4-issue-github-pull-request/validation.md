# Lab 1.4 — Validation

Le lab est validé quand tous les critères ci-dessous sont observables. Les commandes se lancent à la racine du dossier MiniBank, sur la branche `main` à jour (`git pull`).

| # | Critère | Comment le vérifier |
|---|---|---|
| 1 | Le dépôt est publié, privé, dans l'organisation d'atelier | `gh repo view --json nameWithOwner,visibility,defaultBranchRef` affiche `<organisation>/minibank-<login>`, `PRIVATE` et `main` |
| 2 | Les labels et les onze issues existent, numérotés dans l'ordre de `scripts/issues.yaml` | `gh label list` montre les neuf labels du fichier. `gh issue list --state all --limit 20` montre les issues 1 à 11 avec leurs titres |
| 3 | Deux PR fusionnées, chacune liée à son issue | `gh pr list --state merged --json number,title,closingIssuesReferences` montre une PR qui ferme l'issue 1 et une PR qui ferme l'issue 2 |
| 4 | Les issues 1 et 2 sont fermées par leur PR | `gh issue list --state closed` montre les issues 1 et 2 |
| 5 | Les tests passent, et un test de non-régression couvre l'issue 1 | `dotnet test --solution MiniBank.slnx` réussit. Un test vérifie que 425,00 EUR vers un compte en USD donne 2,13 de frais |
| 6 | Le relevé indique la devise, sans rupture de contrat | MiniBank lancé, `GET /api/accounts/ACC-0012/statement` renvoie la devise du compte, et les champs `accountId`, `balance` et `lines` sont inchangés. L'écran « Compte » affiche la devise à côté de chaque montant |
| 7 | Les deux descriptions de PR sont courtes et vérifiables | Chacune contient Quoi, Pourquoi, Vérifié comment, Points d'attention et le mot-clé de fermeture |
| 8 | Les deux sessions sont comparées | La grille de comparaison est remplie pour les cinq critères |
| 9 | La bibliothèque de prompts est versionnée | `docs/prompts.md` contient les cinq prompts de référence et figure sur `main` |

## Pour aller plus loin

Ce point est facultatif et n'entre pas dans la validation : la PR de l'issue 2 porte une revue de Copilot, et la grille note ce qu'elle a apporté par rapport à la relecture du diff.
