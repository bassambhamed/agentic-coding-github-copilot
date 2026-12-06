# Lab 3.1 — Correction

Ouvrez ce dossier **après** le lab pour comparer, ou si vous êtes bloqué. Pendant le lab, gardez-le hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Contenu

Chaque lot reproduit l'arborescence de MiniBank : on le copie tel quel à la racine du dépôt. Il y a un lot par pull request.

| Lot | Fichiers | Usage |
|---|---|---|
| `garde-fous/` | `.github/hooks/garde-fous.json` | Les trois événements : `preToolUse`, `postToolUse`, `postToolUseFailure`, avec leurs variantes `bash` et `powershell` |
| | `.github/hooks/scripts/garde-fou.sh` | Les six règles de l'équipe ; refus journalisés |
| | `.github/hooks/scripts/journaliser.sh` | Une ligne JSON par action, hors du dépôt |
| | `.github/hooks/scripts/masquer.jq` | Le masque des secrets, partagé par les deux scripts |
| `issue-6/` | `src/MiniBank.FxRates/appsettings.json` | La valeur sensible retirée |
| | `src/MiniBank.AppHost/AppHost.cs` | Le paramètre secret `fx-api-key`, transmis à FxRates par `FxProvider__ApiKey` |
| | `tests/MiniBank.EndToEnd.Tests/TransferThroughGatewayTests.cs` | Le test fournit une valeur fictive du paramètre |
| | `.github/copilot-instructions.md` | Où vit un secret, et la commande `dotnet user-secrets` |

**Réponses aux questions de la fiche.**

- **Partie 3.** Le commit fait dans le terminal n'est pas vérifié : un hook encadre les outils de l'agent, pas vos propres commandes. Pour un humain, c'est la CI et le ruleset qui tiennent la règle.
- **Partie 4.** La valeur reste lisible dans l'historique : retirer un fichier ne réécrit pas les commits passés. Un secret poussé est un secret compromis : on le révoque et on en émet un nouveau. Réécrire l'historique ne suffit pas, des copies existent déjà.
- **Partie 5.** Non : le commit a été fait par vous, hors de l'agent. C'est GitHub qui l'a refusé, au push.
- **Partie 6.** Un hook ne protège que ce qu'il sait reconnaître : une liste de motifs a des trous, un délai dépassé laisse passer, et les actions humaines lui échappent.

## Rattraper ce lab

**Prérequis :** lab 2.4 terminé ou rattrapé : CI verte sur `main`, ruleset `main-protegee` actif ; `jq` installé.

Les fichiers copiés remplacent les vôtres : partez de `main`, propre et à jour. Sous Windows, lancez ces commandes dans Git Bash. À la racine de MiniBank, en remplaçant le chemin par celui du dossier de ce lab :

```bash
CORRECTION="<chemin du dossier du lab 3.1>/correction"
git switch main && git pull

# Les garde-fous
git switch -c chore/garde-fous
cp -R "$CORRECTION/garde-fous/." .
git status --short                       # seuls les fichiers du lot
git add -A
git commit -m "chore(hooks): garde-fous et journal de l'agent"
git push -u origin chore/garde-fous
gh pr create --title "chore(hooks): garde-fous et journal de l'agent" --body "Correction du lab 3.1 appliquée."
gh pr checks --watch                     # build-test au vert ; si aucun check n'est encore listé, relancez après quelques secondes
gh pr merge --squash --delete-branch
git switch main && git pull

# L'issue 6
git switch -c fix/6-secrets-hors-du-depot
cp -R "$CORRECTION/issue-6/." .
git status --short
git add -A
git commit -m "fix(secrets): clé du fournisseur de taux en paramètre Aspire"
git push -u origin fix/6-secrets-hors-du-depot
gh pr create --title "fix(secrets): clé du fournisseur de taux en paramètre Aspire" --body "Correction du lab 3.1 appliquée.

Closes #6"
gh pr checks --watch
gh pr merge --squash --delete-branch
git switch main && git pull
```

Donnez ensuite sa valeur locale au paramètre, une fois par poste. Reprenez la valeur que contenait `appsettings.json` :

```bash
dotnet user-secrets set "Parameters:fx-api-key" "<valeur>" --project src/MiniBank.AppHost
```

Faites enfin l'étape 5 du lab : la protection des pushs ne se copie pas.

Une correction copiée vous permet de suivre la suite ; elle ne valide pas ce lab.
