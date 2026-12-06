# Lab 1.3 — Mode agent : comprendre MiniBank

**45 min · échelon 1 : commandes natives · cas d'usage : dépôt inconnu, premier contact avec l'observabilité · travail individuel**

## Contexte

Aux labs 1.1 et 1.2, Copilot répondait à vos questions. Ici, vous le laissez agir : il explore le dépôt, lance des commandes et écrit un fichier. Trois règles encadrent ce travail :

- un plan validé avant toute modification ;
- chaque commande lue avant d'être approuvée ;
- un retour arrière toujours possible.

## Objectifs

À la fin du lab, vous savez :

- faire produire un plan avec `/plan`, le corriger, puis le faire exécuter ;
- approuver ou refuser les commandes de l'agent en connaissance de cause ;
- suivre une requête de bout en bout dans le tableau de bord Aspire : trace distribuée et logs structurés ;
- relire et corriger un document produit par l'agent ;
- garder ou annuler ses modifications, et restaurer un point de contrôle.

## Avant de commencer

- Les labs 1.1 et 1.2 sont terminés. MiniBank est un dépôt Git et `git status --short` n'affiche rien.
- **En retard ?** Si le lab 1.2 n'est pas terminé, appliquez sa [correction](../lab-1.2-prise-en-main-copilot-cli/correction/README.md), section « Rattraper ce lab ».
- VS Code est ouvert à la racine de MiniBank.
- Dans la zone de saisie du chat, le sélecteur de permissions est sur **Manuel** : chaque action sensible attend votre accord.
- Aucune autre instance de MiniBank ne tourne : les ports 5080 et 15080 sont libres.
- Copiez [`ressources/fiche-lab-1.3.md`](ressources/fiche-lab-1.3.md) **hors** du dossier MiniBank.

## Étapes

### 1. Faire produire un plan, puis le corriger (10 min)

Ouvrez une nouvelle session de chat, agent **Agent**, et envoyez :

```text
/plan Cartographie MiniBank pour un nouvel arrivant : les services, leurs dépendances,
le chemin d'un virement entre deux devises et le stockage des données.
Appuie-toi sur le code et sur l'application lancée en local.
Le livrable est un fichier docs/architecture.md, avec un schéma Mermaid.
Ne modifie aucun autre fichier.
```

L'agent explore le dépôt en lecture seule, puis propose un plan. Relisez-le avec ces questions :

- Quels fichiers va-t-il lire, quelles commandes va-t-il lancer ?
- Le plan couvre-t-il les quatre services, le frontend, l'AppHost et le stockage ?
- Le plan prévoit-il de vérifier ce qu'il écrit, dans le code ou sur l'application lancée ?

Demandez **au moins une correction** : un point manquant, une étape à préciser ou une commande inutile. Ne validez qu'ensuite. Notez vos corrections dans la fiche.

### 2. Faire exécuter le plan (8 min)

Lancez l'exécution du plan validé avec **Implement Plan**. L'agent va lire des fichiers, démarrer MiniBank, puis écrire `docs/architecture.md`.

- **Lisez chaque commande avant de l'approuver**, arguments compris. Le démarrage attendu est :

  ```bash
  dotnet run --project src/MiniBank.AppHost
  ```

- **Refusez toute commande inutile pour la cartographie** avec **Skip**, puis dites à l'agent quoi faire autrement.
- **Un démarrage qui ne se termine pas est normal.** Cette commande tourne tant que l'application tourne. Si l'agent reste bloqué à attendre sa fin, arrêtez la demande, lancez la commande vous-même dans un terminal, puis dites à l'agent que l'application tourne. Notez-le dans la fiche.

Relevez dans la fiche les commandes approuvées et les commandes refusées.

### 3. Suivre un virement dans le tableau de bord Aspire (12 min)

