# Lab 2.2 — Validation

Le lab est validé quand tous les critères ci-dessous sont observables. Les commandes se lancent à la racine du dossier MiniBank, sur la branche `main` à jour (`git pull`).

| # | Critère | Comment le vérifier |
|---|---|---|
| 1 | Trois commandes sont versionnées | `git ls-files .github/skills` liste `ship/SKILL.md`, `review-diff/SKILL.md` et `nouvel-endpoint/SKILL.md` |
| 2 | Leurs en-têtes sont valides | Dans chaque `SKILL.md`, `name` est égal au nom du dossier, `description` dit ce que fait la commande, et `disable-model-invocation: true` est présent. `/nouvel-endpoint` a un `argument-hint` |
| 3 | Les commandes laissent la décision à l'humain | `/ship` propose le commit avant de le faire et ne fusionne jamais ; `/review-diff` ne modifie aucun fichier ; `/nouvel-endpoint` attend l'accord sur son plan |
| 4 | Les commandes sont disponibles sur les deux surfaces | La fiche, partie 1, est remplie : menu `/` dans VS Code, `/skills list` dans Copilot CLI |
| 5 | L'issue 3 est livrée par une PR conforme au modèle | `gh pr list --state merged --json number,title,closingIssuesReferences` montre une PR qui ferme l'issue 3. Sa description contient Quoi, Pourquoi, Vérifié comment, Points d'attention et `Closes #3` |
| 6 | L'endpoint fonctionne par le Gateway | MiniBank lancé, `GET /api/transfers/limits/ACC-0002` renvoie `dailyLimit`, `sentToday` et `remaining`. Après un virement de 300 depuis ce compte, `sentToday` vaut 300. `GET /api/transfers/limits/ACC-9999` renvoie un 404 au format ProblemDetails |
| 7 | L'endpoint est testé | `dotnet test --solution MiniBank.slnx` réussit, et des tests d'intégration couvrent le cas nominal et le compte inconnu |
| 8 | Les limites des commandes sont relevées | La fiche, parties 2 et 3, est remplie |

## Pour aller plus loin

Ce point est facultatif et n'entre pas dans la validation : la PR de l'issue 3 porte une revue de Copilot, comparée au tableau de `/review-diff`.
