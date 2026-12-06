# Lab 1.4 — Correction

Ouvrez ce dossier **après** le lab pour comparer, ou si vous êtes bloqué. Pendant le lab, gardez-le hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Contenu

Chaque lot reproduit l'arborescence de MiniBank : on le copie tel quel à la racine du dépôt. Un lot correspond à une pull request, ou à un commit pour la bibliothèque de prompts.

| Lot | Fichiers | Usage |
|---|---|---|
| `issue-1/` | Projet `tests/MiniBank.Transfers.Tests` (5 tests de frais), `TransferFeeCalculator.cs`, `global.json`, `Directory.Packages.props`, `MiniBank.slnx` | Issue 1 : test qui reproduit le constat, puis correctif minimal |
| `issue-2/` | `AccountEndpoints.cs` (Accounts), `views/account.html` (Web.Legacy) | Issue 2 : devise dans le relevé et à l'écran, contrat rétrocompatible |
| `prompts/` | `docs/prompts.md` | Une bibliothèque de cinq prompts |

Votre solution peut différer et rester juste. Ce qui compte :

- **issue 1 :** un test qui échoue pour la raison décrite dans l'issue, puis un correctif limité au calcul des frais ;
- **issue 2 :** aucun champ existant n'est renommé ni supprimé.

## Rattraper ce lab

**Prérequis :** labs 1.2 et 1.3 terminés ou rattrapés ; `gh auth status` montre le compte rattaché à l'organisation d'atelier.

Les fichiers copiés remplacent les vôtres : partez toujours de `main`, propre et à jour. Une correction copiée vous permet de suivre le lab suivant ; elle ne valide pas ce lab.

### 1. Publier le dépôt et le backlog

Faites l'étape 1 du lab telle quelle, avec Copilot CLI : elle ne dépend que du dépôt local. Les issues doivent porter les numéros 1 à 11. Sinon, arrêtez-vous et prévenez le formateur.

### 2. Issue 1

À la racine de MiniBank, en remplaçant le chemin par celui du dossier de ce lab :

```bash
CORRECTION="<chemin du dossier du lab 1.4>/correction"
git switch main && git pull
git switch -c fix/1-frais-de-virement
cp -R "$CORRECTION/issue-1/." .
dotnet build MiniBank.slnx
dotnet test --solution MiniBank.slnx     # 5 tests réussis
git status --short                       # seuls les fichiers du lot
git add -A
git commit -m "fix(transfers): appliquer la grille de frais entre devises"
git push -u origin fix/1-frais-de-virement
gh pr create --title "fix(transfers): appliquer la grille de frais entre devises" --body "Correction du lab 1.4 appliquée.

Closes #1"
gh pr merge --squash --delete-branch
git switch main && git pull
```

### 3. Issue 2

```bash
git switch -c fix/2-devise-releve
cp -R "$CORRECTION/issue-2/." .
dotnet build MiniBank.slnx
dotnet test --solution MiniBank.slnx
git add -A
git commit -m "fix(accounts): indiquer la devise dans le relevé"
git push -u origin fix/2-devise-releve
gh pr create --title "fix(accounts): indiquer la devise dans le relevé" --body "Correction du lab 1.4 appliquée.

Closes #2"
gh pr merge --squash --delete-branch
git switch main && git pull
```

Vérifiez ensuite sur l'application lancée : le relevé de `ACC-0012` contient `"currency":"TND"`, et l'écran « Compte » affiche la devise à côté de chaque montant.

### 4. Bibliothèque de prompts

```bash
cp -R "$CORRECTION/prompts/." .
git add docs/prompts.md
git commit -m "docs: bibliothèque de prompts"
git push
```

Relisez-la : au module 2, ses prompts 4 et 5 deviennent les commandes `/review-diff` et `/ship`.
