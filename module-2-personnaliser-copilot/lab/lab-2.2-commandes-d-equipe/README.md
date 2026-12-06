# Lab 2.2 — Commandes d'équipe

**45 min · échelon 3 : commandes d'équipe · cas d'usage : GitHub (flux de PR) · travail individuel**

## Contexte

Votre bibliothèque `docs/prompts.md` contient les prompts que vous retapez à chaque issue : relire un diff, décrire une PR. Dans ce lab, vous en faites des **commandes d'équipe** : des skills appelés par leur nom, `/nom`, versionnés dans `.github/skills/` et partagés avec toute l'équipe.

Vous écrivez trois commandes, puis vous livrez l'issue 3 avec elles, de l'endpoint à la pull request :

- `/nouvel-endpoint` ajoute un endpoint ;
- `/review-diff` relit le diff ;
- `/ship` livre la PR.

## Objectifs

À la fin du lab, vous savez :

- écrire un skill appelé explicitement : en-tête, arguments, corps du prompt ;
- appeler une commande dans VS Code et dans Copilot CLI ;
- enchaîner des commandes sur une issue réelle, en gardant la main à chaque étape ;
- constater ce qu'une commande ne fait pas seule.

## Avant de commencer

- **Dépôt à jour.** Le lab 2.1 est terminé et sa PR fusionnée. Sur `main` à jour, `git status --short` n'affiche rien.
- **En retard ?** Si le lab 2.1 n'est pas terminé, appliquez sa [correction](../lab-2.1-memoire-projet/correction/README.md), section « Rattraper ce lab ».
- **Ressources.** Copiez [`ressources/fiche-lab-2.2.md`](ressources/fiche-lab-2.2.md) **hors** du dossier MiniBank. Les deux autres ressources sont le contenu de vos commandes :
  - [`checklist-revue.md`](ressources/checklist-revue.md), pour `/review-diff` ;
  - [`modele-description-pr.md`](ressources/modele-description-pr.md), pour `/ship`.

> **Règle du lab.** Une commande propose, l'humain décide. Aucune commande ne fusionne, ne pousse sur `main` ni n'enchaîne une action irréversible sans votre accord.

## L'en-tête d'une commande

Une commande est un dossier `.github/skills/<nom>/` qui contient un fichier `SKILL.md`. Son en-tête :

```markdown
---
name: review-diff
description: Relit le diff de la branche courante par rapport à main avec la check-list de l'équipe, sans rien modifier. Commande d'équipe, à n'utiliser que sur appel explicite /review-diff.
argument-hint: <point à examiner en priorité, facultatif>
disable-model-invocation: true
---
```

| Champ | Règle |
|---|---|
| `name` | Minuscules, chiffres et tirets, 64 caractères au plus. Il est égal au nom du dossier |
| `description` | Ce que fait la commande, et quand l'utiliser |
| `argument-hint` | L'aide affichée dans la zone de saisie de VS Code à l'appel |
| `disable-model-invocation: true` | Le modèle ne charge pas la commande de lui-même : elle ne part que si on l'appelle |

VS Code documente ces quatre champs. Copilot CLI ne documente que `name` et `description` : l'étape 6 vous fait observer son comportement.

Le corps, sous l'en-tête, est le prompt lui-même. Le texte tapé après `/nom` l'accompagne : le corps dit comment s'en servir.

## Étapes

### 1. Écrire `/review-diff` et `/ship` (12 min)

Créez la branche :

```bash
git switch -c chore/commandes-equipe
```

Dans VS Code :

1. Lancez **Chat: Open Customizations**, choisissez **Skills**, puis **New Skill** pour l'espace de travail. Vous pouvez aussi créer le dossier et le fichier à la main.
2. Pour chaque commande, partez de votre prompt de la bibliothèque. Faites rédiger un premier jet par l'agent si vous le souhaitez, puis relisez chaque ligne.

Le contenu attendu :

- **`/review-diff`** (prompt 4 de la bibliothèque) :
  - relit `git diff main...HEAD` et les modifications non committées ;
  - ne modifie **aucun** fichier ;
  - applique [`checklist-revue.md`](ressources/checklist-revue.md) ;
  - répond par un tableau (point, verdict, fichier et ligne, explication), puis par « Prêt pour /ship » ou « À reprendre ».
- **`/ship`** (prompt 5 de la bibliothèque) :
  - prend le numéro de l'issue en argument ;
  - crée la branche si l'on est sur `main` ;
  - lance build et tests et s'arrête en cas d'échec ;
  - **propose** le message de commit et attend votre accord ;
  - pousse, puis ouvre la PR avec `gh pr create` et le corps de [`modele-description-pr.md`](ressources/modele-description-pr.md) ;
  - ne fusionne jamais.

### 2. Écrire `/nouvel-endpoint` (5 min)

Cette commande prend en arguments le service, la méthode et la route, et ce que renvoie l'endpoint. Son corps impose, dans l'ordre :

