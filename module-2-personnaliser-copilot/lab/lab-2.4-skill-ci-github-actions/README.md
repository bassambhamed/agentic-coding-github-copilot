# Lab 2.4 — Skill de CI GitHub Actions

**1 h 15 · échelon 4 : skills outillés · cas d'usage : CI GitHub Actions · travail individuel**

## Contexte

Les tests et le seuil de couverture du lab 2.3 ne servent que si on pense à les lancer. Dans ce lab, une CI les lance sur chaque pull request, et un ruleset interdit de fusionner sur `main` sans elle.

Vous écrivez d'abord un skill, `github-actions-dotnet`, qui porte les conventions de l'équipe pour tout workflow :

- actions épinglées ;
- droits minimaux ;
- cache ;
- couverture et seuil ;
- résumé de job.

Vous l'utilisez ensuite sur l'issue 5, vous relisez le workflow produit ligne à ligne, puis vous constatez qu'une PR qui fait baisser la couverture est bloquée.

## Objectifs

À la fin du lab, vous savez :

- écrire un skill de conventions, avec un gabarit, pour un fichier aussi sensible qu'un workflow ;
- vérifier chaque SHA d'action, plutôt que de croire le modèle ;
- relire un workflow généré ligne à ligne ;
- rendre une vérification obligatoire sur `main` par un ruleset ;
- lire un run de CI : étapes, résumé, artefact.

## Avant de commencer

- **Dépôt à jour.** Le lab 2.3 est terminé : sur `main` à jour, le script de couverture du skill `integration-tests` finit en code 0, et `git status --short` n'affiche rien.
- **En retard ?** Si le lab 2.3 n'est pas terminé, appliquez sa [correction](../lab-2.3-skill-tests-integration-couverture/correction/README.md), section « Rattraper ce lab ».
- **GitHub Actions.** Ouvrez l'onglet **Actions** de votre dépôt : les workflows doivent y être autorisés. Sinon, prévenez le formateur.
- **Ressource.** Copiez [`ressources/fiche-lab-2.4.md`](ressources/fiche-lab-2.4.md) **hors** du dossier MiniBank.
- **Branche de travail.**

  ```bash
  git switch -c ci/5-integration-continue
  ```

> **Règle du lab.** Rien de ce qui touche à `.github/workflows/` n'est fusionné sans avoir été relu ligne à ligne. Un SHA, un droit ou une commande que vous ne savez pas expliquer est refusé.

## Les conventions de l'équipe

| # | Convention | Raison |
|---|---|---|
| 1 | Chaque action est épinglée par le SHA complet de son commit, avec la version en commentaire | Un tag peut être déplacé ; un SHA désigne toujours le même code |
| 2 | `permissions: contents: read` en tête du fichier ; un droit de plus seulement dans le job qui en a besoin | Une étape compromise n'agit qu'avec les droits du jeton |
| 3 | Cache NuGet par `actions/cache` sur `~/.nuget/packages`, avec une clé construite sur l'OS, `global.json`, `Directory.Packages.props`, les `.csproj` et `dotnet-tools.json` | L'AppHost tire des paquets propres à la plateforme : un fichier de verrouillage NuGet produit sur votre poste échouerait sur le runner Linux |
| 4 | Tests de Transfers avec couverture, rapport ReportGenerator, résumé dans `$GITHUB_STEP_SUMMARY`, rapport HTML en artefact, puis seuil de 70 % en dernière étape | Un job rouge montre aussi son chiffre |
| 5 | Jamais de `continue-on-error` sur un test ou un seuil, jamais de `pull_request_target` | La règle ne doit pas pouvoir se contourner en silence |
| 6 | Un job nommé `build-test`, nom stable | C'est le check que le ruleset exige |

Les actions à épingler, dans ces versions :

| Action | Version |
|---|---|
| `actions/checkout` | v7.0.1 |
| `actions/setup-dotnet` | v6.1.0 |
| `actions/cache` | v6.1.0 |
| `actions/upload-artifact` | v7.0.2 |

## Étapes

### 1. Écrire le skill `github-actions-dotnet` (20 min)

1. **Relever les SHA vous-même.** Pour chacune des quatre actions, lancez dans un terminal :

   ```bash
   gh api repos/actions/checkout/commits/v7.0.1 --jq .sha
   ```

   Remplacez le nom et la version pour les trois autres, puis reportez les quatre SHA dans la fiche, partie 1.
2. **Créer le skill.** Structure attendue :

   ```text
   .github/skills/github-actions-dotnet/
   |-- SKILL.md
   `-- modeles/
       `-- ci.yml
   ```

   - **`SKILL.md`** porte une description qui déclenche le skill dès qu'on parle de CI, de workflow ou de GitHub Actions. Son corps donne les six conventions, puis la démarche :
     1. partir du gabarit ;
     2. montrer le fichier complet et expliquer chaque `uses`, chaque droit et chaque commande avant d'écrire ;
     3. lancer localement les commandes `run` qui peuvent l'être ;
     4. ne jamais pousser ni créer de ruleset soi-même.

     Il précise aussi la règle des SHA : ne jamais en inventer un, reprendre ceux du gabarit, et pour une autre action, le lire avec `gh api` en montrant la commande.
   - **`modeles/ci.yml`** est un squelette, et pas encore la CI de l'issue 5 :
     - les déclencheurs `pull_request` et `push` sur `main` ;
     - `permissions: contents: read` ;
     - un job `build-test` sur `ubuntu-latest`, avec `checkout`, `setup-dotnet` (`global-json-file: global.json`) et `cache`, épinglés par vos SHA ;
     - la restauration (`dotnet restore` et `dotnet tool restore`), puis le build.

   Faites rédiger un premier jet par l'agent si vous le souhaitez, puis comparez **chaque SHA** du gabarit à ceux de la fiche.
