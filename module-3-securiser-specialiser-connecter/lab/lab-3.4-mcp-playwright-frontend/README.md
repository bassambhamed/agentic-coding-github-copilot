# Lab 3.4 — MCP Playwright : modernisation du frontend

**1 h 10 · échelon 7 : MCP · cas d'usage : modernisation frontend, Docker · travail individuel**

## Contexte

Le frontend de MiniBank est en AngularJS 1.8, qui n'est plus maintenu. L'issue 9 demande de migrer deux écrans, « Compte » et « Nouveau virement », vers Angular récent, sans perdre de comportement.

Une migration sans régression commence par mesurer l'existant. Vous faites d'abord inventorier l'ancien écran, puis vous capturez son comportement par des tests Playwright de parité, verts sur l'ancien frontend avant toute ligne du nouveau. Vous migrez ensuite. Les mêmes tests jugent le nouvel écran. L'agent vérifie enfin le parcours dans un vrai navigateur, par le serveur MCP Playwright, et relit l'accessibilité. Le lab se termine par l'image de conteneur du nouveau frontend.

## Objectifs

À la fin du lab, vous savez :

- faire inventorier un écran existant avant de le réécrire ;
- écrire une suite de tests lancée à l'identique sur l'ancien et sur le nouveau frontend ;
- trancher quand un test échoue sur l'ancien : test faux, ou défaut à ne pas reproduire ;
- brancher le serveur MCP Playwright, limité à ses outils et aux origines de MiniBank ;
- faire vérifier par l'agent les états chargement, erreur et vide d'un écran ;
- construire une image de frontend servie par un nginx non privilégié.

## Avant de commencer

- **Dépôt à jour.** Le lab 3.3 est terminé : l'issue 8 est fermée. Sur `main` à jour, `git status --short` n'affiche rien.
- **En retard ?** Si le lab 3.3 n'est pas terminé, appliquez sa [correction](../lab-3.3-mcp-postgresql/correction/README.md), section « Rattraper ce lab ».
- **Outils.** Node.js 24 (`node --version`), Docker lancé, Trivy, et Google Chrome : le serveur MCP Playwright l'utilise par défaut. Avec Microsoft Edge seulement, ajoutez `"--browser", "msedge"` à ses arguments à l'étape 4.
- **Images.** Téléchargez-les pendant la lecture du README :

  ```bash
  docker pull node:24-alpine
  docker pull nginxinc/nginx-unprivileged:1.31-alpine
  ```

- **L'application tourne**, dans un terminal à part : `dotnet run --project src/MiniBank.AppHost`. L'ancien frontend est servi par la gateway, sur http://localhost:5080.
- **Ressources.** Copiez **hors** du dossier MiniBank [`ressources/fiche-lab-3.4.md`](ressources/fiche-lab-3.4.md).
- **Branche de travail.**

  ```bash
  git switch -c feat/9-frontend-angular
  ```

> **Règle du lab.** Un test de parité décrit ce que l'écran doit faire, pas ce que l'ancien code fait. Il se lance sur l'ancien avant la migration : un test qui n'y a jamais tourné ne prouve aucune parité.

## Les choix imposés

