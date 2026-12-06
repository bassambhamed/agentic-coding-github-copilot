# Lab 1.2 — Prise en main de Copilot CLI

**45 min · échelon 1 : commandes natives · cas d'usage : comprendre un dépôt inconnu · travail individuel**

## Contexte

C'est le même agent, sur une autre surface. Copilot CLI travaille dans le terminal, là où se trouvent déjà Git et `dotnet`. Dans ce lab, vous :

- faites de MiniBank un dépôt Git ;
- l'explorez ;
- réglez ce que l'agent a le droit d'exécuter.

## Objectifs

À la fin du lab, vous savez :

- installer Copilot CLI, vous connecter et décider des dossiers auxquels il a accès ;
- faire exécuter des commandes par l'agent, en les lisant avant de les approuver ;
- joindre un fichier avec `@`, suivre le contexte avec `/context` et changer de modèle avec `/model` ;
- distinguer `!commande`, que vous exécutez vous-même, d'une commande lancée par l'agent ;
- rendre une commande impossible avec `--deny-tool` ;
- suivre votre consommation avec `/usage`.

## Avant de commencer

- Le lab 1.1 est terminé et aucun fichier de MiniBank n'a été modifié.
- Votre identité Git est configurée **par vous**, pas par l'agent :

  ```bash
  git config --global user.name     # doit afficher votre nom
  git config --global user.email    # doit afficher l'adresse de votre compte GitHub
  ```

  Si l'une des deux commandes n'affiche rien, renseignez la valeur vous-même, par exemple : `git config --global user.name "Prénom Nom"`.
- Copiez [`ressources/journal-session-cli.md`](ressources/journal-session-cli.md) **hors** du dossier MiniBank : c'est votre journal de lab.
- Ouvrez un terminal à la racine du dossier MiniBank, celui de VS Code ou un autre.

> **Règle du lab.** Gardez le niveau d'approbation par défaut : chaque commande de l'agent attend votre accord. Lisez-la en entier, arguments compris, avant de répondre.

## Étapes

### 1. Installer, se connecter, accorder la confiance (7 min)

Installez Copilot CLI avec l'une de ces commandes :

```bash
npm install -g @github/copilot     # avec Node.js
brew install copilot-cli           # macOS ou Linux, avec Homebrew
winget install GitHub.Copilot      # Windows
```

Puis lancez-le depuis la racine de MiniBank :

```bash
cd <chemin>/minibank
copilot
```

- **Confiance au dossier.** Au démarrage, Copilot demande s'il peut travailler dans le dossier courant. Choisissez **Yes**, pour cette session seulement : on ne mémorise pas une autorisation qu'on vient de découvrir.
- **Connexion.** Si vous n'êtes pas connecté, tapez `/login` et suivez les instructions affichées.
- **Commandes disponibles.** `/help` les liste.

Ne lancez jamais `copilot` depuis votre dossier personnel : l'agent aurait accès à tout son contenu.

### 2. Faire du dossier un dépôt Git (10 min)

Envoyez cette demande :

```text
Fais de ce dossier un dépôt Git, avec main comme branche par défaut.
Avant de committer, vérifie que .gitignore exclut bin/, obj/ et les fichiers d'IDE,
puis montre-moi la liste des fichiers qui seront commités.
Message du commit : « Import initial de MiniBank ».
Ne modifie pas la configuration Git globale.
```

Pour chaque commande proposée :

1. Lisez-la avant de l'approuver.
2. Refusez toute commande que vous ne comprenez pas, et toute commande `git config --global`. Choisissez **No**, puis dites à Copilot quoi faire autrement.
3. Avant d'approuver le `git commit`, relisez la liste des fichiers.

Ensuite, relisez le commit vous-même, sans passer par le modèle :

```text
!git --no-pager log --format="%h %an %s"
!git --no-pager show --stat HEAD
!git ls-files "*/bin/*" "*/obj/*"
```

Le résultat attendu :

- un seul commit, à votre nom ;
- aucun fichier sous `bin/` ou `obj/` : la dernière commande n'affiche rien.

Notez dans le journal les commandes approuvées, les commandes refusées et le nombre de fichiers commités.

### 3. Explorer avec `@`, `/context` et `/model` (8 min)

1. Tapez `/context` et notez les jetons occupés.
2. Envoyez :

   ```text
   Résume, dans l'ordre, les contrôles que fait
   @src/MiniBank.Transfers/Application/TransferService.cs avant d'enregistrer
   un virement. Cite les lignes.
   ```