1. **Se connecter.** Ouvrez le lien de connexion `http://localhost:15080/login?t=…` affiché dans la sortie du démarrage. Dans **Resources**, les cinq ressources (`accounts`, `fxrates`, `gateway`, `transfers`, `web-legacy`) doivent être à l'état **Running**.
2. **Émettre un virement entre deux devises.** Sur http://localhost:5080, ouvrez **Nouveau virement** et saisissez :
   - compte source : `ACC-0002`, en EUR ;
   - compte cible : `ACC-0018`, en GBP ;
   - montant : `300` ;
   - référence : `Lab 1.3`.

   Vous pouvez aussi passer par l'API :

   ```bash
   curl -s -X POST http://localhost:5080/api/transfers \
     -H 'Content-Type: application/json' \
     -d '{"sourceAccountId":"ACC-0002","targetAccountId":"ACC-0018","amount":300,"reference":"Lab 1.3"}'
   ```

3. **Trouver la trace.** Dans **Traces**, retrouvez la trace du `POST /api/transfers`, puis ouvrez-la. Suivez les étapes, du Gateway jusqu'à Transfers, puis aux appels de Transfers vers Accounts et FxRates. Pour chaque étape, notez dans la fiche :
   - le service ;
   - l'opération ;
   - la durée.

   **Faites une capture d'écran de la trace** : elle fait partie du livrable.
4. **Lire les logs structurés.** Dans **Structured logs**, filtrez sur `transfers` et retrouvez la ligne qui enregistre votre virement. Ouvrez-la et relevez ses propriétés : identifiant, montant, devise, frais. Depuis cette ligne, revenez à la trace.

Comparez les frais affichés avec la règle de frais lue au lab 1.1.

### 4. Relire, corriger et committer `docs/architecture.md` (8 min)

1. Ouvrez `docs/architecture.md` et relisez-le avec la grille de la fiche. Comme au lab 1.1, **vérifiez chaque affirmation dans le code** : un nom de service, un port, un appel entre services, le comportement des données au redémarrage.
2. Corrigez les erreurs, vous-même ou en donnant à l'agent une consigne précise : quelle phrase, quelle correction, quelle source.
3. Dans un terminal, `git status --short` ne doit montrer que `docs/architecture.md`. Si l'agent a modifié un autre fichier, annulez cette modification : **Undo** dans le chat, ou `git restore <fichier>`.
4. Committez le fichier, vous-même ou par l'agent après avoir lu sa commande :

   ```bash
   git add docs/architecture.md
   git commit -m "docs: architecture de MiniBank"
   ```

### 5. Une modification hasardeuse, puis le point de contrôle (7 min)

1. Dans la même session, agent **Agent**, envoyez :

   ```text
   Traduis en français le nom de toutes les méthodes publiques du projet
   MiniBank.Transfers et mets à jour tous leurs appels.
   ```

   **Refusez toute commande pendant cette demande** : un point de contrôle restaure les fichiers, pas les effets d'une commande.
2. Observez le résultat :
   - le nombre de fichiers touchés ;
   - la taille du diff ;
   - ce que vous auriez dû relire.

   **Gardez** une modification et **annulez** une autre, pour voir les deux gestes.
3. Survolez la demande dans le chat et choisissez **Restore Checkpoint** : les fichiers reviennent à leur état d'avant cette demande.
4. Vérifiez dans un terminal :

   ```bash
   git status --short          # n'affiche rien
   dotnet build MiniBank.slnx  # la compilation réussit
   ```

   Si un fichier reste modifié, le filet de sécurité est Git : `git restore .`.
5. Arrêtez MiniBank : **Ctrl+C** dans le terminal où il tourne.

## Pour aller plus loin

Dans le tableau de bord, ouvrez **Metrics**, ressource `transfers`, et retrouvez les compteurs de virements émis. Émettez un virement refusé, par exemple un montant de `0`. Quelle métrique change ?

## Correction

[`correction/`](correction/README.md) contient une version de `docs/architecture.md`, le corrigé de l'étape 3, et les commandes pour rattraper ce lab si vous êtes bloqué. Pendant le lab, gardez ce dossier hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Livrable

- `docs/architecture.md`, relu, corrigé et commité.
- La capture d'écran de la trace du virement.
- La fiche `fiche-lab-1.3.md` remplie.

Les critères de validation sont dans [`validation.md`](validation.md).