| Sujet | Choix | Raison |
|---|---|---|
| Dossier | `src/MiniBank.Web`, à côté de `src/MiniBank.Web.Legacy`, qui reste en service | Les écrans sont migrés un par un |
| Angular | 22.3, composants standalone, signals, formulaires réactifs typés, sans zone.js, sans rendu serveur | Critère de l'issue |
| Routes | `/accounts/:accountId` et `/transfer` ; le reste redirige vers `/transfer` | Les mêmes écrans que l'ancien, sans `#!` |
| API | Chemins relatifs `/api/...`, relayés vers la gateway (http://localhost:5080) par `proxy.conf.json` en développement | Pas d'adresse de serveur dans le code |
| Textes | Titres, en-têtes de colonnes, textes d'aide et messages de l'ancien écran, en français, chaque montant avec sa devise | Les tests de parité trouvent les éléments par leur rôle, leur libellé ou leur texte |
| Tests de parité | `tests/MiniBank.Web.Parity`, `@playwright/test` 1.65.2 ; projets `ancien` (http://localhost:5080) et `nouveau` (http://localhost:4200) | Une seule suite, deux cibles |
| Accessibilité | WCAG 2.2 AA ; audit automatique par `@axe-core/playwright` 4.14.1 sur le nouveau frontend | Critère de l'issue |
| Image | Dockerfile multi-étapes : `node:24-alpine` pour construire, `nginxinc/nginx-unprivileged:1.31-alpine` pour servir, port 8080 ; adresse de l'API par la variable `MINIBANK_API_URL` | Utilisateur non root, aucun port privilégié |
| Git | `node_modules/`, `dist/`, `.angular/`, `test-results/`, `playwright-report/` et `.playwright-mcp/` ignorés | Rien de généré dans le dépôt |

## Étapes

### 1. Inventorier l'ancien écran (8 min)

Sur GitHub, lisez l'issue 9. Dans `copilot`, choisissez `planificateur` avec `/agent` : il ne peut rien modifier. Demandez :

```text
Inventorie les écrans « Compte » et « Nouveau virement » de src/MiniBank.Web.Legacy : routes, appels d'API et leurs paramètres, textes affichés (titres, en-têtes, textes d'aide, messages), règles d'affichage (formats, pagination, cas vide, erreurs). Rends un tableau par écran.
```

Vérifiez l'inventaire en ouvrant les deux écrans dans votre navigateur (http://localhost:5080/#!/accounts/ACC-0002 et http://localhost:5080/#!/transfer). Reportez-le dans la fiche, partie 1, en corrigeant ce que l'agent a manqué.

### 2. Les tests de parité, sur l'ancien d'abord (15 min)

1. Revenez à l'agent par défaut avec `/agent`, collez l'inventaire et faites créer `tests/MiniBank.Web.Parity` : un projet Playwright avec les projets `ancien` et `nouveau` du tableau des choix. Une fonction de route traduit `/accounts/ACC-0002` en `/#!/accounts/ACC-0002` pour l'ancien.
2. Faites écrire, au minimum, un test par comportement de la fiche, partie 2 : compte et solde, fin du relevé, pagination, compte sans virement, virement accepté, virement refusé, et le dernier critère de l'issue : une référence contenant une balise s'affiche telle quelle. Les sélecteurs passent par le rôle, le libellé ou le texte d'aide, jamais par une classe CSS.
3. Installez et lancez sur l'ancien frontend seulement :

   ```bash
   cd tests/MiniBank.Web.Parity
   npm install
   npx playwright install chromium
   npx playwright test --project=ancien
   cd ../..
   ```

4. Pour chaque test rouge, tranchez avec la fiche, partie 2 : le test est-il faux, ou l'ancien écran a-t-il un défaut ? Un test faux se corrige. Un défaut de l'ancien ne se reproduit pas : le test se marque `test.fail()` sur le projet `ancien`, avec la raison, et reste exigé sur le nouveau.

### 3. Migrer les deux écrans (20 min)

1. Créez l'espace de travail Angular :

   ```bash
   cd src
   npx -y @angular/cli@22.3.0 new minibank-web --directory MiniBank.Web --routing --style=css --ssr=false --zoneless --skip-git --skip-tests --ai-config=none --package-manager=npm --prefix=mb --interactive=false
   cd ..
   ```

   `--ai-config=none` empêche `ng new` d'écrire ses propres consignes pour un assistant : celles du dépôt suffisent.
2. Avec l'agent par défaut, faites migrer les deux écrans en respectant les choix imposés et la fiche, partie 1. Chaque écran affiche un état de chargement, un état d'erreur, et un état vide quand il n'y a rien à montrer.
3. Lancez toute la suite : Playwright démarre le nouveau frontend s'il ne tourne pas.

   ```bash
   cd tests/MiniBank.Web.Parity && npx playwright test; cd ../..
   ```

   Attendu : tout est vert sur `nouveau`, et sur `ancien` les seuls échecs sont ceux marqués `test.fail()`. Faites corriger l'écran, jamais le test, tant que ce n'est pas le cas. Reportez le résultat dans la fiche, partie 2.

### 4. Vérifier dans le navigateur, par MCP (10 min)

1. **Déclarer le serveur.** Dans `.mcp.json`, ajoutez à `mcpServers` :

   ```json
   "playwright": {
     "type": "stdio",
     "command": "npx",
     "args": ["-y", "@playwright/mcp@0.0.86", "--isolated", "--allowed-origins", "http://localhost:4200;http://localhost:5080"],
     "tools": [
       "browser_navigate", "browser_navigate_back", "browser_snapshot", "browser_click", "browser_type",
       "browser_fill_form", "browser_press_key", "browser_select_option", "browser_hover", "browser_wait_for",
       "browser_find", "browser_take_screenshot", "browser_console_messages", "browser_network_requests",
       "browser_resize", "browser_tabs", "browser_close"
     ]
   }
   ```

   `--isolated` démarre un profil de navigateur vierge, sans vos cookies ni vos sessions. `--allowed-origins` limite les pages chargées aux deux frontends de MiniBank. La liste `tools` laisse de côté les outils qui exécutent du code dans la page ou envoient des fichiers.
2. **Lancer le nouveau frontend** dans un terminal à part : `cd src/MiniBank.Web && npm start`.
3. **Faire vérifier.** Relancez `copilot`, vérifiez `/mcp`, puis :

   ```text
   Avec le serveur MCP playwright, ouvre http://localhost:4200/accounts/ACC-0002 et décris ce que l'écran affiche, d'après l'arbre d'accessibilité. Fais de même pour ACC-9999, puis pour ACC-0049. Remplis ensuite le formulaire de http://localhost:4200/transfer : 10 EUR de ACC-0005 vers ACC-0006, et décris le résultat.
   ```

4. **L'erreur du serveur.** Dans le tableau de bord Aspire (http://localhost:15080), arrêtez la ressource `accounts`, demandez à l'agent de recharger l'écran du compte, puis redémarrez `accounts`.

Pour chaque état, notez dans la fiche, partie 3, ce que l'agent a vu, et si un utilisateur de lecteur d'écran en serait informé.

### 5. La relecture d'accessibilité (9 min)

1. Dans `copilot`, choisissez `a11y-reviewer` et faites-lui relire les gabarits, les composants et les styles de `src/MiniBank.Web`. Reportez ses lignes « bloquant » et « à corriger » dans la fiche, partie 4.
2. Avec l'agent par défaut, faites traiter ces lignes, puis ajouter à la suite de parité un audit axe des trois écrans (compte, compte sans virement, nouveau virement) sur le projet `nouveau`, et un test qui remplit et envoie le formulaire au clavier seul.
3. Relancez la suite : tout doit rester vert.

### 6. L'image du frontend (6 min)

1. Faites écrire `src/MiniBank.Web/Dockerfile`, `src/MiniBank.Web/.dockerignore` et la configuration nginx selon les choix imposés : `/api/` relayé vers `MINIBANK_API_URL`, toute autre route servie par `index.html`, et une route `/healthz` pour la sonde.
2. Construisez, inspectez et analysez :

   ```bash
   docker build -t minibank/web src/MiniBank.Web
   docker inspect --format '{{.Config.User}} {{.Config.ExposedPorts}}' minibank/web
   trivy image --quiet --scanners vuln --severity HIGH,CRITICAL --exit-code 1 minibank/web && echo "rien de haut ni de critique"
   ```

3. Lancez le conteneur et passez la suite sur l'image :

   ```bash
   docker run -d --name minibank-web -p 8088:8080 -e MINIBANK_API_URL=http://host.docker.internal:5080 minibank/web
   cd tests/MiniBank.Web.Parity && NOUVEAU_URL=http://localhost:8088 npx playwright test --project=nouveau; cd ../..
   docker rm -f minibank-web
   ```

   Sous Linux, ajoutez `--add-host=host.docker.internal:host-gateway` à `docker run`. Reportez les résultats dans la fiche, partie 5.

### 7. Livrer (2 min)

`git status --short` ne doit montrer ni `node_modules`, ni `dist`, ni rapport de test. Lancez `/ship 9` avec l'agent par défaut, suivez la CI, fusionnez, revenez sur `main` à jour, puis remplissez la partie 6 de la fiche.

## Pour aller plus loin

- **La parité en CI.** Que faudrait-il à la CI pour lancer la suite de parité : quels services, quel navigateur, quelle durée ?
- **L'écran suivant.** Faites inventorier l'écran « Clients » de l'ancien frontend et écrivez ses tests de parité, sans le migrer.

## Correction

[`correction/`](correction/README.md) contient le lot de l'issue 9, `.mcp.json` compris, et les commandes pour rattraper ce lab. Pendant le lab, gardez ce dossier hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Livrable

- `src/MiniBank.Web` : les écrans « Compte » et « Nouveau virement » en Angular 22, avec leurs états chargement, erreur et vide.
- `tests/MiniBank.Web.Parity` : la suite de parité, verte sur le nouveau frontend, audit d'accessibilité compris.
- Le serveur `playwright` dans `.mcp.json`, limité à ses outils et aux origines de MiniBank.
- L'image `minibank/web`, non root, sans vulnérabilité haute ni critique.
- La PR de l'issue 9, fusionnée avec une CI verte.
- La fiche du lab, remplie.

Les critères de validation sont dans [`validation.md`](validation.md).
