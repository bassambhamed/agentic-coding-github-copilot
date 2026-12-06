# Lab 1.4 — De l'issue GitHub à la pull request

**1 h 30 · échelon 1 : commandes natives · cas d'usage : GitHub (issues, pull requests) · travail individuel**

## Contexte

MiniBank n'existe encore que sur votre poste. Dans ce lab, vous le publiez sur GitHub avec son backlog, puis vous traitez deux issues de bout en bout : de l'issue à la pull request fusionnée.

- L'issue 1 se traite dans VS Code, en mode agent.
- L'issue 2 se traite dans Copilot CLI.

En fin de lab, vous comparez les deux sessions.

## Objectifs

À la fin du lab, vous savez :

- faire créer par l'agent un dépôt GitHub, ses labels et ses issues, en contrôlant chaque commande ;
- reproduire un problème par un test qui échoue avant de le corriger ;
- faire relire un diff, puis rédiger une description de PR courte et vérifiable ;
- lier une PR à son issue pour la fermer à la fusion ;
- comparer l'IDE et le terminal sur une même tâche.

## Avant de commencer

- **MiniBank.** Les labs 1.1 à 1.3 sont terminés, et MiniBank est arrêté. Dans le dépôt MiniBank, `git status --short` n'affiche rien.
- **En retard ?** Si le lab 1.3 n'est pas terminé, appliquez sa [correction](../lab-1.3-mode-agent-comprendre-minibank/correction/README.md), section « Rattraper ce lab ».
- **GitHub CLI.** `gh` est installé et connecté au compte rattaché à l'organisation d'atelier :

  ```bash
  gh auth status
  ```

- **Organisation d'atelier.** Le formateur vous a donné son nom. Ci-dessous, il s'écrit `<organisation>`, et `<login>` désigne votre identifiant GitHub.
- **Ressources.** Copiez [`ressources/grille-comparaison.md`](ressources/grille-comparaison.md) et [`ressources/bibliotheque-prompts.md`](ressources/bibliotheque-prompts.md) **hors** du dossier MiniBank.

> **Règle du lab.** Une commande qui écrit sur GitHub (création, push, PR) s'approuve **une fois**, jamais pour la session. Toute modification hors du périmètre de l'issue est refusée, même si elle semble une amélioration : notez-la, elle fera l'objet d'une autre issue.

## Étapes

### 1. Publier MiniBank et son backlog, dans Copilot CLI (20 min)

Lancez `copilot` à la racine de MiniBank, puis envoyez, après avoir remplacé `<organisation>` et `<login>` :

```text
Publie ce dépôt sur GitHub avec gh :
1. crée le dépôt privé <organisation>/minibank-<login> et pousses-y la branche main ;
2. crée les labels décrits dans scripts/issues.yaml, avec leur couleur et leur description ;
3. crée ensuite les issues du fichier, une par une et dans l'ordre du fichier,
   avec leur titre, leur corps et leurs labels.
Ne crée rien d'autre sur GitHub : ni issue de test, ni pull request.
```

- **Lisez chaque commande avant de l'approuver.** Si Copilot propose un script pour enchaîner les créations, lisez-le en entier avant de l'approuver.
- **Labels par défaut.** Un dépôt neuf contient déjà des labels par défaut, dont `bug` : c'est normal.

Vérifiez ensuite, sans passer par le modèle :

```text
!gh label list
!gh issue list --state all --limit 20
```

**Les issues doivent porter les numéros 1 à 11, dans l'ordre du fichier.** L'issue 1 est « Frais de virement en devise incorrects », l'issue 11 « Déployer sur Kubernetes ». Les labs suivants s'appuient sur ces numéros. Si la numérotation diffère, **arrêtez-vous et prévenez le formateur** : un numéro d'issue n'est jamais réutilisé.

Ouvrez enfin le dépôt dans le navigateur (`!gh repo view --web`) et regardez `docs/architecture.md` : GitHub affiche son schéma Mermaid.

Quittez Copilot CLI (`/exit`).

### 2. Issue 1, dans VS Code en mode agent (30 min)

1. **Lire l'issue.** Sur GitHub, lisez l'issue 1 en entier : constat, règle attendue, reproduction, critères d'acceptation.
2. **Demander un plan.** Dans VS Code, ouvrez une nouvelle session de chat, agent **Agent**. Joignez l'issue 1 par le bouton **+** > **Issue**, ou collez son texte, puis envoyez :

   ```text
   /plan Corrige l'issue jointe. Démarche imposée :
   1. crée la branche fix/1-frais-de-virement depuis main ;
   2. reproduis le constat par un test unitaire qui échoue, dans un projet de tests
      xUnit v3 tests/MiniBank.Transfers.Tests, ajouté à MiniBank.slnx, avec les versions
      de paquets dans Directory.Packages.props (gestion centralisée) ;
   3. couvre la grille de frais : même devise, minimum, demi-centimes ;
   4. montre-moi le test rouge avant toute correction ;
   5. corrige avec le plus petit changement possible ;
   6. lance dotnet build et les tests : tout doit passer.
   Ne modifie rien d'autre que ce qu'exige l'issue.
   ```

   Relisez le plan :
   - L'agent a-t-il compris la cause, ou devine-t-il ?
   - Le périmètre est-il limité à l'issue ?

   Corrigez le plan si besoin, puis lancez **Implement Plan**.
3. **Le test rouge.** Approuvez les commandes une par une. Avant toute correction, le test doit échouer **pour la raison décrite dans l'issue** : 2,13 attendu, 2,12 obtenu. Un test qui échoue pour une autre raison, comme une erreur de compilation ou un test mal écrit, ne prouve rien.

   Si `dotnet test` échoue avant même d'exécuter les tests, faites analyser l'erreur par l'agent : c'est un réglage du dépôt, pas un problème de code.
