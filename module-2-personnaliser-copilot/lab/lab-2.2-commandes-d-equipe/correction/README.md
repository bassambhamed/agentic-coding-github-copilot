# Lab 2.2 — Correction

Ouvrez ce dossier **après** le lab pour comparer, ou si vous êtes bloqué. Pendant le lab, gardez-le hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Contenu

Chaque lot reproduit l'arborescence de MiniBank : on le copie tel quel à la racine du dépôt. Un lot correspond à une pull request.

| Lot | Fichiers | Usage |
|---|---|---|
| `commandes/` | `.github/skills/review-diff/SKILL.md`, `.github/skills/ship/SKILL.md`, `.github/skills/nouvel-endpoint/SKILL.md` | Les trois commandes d'équipe |
| `issue-3/` | `TransferContracts.cs`, `TransferService.cs`, `TransferEndpoints.cs` (Transfers) ; `DailyLimitEndpointTests.cs` et `Support/` (projet de tests) ; `MiniBank.Transfers.Tests.csproj` et `Directory.Packages.props` | Issue 3 : l'endpoint du plafond restant et ses tests d'intégration |

Vos commandes peuvent être formulées autrement et rester justes. Ce qui compte :

- l'en-tête porte `disable-model-invocation: true` ;
- `/ship` attend votre accord avant de committer, et ne fusionne jamais ;
- `/review-diff` ne modifie rien.

Le dossier `Support/` du lot `issue-3` contient la fabrique de tests et les doublures d'Accounts et de FxRates. Le lab 2.3 en fait les gabarits de son skill.

## Rattraper ce lab

**Prérequis :** lab 2.1 terminé ou rattrapé.

Les fichiers copiés remplacent les vôtres : partez toujours de `main`, propre et à jour. Une correction copiée vous permet de suivre le lab suivant ; elle ne valide pas ce lab.

### 1. Les commandes

À la racine de MiniBank, en remplaçant le chemin par celui du dossier de ce lab :

```bash
CORRECTION="<chemin du dossier du lab 2.2>/correction"
git switch main && git pull
git switch -c chore/commandes-equipe
cp -R "$CORRECTION/commandes/." .
git add -A
git commit -m "chore: commandes d'équipe review-diff, ship et nouvel-endpoint"
git push -u origin chore/commandes-equipe
gh pr create --title "chore: commandes d'équipe" --body "Correction du lab 2.2 appliquée."
gh pr merge --squash --delete-branch
git switch main && git pull
```

Vérifiez qu'elles sont vues : `/skills list` dans Copilot CLI, **Chat: Open Customizations** dans VS Code.

### 2. Issue 3

```bash
git switch -c feat/3-plafond-restant
cp -R "$CORRECTION/issue-3/." .
dotnet build MiniBank.slnx
dotnet test --solution MiniBank.slnx     # 7 tests réussis
git status --short                       # seuls les fichiers du lot
git add -A
git commit -m "feat(transfers): exposer le plafond restant du jour"
git push -u origin feat/3-plafond-restant
gh pr create --title "feat(transfers): exposer le plafond restant du jour" --body "Correction du lab 2.2 appliquée.

Closes #3"
gh pr merge --squash --delete-branch
git switch main && git pull
```

Vérifiez ensuite sur l'application lancée :

```bash
curl -s http://localhost:5080/api/transfers/limits/ACC-0002     # 200, avec dailyLimit, sentToday et remaining
curl -s -i http://localhost:5080/api/transfers/limits/ACC-9999  # 404, au format ProblemDetails
```