1. lire le dossier `Endpoints/` et le service applicatif du service visé ;
2. proposer un plan (route, codes HTTP, corps de réponse, fichiers, tests) et attendre votre accord ;
3. mettre la logique dans le service applicatif, chaque erreur en ProblemDetails avec un titre en français ;
4. vérifier que le Gateway expose déjà la route avant de toucher à sa configuration ;
5. ajouter des tests d'intégration du cas nominal et de chaque cas d'erreur ;
6. lancer build et tests, puis rappeler de lancer `/review-diff`.

Les conventions déjà écrites dans les instructions du lab 2.1, comme `decimal` ou ProblemDetails, n'ont pas à être recopiées dans les commandes.

### 3. Vérifier et livrer les commandes (5 min)

1. **Dans VS Code**, tapez `/` dans une session neuve : les trois commandes apparaissent. Choisissez-en une : l'aide de `argument-hint` s'affiche dans la zone de saisie.
2. **Dans Copilot CLI**, lancez `copilot`, puis `/skills list`. Si une session était déjà ouverte avant la création des fichiers, lancez d'abord `/skills reload`.
3. **Livrez les commandes.** Elles se relisent comme du code. Faites committer et ouvrir une PR par Copilot, relisez-la sur GitHub, puis fusionnez-la. Revenez ensuite sur `main` à jour (`git switch main`, puis `git pull`).

### 4. Issue 3 : l'endpoint, avec `/nouvel-endpoint` dans VS Code (12 min)

Sur GitHub, lisez l'issue 3, « Ajouter l'endpoint plafond restant du jour ».

1. Dans VS Code, ouvrez une session neuve, agent **Agent**, et joignez l'issue 3 par **+** > **Issue**.
2. Envoyez :

   ```text
   /nouvel-endpoint Transfers GET /api/transfers/limits/{accountId} : le plafond journalier
   du compte, le montant déjà émis aujourd'hui (UTC) et le montant restant, selon l'issue jointe.
   ```

3. Relisez le plan : contrat de réponse (`dailyLimit`, `sentToday`, `remaining`), 404 pour un compte inconnu, tests prévus. Corrigez-le si besoin, puis faites-le appliquer.
4. Approuvez les commandes une par une.
5. Une fois les tests verts, vérifiez sur l'application lancée :

   ```bash
   dotnet run --project src/MiniBank.AppHost
   ```

   Dans un autre terminal :

   ```bash
   curl -s http://localhost:5080/api/transfers/limits/ACC-0002
   curl -s -X POST http://localhost:5080/api/transfers -H 'Content-Type: application/json' \
     -d '{"sourceAccountId":"ACC-0002","targetAccountId":"ACC-0003","amount":300}'
   curl -s http://localhost:5080/api/transfers/limits/ACC-0002
   curl -s -i http://localhost:5080/api/transfers/limits/ACC-9999
   ```

   Le montant émis aujourd'hui passe de 0 à 300, le restant de 10 000 à 9 700, et le compte inconnu renvoie un 404 au format ProblemDetails. Arrêtez ensuite MiniBank.

### 5. Issue 3 : relire et livrer, dans Copilot CLI (8 min)

1. Lancez `copilot` à la racine de MiniBank, puis `/review-diff`. Lisez le tableau, et faites corriger les points « à corriger » qui relèvent de l'issue.
2. Envoyez `/ship 3`. Approuvez chaque commande après l'avoir lue, et validez le message de commit proposé.
3. Sur GitHub, relisez la PR : les quatre parties du modèle, `Closes #3` et un diff limité à l'issue. Fusionnez-la, puis revenez sur `main` à jour.

### 6. Ce que les commandes ne font pas seules (3 min)

1. Sur une branche jetable, modifiez une ligne de commentaire dans un fichier de Transfers.
2. Dans une session neuve de chaque surface, envoyez, **sans** barre oblique :

   ```text
   Relis le diff de ma branche par rapport à main, sans rien modifier.
   ```

3. Regardez dans la trace de la session si le skill `review-diff` a été chargé. Notez dans la fiche, partie 2, le comportement de chaque surface.
4. Abandonnez la branche jetable : annulez la modification, revenez sur `main`, puis supprimez la branche.

   ```bash
   git restore .
   git switch main
   git branch -d <branche-jetable>
   ```

Complétez la fiche, partie 3 : ce que vos commandes n'ont pas pu apporter à l'agent. Par exemple, d'où vient la structure des tests d'intégration créés par `/nouvel-endpoint` ?

## Pour aller plus loin

Faites relire la PR de l'issue 3 par Copilot (**Reviewers** > **Copilot**). La revue de code lit-elle vos instructions du lab 2.1 ? Comparez ses remarques au tableau de `/review-diff`.

## Correction

[`correction/`](correction/README.md) contient les trois commandes, une solution de l'issue 3 avec ses tests, et les commandes pour rattraper ce lab si vous êtes bloqué. Pendant le lab, gardez ce dossier hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Livrable

- Trois commandes dans `.github/skills/` : `ship`, `review-diff` et `nouvel-endpoint`.
- La PR des commandes et la PR de l'issue 3, fusionnées.
- L'endpoint `GET /api/transfers/limits/{accountId}`, avec ses tests d'intégration.
- La fiche du lab, remplie.

Les critères de validation sont dans [`validation.md`](validation.md).