4. **Le correctif.** Une fois le correctif appliqué et les tests verts, relisez le diff fichier par fichier. **Gardez** ce qui relève de l'issue et **annulez** le reste.
5. **Faire relire le diff.** Envoyez :

   ```text
   Relis le diff de la branche par rapport à main comme un relecteur exigeant :
   respect des critères d'acceptation de l'issue, changements hors périmètre,
   cas non testés. Ne modifie rien.
   ```

6. **Committer, pousser et ouvrir la PR.** Envoyez :

   ```text
   Committe sur la branche avec un message clair, pousse-la, puis ouvre la pull request
   avec gh. Description courte, en quatre parties : Quoi, Pourquoi, Vérifié comment,
   Points d'attention. Termine par « Closes #1 ».
   ```

7. **Relire et fusionner.** Ouvrez la PR sur GitHub. La description doit être factuelle, l'issue 1 doit apparaître dans **Development**, et le diff doit être limité à l'issue. Fusionnez-la vous-même avec **Squash and merge**. L'issue 1 se ferme alors automatiquement.
8. **Revenir sur `main` à jour.** Dans le terminal :

   ```bash
   git switch main
   git pull
   ```

### 3. Issue 2, dans Copilot CLI (25 min)

1. **Charger l'issue et planifier.** Lancez `copilot` à la racine de MiniBank, puis envoyez :

   ```text
   /plan Corrige l'issue #2. Crée d'abord la branche fix/2-devise-releve depuis main.
   Le contrat d'API doit rester rétrocompatible. Ne modifie que ce qu'exige l'issue.
   Vérification prévue : dotnet build, les tests existants, puis l'API et l'écran
   « Compte » sur l'application lancée.
   ```

   `#2` joint l'issue au contexte. Relisez le plan et corrigez-le si besoin. Pour le faire appliquer, revenez au mode standard, puis demandez à Copilot d'appliquer le plan.

   **Maj+Tab** fait passer d'un mode au suivant, dans l'ordre standard, plan, autopilot. Depuis le mode plan, il faut donc deux appuis : le premier mène à l'autopilot, qui n'est pas au programme du module 1. Vérifiez le mode affiché avant d'envoyer.
2. **Approuver les commandes.** Approuvez-les une par une. Refusez toute modification hors du périmètre de l'issue.
3. **Vérifier sur l'application lancée.**
   1. Démarrez MiniBank vous-même dans un autre terminal :

      ```bash
      dotnet run --project src/MiniBank.AppHost
      ```

   2. Faites interroger le relevé d'un compte en TND par Copilot, après avoir lu la commande proposée, par exemple `curl -s http://localhost:5080/api/accounts/ACC-0012/statement`. La réponse doit indiquer la devise, et **aucun champ existant n'a changé de nom ni disparu**.
   3. Dans le navigateur, sur http://localhost:5080, ouvrez **Clients**, puis un client, puis l'un de ses comptes. La devise doit s'afficher à côté de chaque montant du relevé.
4. **Faire relire le diff**, avec le même prompt qu'à l'étape 2.
5. **Ouvrir la PR.** Faites-la ouvrir avec `gh`, en indiquant la même structure de description qu'à l'étape 2 et `Closes #2`. Approuvez chaque commande après l'avoir lue.
6. **Relire et fusionner.** Relisez la PR sur GitHub, puis fusionnez-la : l'issue 2 se ferme.
7. **Revenir sur `main` à jour.** Arrêtez MiniBank, puis `git switch main` et `git pull`.

### 4. Comparer les deux sessions (10 min)

Remplissez [`grille-comparaison.md`](ressources/grille-comparaison.md) :

- contexte consommé ;
- approbations demandées ;
- qualité du diff ;
- qualité de la description de PR ;
- ce que vous avez dû corriger vous-même.

Les indicateurs à relever sont :

| Surface | Indicateurs |
|---|---|
| Copilot CLI | `/context` et `/usage` |
| VS Code | Contrôle de fenêtre de contexte de la session, et tableau de bord Copilot de la barre d'état |

La grille est partagée en fin de journée.

### 5. Versionner votre bibliothèque de prompts (5 min)

Complétez [`bibliotheque-prompts.md`](ressources/bibliotheque-prompts.md) avec vos cinq prompts de référence, testés sur MiniBank :

1. **Expliquer un code inconnu** : lab 1.1 ;
2. **Planifier une modification** : labs 1.3 et 1.4 ;
3. **Écrire un test qui échoue** : issue 1 ;
4. **Relire un diff** : étapes 2 et 3 ;
5. **Rédiger une description de PR** : étapes 2 et 3.

Copiez-la dans le dépôt sous `docs/prompts.md`, puis committez et poussez directement sur `main` :

```bash
git add docs/prompts.md
git commit -m "docs: bibliothèque de prompts"
git push
```

C'est un document personnel, sans revue. À partir du module 2, ces prompts deviennent des commandes d'équipe.

## Pour aller plus loin

Sur la PR de l'issue 2, demandez une revue à Copilot : **Reviewers** > **Copilot**. Comparez ses commentaires avec la relecture du diff faite à l'étape 3.

## Correction

[`correction/`](correction/README.md) contient une solution des issues 1 et 2, une bibliothèque de prompts, et les commandes pour rattraper ce lab si vous êtes bloqué. Pendant le lab, gardez ce dossier hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Livrable

- Le dépôt `<organisation>/minibank-<login>`, avec ses labels et les issues 1 à 11.
- Deux pull requests fusionnées, chacune liée à son issue.
- Un test de non-régression pour l'issue 1.
- La grille de comparaison remplie.
- `docs/prompts.md`, versionné.

Les critères de validation sont dans [`validation.md`](validation.md).
