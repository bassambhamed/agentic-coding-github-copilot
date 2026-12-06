# Lab 2.1 — Correction

Ouvrez ce dossier **après** le lab pour comparer, ou si vous êtes bloqué. Pendant le lab, gardez-le hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Contenu

Le lot reproduit l'arborescence de MiniBank : on le copie tel quel à la racine du dépôt.

| Lot | Fichiers | Usage |
|---|---|---|
| `instructions/` | `.github/copilot-instructions.md`, `.github/instructions/tests.instructions.md`, `.github/instructions/web.instructions.md` | Les instructions du dépôt et les deux instructions par chemin |

Vos instructions peuvent être formulées autrement et rester justes. Ce qui compte :

- chaque ligne traduit une décision de l'équipe ou une commande vérifiée ;
- rien ne décrit ce que l'agent retrouve seul, comme la liste des projets ;
- le fichier reste court.

## Rattraper ce lab

**Prérequis :** module 1 terminé ou rattrapé (voir les corrections des labs 1.2 à 1.4).

Les fichiers copiés remplacent les vôtres : partez de `main`, propre et à jour. À la racine de MiniBank, en remplaçant le chemin par celui du dossier de ce lab :

```bash
CORRECTION="<chemin du dossier du lab 2.1>/correction"
git switch main && git pull
git switch -c docs/instructions-copilot
cp -R "$CORRECTION/instructions/." .
git status --short                       # seuls les fichiers du lot
git add -A
git commit -m "docs: instructions Copilot du dépôt"
git push -u origin docs/instructions-copilot
gh pr create --title "docs: instructions Copilot du dépôt" --body "Correction du lab 2.1 appliquée."
gh pr merge --squash --delete-branch
git switch main && git pull
```

Vérifiez ensuite que les instructions sont chargées : `/instructions` dans une nouvelle session de Copilot CLI, **Chat: Open Customizations** dans VS Code.

Une correction copiée vous permet de suivre le lab suivant ; elle ne valide pas ce lab.
