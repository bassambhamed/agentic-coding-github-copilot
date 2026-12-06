# Lab 2.1 — Mémoire projet

**45 min · échelon 2 : instructions · cas d'usage : conventions d'équipe · travail individuel**

## Contexte

Au module 1, vous avez redit à chaque session les mêmes décisions : `decimal` pour les montants, xUnit v3, gestion centralisée des paquets, structure des descriptions de PR. Copilot ne les retient pas d'une session à l'autre.

Dans ce lab, vous les écrivez une fois pour toutes, dans des fichiers d'instructions versionnés dans le dépôt :

- des instructions générales, lues à chaque demande ;
- des instructions par chemin, pour les tests et pour le frontend.

Vous vérifiez ensuite qu'elles sont chargées et appliquées dans VS Code et dans Copilot CLI.

## Objectifs

À la fin du lab, vous savez :

- faire produire un premier jet d'instructions par `/init`, puis le corriger ;
- décider de ce qui a sa place dans les instructions, et de ce qui n'y a pas sa place ;
- cibler des instructions par chemin avec `applyTo` ;
- vérifier, sur chaque surface, quelles instructions sont chargées ;
- éprouver des instructions par des questions dont vous connaissez la réponse.

## Avant de commencer

- **Dépôt à jour.** Le lab 1.4 est terminé. À la racine de MiniBank :

  ```bash
  git switch main
  git pull
  git status --short
  ```

  La dernière commande n'affiche rien.
- **En retard ?** Si le lab 1.4 n'est pas terminé, appliquez sa [correction](../../../module-1-piloter-copilot/lab/lab-1.4-issue-github-pull-request/correction/README.md), section « Rattraper ce lab ».
- **Ressources.** Copiez [`ressources/fiche-lab-2.1.md`](ressources/fiche-lab-2.1.md) **hors** du dossier MiniBank. Gardez [`ressources/conventions-equipe.md`](ressources/conventions-equipe.md) ouvert : ce sont les décisions de l'équipe MiniBank, que vous allez transcrire.
- **Branche de travail.**

  ```bash
  git switch -c docs/instructions-copilot
  ```

> **Règle du lab.** Les instructions sont du code : chaque ligne doit être vraie, utile à chaque demande et vérifiable. Une ligne que Copilot peut retrouver en lisant le dépôt, comme la liste des projets, n'a rien à y faire.

## Étapes

### 1. Un premier jet avec `/init`, dans Copilot CLI (8 min)

1. Lancez `copilot` à la racine de MiniBank, puis tapez `/init`. Lisez chaque commande et chaque écriture de fichier avant de l'approuver.
2. Ouvrez le fichier produit, `.github/copilot-instructions.md`, dans VS Code.
3. Comparez-le à [`conventions-equipe.md`](ressources/conventions-equipe.md), et notez dans la fiche, partie 1 :
   - ce qui est juste et utile ;
   - ce qui est faux, comme une commande qui ne fonctionne pas dans MiniBank ;
   - ce qui est inutile, parce que Copilot le retrouve en lisant le dépôt ;
   - ce qui manque.

Quittez Copilot CLI (`/exit`).

### 2. Corriger à la main (12 min)

Réécrivez `.github/copilot-instructions.md` **vous-même**, dans l'éditeur, sans demander à Copilot :

- gardez ce qui est juste ;
- supprimez ce qui est faux ou inutile ;
- ajoutez les décisions des sections **Commandes**, **Code**, **Paquets** et **Livraison** de `conventions-equipe.md`.

Quelques règles d'écriture :

- **Des phrases courtes, à l'impératif ou en décision**, par exemple « Montants : `decimal`, jamais `double` ni `float` ».
- **Les commandes exactes**, telles qu'on les tape.
- **Une cinquantaine de lignes au plus.** Ce fichier est envoyé avec chaque demande : chaque ligne coûte du contexte.