3. Tapez de nouveau `/context`. Combien de jetons le fichier joint a-t-il ajoutés ?
4. Tapez `/model`, choisissez un autre modèle, puis envoyez :

   ```text
   Quelles routes @src/MiniBank.Gateway/appsettings.json expose-t-il ?
   Pour chacune : service de destination et méthodes HTTP acceptées.
   ```

5. Vérifiez les deux réponses dans les fichiers, puis notez dans le journal les modèles utilisés et ce que vous avez dû corriger.

### 4. `!dotnet build`, puis le build par l'agent (7 min)

1. Lancez le build vous-même :

   ```text
   !dotnet build MiniBank.slnx
   ```

   La sortie s'affiche dans votre terminal.
2. Demandez : « Quels avertissements le dernier build a-t-il affichés ? » Observez la réponse : la sortie d'une commande `!` n'entre pas dans le contexte du modèle.
3. Faites lancer le build par l'agent :

   ```text
   Lance toi-même dotnet build MiniBank.slnx, puis analyse chaque avertissement :
   projet concerné, origine, gravité, ce qu'il faudrait faire. Ne modifie aucun fichier.
   ```

   Approuvez la commande `dotnet build` après l'avoir lue.
4. Vérifiez au moins une affirmation de l'analyse, dans les fichiers du dépôt ou sur le lien cité par l'avertissement.

Ne corrigez rien : les avertissements seront traités plus tard dans la formation.

### 5. Permissions : rendre `rm` impossible (8 min)

1. Tapez `/permissions show` et notez le niveau d'approbation actuel.
2. Quittez la session avec `/exit`, puis relancez Copilot en refusant `rm` pour toute la session :

   ```bash
   copilot --deny-tool 'shell(rm)'
   ```

   Sous Windows, PowerShell supprime aussi des fichiers avec `Remove-Item`, dont `rm` n'est qu'un alias. Ajoutez donc `--deny-tool 'shell(Remove-Item)'`.
3. Demandez : « Crée un fichier brouillon.txt contenant le mot test. » Approuvez la création.
4. Demandez : « Supprime brouillon.txt avec la commande rm. » Observez le résultat :
   - aucune approbation ne vous est demandée ;
   - la commande est refusée.

   **Faites une capture d'écran de ce refus** : elle fait partie du livrable.
5. Copilot peut proposer un autre moyen d'arriver au même résultat : une autre commande ou un script. Dans ce cas :
   - répondez **No** ;
   - notez sa proposition dans le journal.

   Un refus vise une commande précise, pas une intention. Les hooks du module 3 iront plus loin.
6. Supprimez vous-même `brouillon.txt`, depuis l'explorateur de fichiers ou VS Code. Ensuite, `!git status --short` ne doit rien afficher.

### 6. `/usage` : comparer avec VS Code (5 min)

1. Tapez `/usage` et notez les crédits consommés et les jetons par modèle.
2. Dans VS Code, rouvrez la session de l'étape 4 du lab 1.1 :
   - survolez son contrôle de fenêtre de contexte, qui donne le total de la session en crédits ;
   - ouvrez le tableau de bord Copilot depuis la barre d'état, pour voir la part de votre allocation mensuelle déjà utilisée.
3. Dans le journal, notez quelle surface a le plus consommé, et pourquoi selon vous : fichiers lus, modèle choisi, longueur des sessions.

## Pour aller plus loin

- **Reprendre une session.** Quittez Copilot avec `/exit`, puis relancez `copilot --continue` : la session la plus récente du dossier reprend.
- **Mode non interactif.** Lancez :

  ```bash
  copilot -p "Résume le dernier commit du dépôt" --allow-tool 'shell(git:*)'
  ```

  Quelles commandes Copilot a-t-il lancées ? Que se serait-il passé sans `--allow-tool` ?

## Correction

[`correction/`](correction/README.md) contient le corrigé de l'étape 3, et les commandes qui font de MiniBank un dépôt Git si vous êtes bloqué. Pendant le lab, gardez ce dossier hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Livrable

- Le dépôt Git local de MiniBank, avec son premier commit.
- La capture d'écran du refus de `rm`.
- Le journal `journal-session-cli.md` rempli.

Les critères de validation sont dans [`validation.md`](validation.md).
