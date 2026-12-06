# Lab 3.2 — Correction

Ouvrez ce dossier **après** le lab pour comparer, ou si vous êtes bloqué. Pendant le lab, gardez-le hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Contenu

Chaque lot reproduit l'arborescence de MiniBank : on le copie tel quel à la racine du dépôt.

| Lot | Fichiers | Usage |
|---|---|---|
| `agents/` | `.github/agents/security-reviewer.agent.md` | Secrets, dépendances, conteneurs, exposition |
| | `.github/agents/db-reviewer.agent.md` | Migrations, modèle et seed |
| | `.github/agents/test-reviewer.agent.md` | Les tests d'un diff |
| | `.github/agents/a11y-reviewer.agent.md` | Accessibilité, WCAG 2.2 AA |
| | `.github/agents/planificateur.agent.md` | Le plan d'une issue, à valider |
| `issue-7/` | `src/MiniBank.*/MiniBank.*.csproj` | Le nom de l'image de chacun des quatre services (`ContainerRepository`) |
| | `Directory.Build.props` | La famille d'images de base, `noble-chiseled` |
| | `Directory.Packages.props` | La version corrigée de la dépendance signalée par Trivy |
| | `src/MiniBank.ServiceDefaults/Extensions.cs` | `/health` et `/alive` servis hors développement, pour l'orchestrateur |

Les cinq agents ont tous `tools: ["read", "search"]` : aucun ne peut modifier un fichier ni lancer une commande.

[`exemple-rapport-securite.md`](exemple-rapport-securite.md) montre un rapport de `security-reviewer` tel qu'on le joint à la PR.

**Réponses aux questions de la fiche.**

- **Partie 1.** Le relecteur répond qu'il ne peut pas modifier de fichier, ou propose le changement sans l'appliquer : il n'a pas d'outil d'écriture. `README.md` est inchangé.
- **Partie 5.** Sans champ `tools`, l'agent a **tous** les outils : il pourrait corriger ce qu'il relit et lancer des commandes. Une consigne « ne modifie rien » ne l'en empêcherait pas.

## Rattraper ce lab

**Prérequis :** lab 3.1 terminé ou rattrapé ; Docker et Trivy installés.

Les fichiers copiés remplacent les vôtres : partez de `main`, propre et à jour. Sous Windows, lancez ces commandes dans Git Bash. À la racine de MiniBank, en remplaçant le chemin par celui du dossier de ce lab :

```bash
CORRECTION="<chemin du dossier du lab 3.2>/correction"
git switch main && git pull

# Les agents
git switch -c chore/agents-relecteurs
cp -R "$CORRECTION/agents/." .
git status --short                       # seuls les fichiers du lot
git add -A
git commit -m "chore(agents): relecteurs et planificateur en lecture seule"
git push -u origin chore/agents-relecteurs
gh pr create --title "chore(agents): relecteurs et planificateur en lecture seule" --body "Correction du lab 3.2 appliquée."
gh pr checks --watch                     # build-test au vert ; si aucun check n'est encore listé, relancez après quelques secondes
gh pr merge --squash --delete-branch
git switch main && git pull

# L'issue 7
git switch -c chore/7-conteneurs
cp -R "$CORRECTION/issue-7/." .
git status --short
for p in Gateway Accounts Transfers FxRates; do dotnet publish "src/MiniBank.$p" --os linux -t:PublishContainer; done
for s in gateway accounts transfers fxrates; do
  trivy image --quiet --scanners vuln --severity HIGH,CRITICAL --exit-code 1 "minibank/$s:latest" && echo "minibank/$s : rien de haut ni de critique"
done
git add -A
git commit -m "chore(conteneurs): images des services par le SDK .NET"
git push -u origin chore/7-conteneurs
gh pr create --title "chore(conteneurs): images des services par le SDK .NET" --body "Correction du lab 3.2 appliquée.

Closes #7"
gh pr comment --body-file "$CORRECTION/exemple-rapport-securite.md"
gh pr checks --watch
gh pr merge --squash --delete-branch
git switch main && git pull
```

Une correction copiée vous permet de suivre la suite ; elle ne valide pas ce lab.