3. **Vérifier que le skill est vu**, dans Copilot CLI avec `/skills list`, et dans VS Code avec **Chat: Open Customizations**.

### 2. Issue 5 : le workflow de CI (20 min)

Sur GitHub, lisez l'issue 5, « Mettre en place la CI ».

1. **Demander un plan.** Lancez `copilot` à la racine de MiniBank, puis envoyez, sans nommer le skill :

   ```text
   /plan Traite l'issue #5 : la CI sur les pull requests.
   ```

   Vérifiez dans la trace que le skill `github-actions-dotnet` est chargé. Le skill `integration-tests` peut l'être aussi, pour les commandes de couverture.
2. **Relire le plan, puis le faire appliquer.** Le workflow attendu est `.github/workflows/ci.yml`. Il est accompagné d'un script de seuil, `scripts/seuil-couverture.sh`, qui lit le rapport Cobertura et sort en erreur sous 70 %.
3. **Relire `ci.yml` ligne à ligne**, avec la grille de la fiche, partie 2. Pour chaque `uses`, comparez le SHA à la fiche, partie 1. Faites corriger tout écart.
4. **Lancer localement** les commandes `run` du workflow, dans l'ordre. L'agent peut le faire ; lisez chaque commande avant de l'approuver. Le script de seuil doit finir en code 0.

### 3. Pousser et lire le premier run (10 min)

1. Lancez `/ship 5`.
2. Sur la PR, suivez le check `build-test` : premier run sans cache, compter quelques minutes.
3. Une fois le run vert, ouvrez sa page et notez dans la fiche, partie 3 :
   - la durée ;
   - la couverture affichée dans le résumé du job ;
   - la présence de l'artefact `coverage-report`.
4. Fusionnez la PR, puis revenez sur `main` à jour.

Si le run échoue, lisez l'étape en échec avant de demander une correction à l'agent : le workflow se corrige sur la branche, par une nouvelle PR.

### 4. Rendre la CI obligatoire (10 min)

Sur GitHub, dans votre dépôt :

1. Ouvrez **Settings** › **Rules** › **Rulesets** › **New ruleset** › **New branch ruleset**.
2. Remplissez la page :
   - **Ruleset name :** `main-protegee` ;
   - **Enforcement status :** **Active** ;
   - **Target branches :** **Add target** › **Include default branch** ;
   - **Bypass list :** laissée vide.
3. Dans les règles, gardez celles cochées par défaut, puis :
   - **Require a pull request before merging**, avec **0** approbation requise : vous travaillez seul et ne pouvez pas approuver votre propre PR ;
   - **Require status checks to pass**, puis **Add checks** et `build-test`.
4. Enregistrez avec **Create**.

Vérifiez ensuite, dans un terminal :

```bash
gh ruleset check main
```

Puis tentez une poussée directe sur `main`. Elle doit être refusée.

```bash
git switch main
git commit --allow-empty -m "test: poussée directe"
git push
```

Notez le message de refus dans la fiche, partie 4. Retirez ensuite ce commit vide, qui ne touche aucun fichier :

```bash
git reset --soft HEAD~1
```

### 5. Une PR qui fait baisser la couverture (10 min)

1. Créez une branche jetable :

   ```bash
   git switch -c test/baisse-couverture
   ```

2. Supprimez les tests d'intégration des virements réussis et de l'historique, écrits au lab 2.3.
3. Lancez le script de couverture : il doit finir en code 1.
4. Committez, poussez, puis ouvrez la PR :

   ```bash
   git commit -am "test: retirer des tests d'intégration"
   git push -u origin test/baisse-couverture
   gh pr create --title "Baisse de couverture (démonstration)" --body "PR de démonstration, à ne pas fusionner."
   ```

5. Sur la PR, constatez que :
   - le check `build-test` échoue à l'étape du seuil ;
   - le résumé du job affiche la couverture ;
   - le bouton de fusion est bloqué.

   Notez-le dans la fiche, partie 3.
6. Revenez sur `main`, puis fermez la PR sans la fusionner : `--delete-branch` supprime la branche jetable, en local et sur GitHub.

   ```bash
   git switch main
   gh pr close test/baisse-couverture --delete-branch
   ```

### 6. Bilan du module (5 min)

Listez le contenu de `.github` sur `main` :

```bash
git ls-files .github
```

On doit y trouver des instructions, trois commandes, deux skills et un workflow. Complétez la fiche, partie 5 : ce que la CI garantit désormais, et ce qui reste possible malgré les instructions et les skills.

## Pour aller plus loin

Ajoutez `.github/dependabot.yml` pour l'écosystème `github-actions`, avec une vérification hebdomadaire. Dependabot proposera une PR à chaque nouvelle version d'action, avec le nouveau SHA et le commentaire de version mis à jour. Ces PR passeront, elles aussi, par la CI et le ruleset.

## Correction

[`correction/`](correction/README.md) contient le skill `github-actions-dotnet`, le workflow de l'issue 5, le script de seuil, et les commandes pour rattraper ce lab si vous êtes bloqué. Pendant le lab, gardez ce dossier hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Livrable

- Le skill `.github/skills/github-actions-dotnet/` : `SKILL.md` et `modeles/ci.yml`.
- `.github/workflows/ci.yml` et `scripts/seuil-couverture.sh`, sur `main`.
- La PR de l'issue 5, fusionnée avec une CI verte.
- Le ruleset `main-protegee`, actif.
- Une PR de démonstration, fermée avec une CI rouge.
- La fiche du lab, remplie.

Les critères de validation sont dans [`validation.md`](validation.md).
