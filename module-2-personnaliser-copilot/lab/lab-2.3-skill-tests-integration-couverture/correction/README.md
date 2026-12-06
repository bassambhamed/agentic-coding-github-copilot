# Lab 2.3 — Correction

Ouvrez ce dossier **après** le lab pour comparer, ou si vous êtes bloqué. Pendant le lab, gardez-le hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Contenu

Le lot reproduit l'arborescence de MiniBank : on le copie tel quel à la racine du dépôt. Il correspond à la pull request de l'issue 4.

| Fichiers du lot `issue-4/` | Usage |
|---|---|
| `.github/skills/integration-tests/` : `SKILL.md`, `modeles/` (fabrique, doublures, exemple de test), `scripts/coverage.sh` | Le skill outillé |
| `tests/MiniBank.Transfers.Tests/TransferRefusalTests.cs` | Les refus de l'issue 4, et les autres refus |
| `tests/MiniBank.Transfers.Tests/TransferBookingTests.cs` | Virements réussis, consultation et historique, pour atteindre le seuil |
| `tests/MiniBank.EndToEnd.Tests/` | Le test de bout en bout Aspire.Hosting.Testing |
| `MiniBank.Transfers.Tests.csproj`, `Directory.Packages.props`, `MiniBank.slnx`, `dotnet-tools.json`, `.gitignore` | Paquets de couverture, ReportGenerator en outil local, projet de bout en bout, rapports exclus de Git |

Avec ce lot, la suite compte 20 tests : 19 dans le projet de Transfers et 1 de bout en bout. La couverture de lignes de `MiniBank.Transfers` est d'environ 85 %.

Votre suite peut être organisée autrement et rester juste. Ce qui compte :

- chaque refus vérifie le code HTTP et le titre du ProblemDetails ;
- le script de couverture finit en code 0 ;
- le skill se déclenche sans être nommé.

## Rattraper ce lab

**Prérequis :** lab 2.2 terminé ou rattrapé : les tests de l'issue 3 et le dossier `Support/` sont sur `main`.

Les fichiers copiés remplacent les vôtres : partez de `main`, propre et à jour. Sous Windows, lancez ces commandes dans Git Bash. À la racine de MiniBank, en remplaçant le chemin par celui du dossier de ce lab :

```bash
CORRECTION="<chemin du dossier du lab 2.3>/correction"
git switch main && git pull
git switch -c test/4-refus-virements
cp -R "$CORRECTION/issue-4/." .
dotnet build MiniBank.slnx
bash .github/skills/integration-tests/scripts/coverage.sh; echo "code de sortie : $?"   # 0
dotnet test --solution MiniBank.slnx     # 20 tests réussis, dont celui de bout en bout
git status --short                       # seuls les fichiers du lot, ni TestResults/ ni coverage-report/
git add -A
git commit -m "test(transfers): couvrir les refus de virement"
git push -u origin test/4-refus-virements
gh pr create --title "test(transfers): couvrir les refus de virement" --body "Correction du lab 2.3 appliquée.

Closes #4"
gh pr merge --squash --delete-branch
git switch main && git pull
```

Arrêtez toute instance de MiniBank avant de lancer le test de bout en bout.

Une correction copiée vous permet de suivre le lab suivant ; elle ne valide pas ce lab.
