# Lab 2.4 — Correction

Ouvrez ce dossier **après** le lab pour comparer, ou si vous êtes bloqué. Pendant le lab, gardez-le hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Contenu

Le lot reproduit l'arborescence de MiniBank : on le copie tel quel à la racine du dépôt. Il correspond à la pull request de l'issue 5.

| Fichiers du lot `issue-5/` | Usage |
|---|---|
| `.github/skills/github-actions-dotnet/SKILL.md` | Les six conventions et la table des SHA |
| `.github/skills/github-actions-dotnet/modeles/ci.yml` | Le squelette de workflow du skill |
| `.github/workflows/ci.yml` | La CI de l'issue 5 : build, tests, couverture, résumé, artefact, seuil |
| `scripts/seuil-couverture.sh` | Le contrôle du seuil de 70 % |

**Relisez les SHA avant de vous en servir.** Ceux du lot correspondent aux versions du README du lab, relevées pendant la préparation de la formation. Vérifiez chacun avec `gh api repos/actions/<action>/commits/<version> --jq .sha` : c'est l'objet de l'étape 1.

Le ruleset ne se copie pas : il se crée sur GitHub, à l'étape 4 du lab.

## Rattraper ce lab

**Prérequis :** lab 2.3 terminé ou rattrapé : le script de couverture finit en code 0 sur `main`.

Les fichiers copiés remplacent les vôtres : partez de `main`, propre et à jour. Sous Windows, lancez ces commandes dans Git Bash. À la racine de MiniBank, en remplaçant le chemin par celui du dossier de ce lab :

```bash
CORRECTION="<chemin du dossier du lab 2.4>/correction"
git switch main && git pull
git switch -c ci/5-integration-continue
cp -R "$CORRECTION/issue-5/." .
git status --short                       # seuls les fichiers du lot
git add -A
git commit -m "ci: intégration continue sur les pull requests"
git push -u origin ci/5-integration-continue
gh pr create --title "ci: intégration continue sur les pull requests" --body "Correction du lab 2.4 appliquée.

Closes #5"
gh pr checks --watch                     # build-test au vert ; si aucun check n'est encore listé, relancez après quelques secondes
gh pr merge --squash --delete-branch
git switch main && git pull
```

Faites ensuite les étapes 4 et 5 du lab : le ruleset `main-protegee`, puis la PR qui fait baisser la couverture.

Une correction copiée vous permet de suivre le module suivant ; elle ne valide pas ce lab.