Vérifiez enfin que chaque commande du fichier fonctionne, en la lançant dans un terminal. Pour `dotnet run`, arrêtez MiniBank dès que le Gateway répond.

### 3. Des instructions par chemin (8 min)

Créez deux fichiers dans `.github/instructions/`, avec les sections **Tests** et **Frontend** de `conventions-equipe.md`.

1. **`tests.instructions.md`**, pour tout ce qui est sous `tests/`. Son en-tête :

   ```markdown
   ---
   applyTo: "tests/**"
   ---
   ```

2. **`web.instructions.md`**, pour le frontend, avec `applyTo: "src/MiniBank.Web*/**"`.

Une décision qui vaut pour tout le dépôt reste dans `copilot-instructions.md` ; ne la recopiez pas dans ces fichiers.

### 4. Vérifier ce qui est chargé (7 min)

Chaque surface lit les instructions au démarrage d'une session : ouvrez des sessions **neuves**.

- **Copilot CLI.**
  1. Lancez `copilot`, puis tapez `/instructions`. Les trois fichiers doivent apparaître.
  2. Notez dans la fiche, partie 2, ce que la commande affiche.
- **VS Code.**
  1. Lancez la commande **Chat: Open Customizations** depuis la palette. Les instructions du dépôt apparaissent dans la liste.
  2. Ouvrez une nouvelle session de chat, agent **Ask**, et envoyez une question simple sur MiniBank.
  3. Dépliez les **références** de la réponse : `copilot-instructions.md` doit y figurer.
  4. Ouvrez un fichier de tests de `tests/MiniBank.Transfers.Tests`, écrit à l'issue 1, et posez une question sur ce fichier. Les références doivent alors inclure `tests.instructions.md`.

### 5. Questions de contrôle, sur les deux surfaces (7 min)

Dans une session neuve de chaque surface, posez ces trois questions, sans joindre aucun fichier :

```text
Quel type utiliser pour un montant dans MiniBank, et pourquoi ?
```

```text
Quelle commande lance tous les tests de la solution ?
```

```text
J'ajoute un test d'API dans tests/. Comment le nommer, et que doit-il vérifier ?
```

- **Dans VS Code**, posez la troisième question avec un fichier de `tests/` ouvert dans l'éditeur.
- **Dans Copilot CLI**, mentionnez le fichier avec `@`.

Reportez les réponses dans la fiche, partie 3. Une réponse est juste quand elle applique la décision de l'équipe, pas quand elle est plausible. En cas d'écart, corrigez le fichier concerné, ouvrez une session neuve et reposez la question.

### 6. Livrer par une pull request (3 min)

Faites committer, pousser et ouvrir la PR par Copilot, avec votre prompt de description de PR du lab 1.4 (`docs/prompts.md`). Relisez la PR sur GitHub, puis fusionnez-la avec **Squash and merge**.

Revenez sur `main` à jour :

```bash
git switch main
git pull
```

## Pour aller plus loin

Les instructions personnelles s'ajoutent à celles du dépôt.

1. Créez `~/.copilot/copilot-instructions.md` avec une seule ligne : « Termine chaque réponse par la liste des fichiers que tu as lus. »
2. Ouvrez une session neuve dans VS Code et une dans Copilot CLI, et observez l'effet.
3. Supprimez le fichier ensuite : une préférence personnelle ne doit pas changer le comportement que vos collègues attendent du dépôt.

## Correction

[`correction/`](correction/README.md) contient une version des trois fichiers d'instructions, et les commandes pour rattraper ce lab si vous êtes bloqué. Pendant le lab, gardez ce dossier hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Livrable

- `.github/copilot-instructions.md`, corrigé à la main.
- `.github/instructions/tests.instructions.md` et `.github/instructions/web.instructions.md`.
- Une PR fusionnée sur `main`.
- La fiche du lab, remplie.

Les critères de validation sont dans [`validation.md`](validation.md).
