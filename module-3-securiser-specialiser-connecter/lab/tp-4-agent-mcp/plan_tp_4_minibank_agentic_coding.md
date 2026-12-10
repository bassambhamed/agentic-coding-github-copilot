# TP 4 — Un agent connecté aux outils externes par MCP

**Durée : 2 h 20** · **MiniBank** · **GitHub Copilot : Copilot CLI + VS Code (agent)** · **Issues #8 et #9**

Ce TP regroupe les labs 3.3 (MCP PostgreSQL) et 3.4 (MCP Playwright) du module 3 en un seul déroulé. Il ne contient ni l'image de conteneur du frontend, ni l'issue #7. Il part de la fin du TP 3 : l'issue #6 est clôturée, et les agents, leurs hooks, leurs commandes et leurs skills sont sur `main`.

Le dossier du TP contient trois éléments :

- [`kit-copilot/.github/`](kit-copilot/.github/) : l'agent `verificateur`, les relecteurs `db-reviewer` et `a11y-reviewer`, leur hook, leurs commandes et leurs skills, à recopier dans MiniBank ;
- [`appels/`](appels/) : douze appels d'outils MCP d'exemple, au format que Copilot envoie à un hook. Ce dossier reste **hors** de MiniBank ;
- ce document : d'abord le kit (partie 1), puis les étapes et les prompts qui résolvent les issues #8 et #9 (partie 2).

Le TP gravit l'échelon 7 :

| Échelon | Dans le kit | Mis à l'épreuve sur |
|---|---|---|
| 7. MCP | Trois serveurs déclarés par vous dans `.mcp.json` (`postgres`, `aspire`, `playwright`) ; un agent, `verificateur`, branché sur les trois, avec son hook de lecture seule, son skill préchargé et ses commandes ; deux relecteurs branchés chacun sur un serveur | Issue #8, « Persister les comptes dans PostgreSQL » ; issue #9, « Moderniser les écrans « comptes » et « virement » » |

> **Règle du TP.** Un agent branché sur un outil externe en reçoit les pouvoirs. Ce qui l'empêche d'écrire en base, ce sont les droits du rôle PostgreSQL. Une consigne, la liste `tools`, le mode du serveur ou un hook réduisent le risque, mais seuls les droits du rôle le garantissent.

---

# Partie 1 — Le kit `.github`

## 1.1 Arborescence

```text
kit-copilot/
`-- .github/
    |-- agents/
    |   |-- verificateur.agent.md           agent : observe MiniBank lancé par les trois serveurs MCP
    |   |-- db-reviewer.agent.md            agent : relit la migration, et la compare au schéma réel
    |   `-- a11y-reviewer.agent.md          agent : relit l'accessibilité, dans le code et le navigateur
    |-- hooks/
    |   `-- scripts/
    |       `-- mcp-lecture-seule.sh        hook de verificateur et a11y-reviewer : lecture seule
    `-- skills/
        |-- verifier/
        |   `-- SKILL.md                    commande : /verifier <objet>
        |-- inventorier-ecran/
        |   `-- SKILL.md                    commande : /inventorier-ecran <écran> <adresse>
        |-- verification-minibank/
        |   `-- SKILL.md                    skill préchargé par verificateur : repères et format
        |-- postgres-aspire/                skill outillé : PostgreSQL avec Aspire et EF Core
        |   |-- SKILL.md
        |   |-- modeles/
        |   |   `-- 01-mcp-readonly.sql     le rôle des agents, en lecture seule
        |   `-- scripts/
        |       `-- script-migration.sh     écrit .revue/migration.sql pour db-reviewer
        `-- parite-ecrans/                  skill outillé : tests de parité ancien et nouveau
            |-- SKILL.md
            |-- modeles/
            |   |-- playwright.config.ts
            |   `-- routes.ts
            `-- scripts/
                `-- parite.sh               lance la suite et rend la matrice ancien et nouveau
```

Quatorze fichiers. Le kit s'ajoute à ceux des TP 2 et 3 sans remplacer aucun de leurs fichiers. Le hook réutilise `masquer.jq` et le journal du TP 3.

**Ce que le kit ne contient pas : `.mcp.json`.** Vous l'écrivez vous-même, serveur par serveur, aux étapes 5, 7 et 8. C'est une décision de sécurité, versionnée et relue en PR. L'agent `developpeur` ne peut d'ailleurs pas l'écrire : son hook le refuse depuis le TP 3.

## 1.2 Les trois serveurs MCP

| Serveur | Ce qu'il donne à l'agent | Ce qui le borne |
|---|---|---|
| `postgres` (Postgres MCP Pro 0.3.0, en conteneur) | Le schéma et les données d'`accountsdb` | Le rôle `mcp_readonly`, qui n'a que `SELECT` ; le mode `restricted`, qui refuse toute requête qui n'est pas une lecture ; la liste `tools` |
| `aspire` (`aspire agent mcp`) | L'état des ressources, leurs logs, leurs traces | La liste `tools`, sans `execute_resource_command` ; `ExcludeFromMcp()` sur la ressource `postgres` ; les valeurs des variables d'environnement, masquées |
| `playwright` (`@playwright/mcp` 0.0.86) | Un vrai navigateur : l'arbre d'accessibilité, les clics, la saisie, la console, le réseau | `--isolated` : un profil vierge, sans vos cookies ; `--allowed-origins` : les deux frontends de MiniBank ; la liste `tools`, sans les outils qui exécutent du code dans la page |

`--allowed-origins` n'est pas une frontière de sécurité : c'est une aide. La liste `tools`, et le hook de l'agent, ferment ce qu'elle laisse ouvert.

## 1.3 L'agent `verificateur`

C'est l'agent du TP : un seul spécialiste, branché sur les trois serveurs, qui **observe** MiniBank tel qu'il tourne et rend des preuves.

```markdown
---
name: verificateur
description: Vérifie l'état réel de MiniBank lancé - données de la base, ressources, logs et traces Aspire, écrans dans un navigateur - par les serveurs MCP de l'équipe, sans rien modifier. …
tools:
  - read
  - search
  - postgres/list_schemas
  - postgres/list_objects
  - postgres/get_object_details
  - postgres/execute_sql
  - aspire/list_apphosts
  - aspire/list_resources
  - aspire/list_structured_logs
  - …                                  (27 outils au total)
  - playwright/browser_navigate
  - playwright/browser_snapshot
  - …
skills: ["verification-minibank"]
hooks:
  preToolUse:
    - type: command
      command: bash .github/hooks/scripts/mcp-lecture-seule.sh verificateur
      windows: '& "$env:ProgramFiles\Git\bin\bash.exe" .github/hooks/scripts/mcp-lecture-seule.sh verificateur'
      timeoutSec: 10
---
```

| Élément | Choix | Pourquoi |
|---|---|---|
| Outils | `read`, `search`, et les outils MCP nommés un par un : `<serveur>/<outil>` | Ni `edit`, ni `execute` : il observe. `postgres/*` donnerait aussi les outils d'analyse lourde du serveur ; on nomme ce qu'on permet |
| Un outil absent | Un outil MCP d'un serveur non déclaré est **ignoré sans erreur** | Tant que `.mcp.json` n'existe pas, l'agent n'a que `read` et `search`. Vous le constatez à l'étape 3 |
| Skill préchargé | `verification-minibank` | Les adresses, les valeurs de référence, l'outil à employer pour chaque question et le format du rapport, chargés dès que l'agent est choisi |
| Hook d'agent | `mcp-lecture-seule.sh verificateur` | Ce que la liste `tools` ne peut pas exprimer : **quelle** requête SQL, **quelle** adresse |
| Commandes | `/verifier`, `/inventorier-ecran` | Le déroulé et le format du rapport |

Ses règles, dans le corps du fichier :

- une preuve par affirmation : chaque constat cite le serveur, l'outil, et la requête ou l'adresse employée ; ce qui n'a pas été observé est « non vérifié » ;
- l'attendu d'abord, avec sa source ;
- le schéma avant la requête, une seule requête `SELECT` par appel, avec `LIMIT` ;
- l'arbre d'accessibilité plutôt que la capture d'écran ;
- un serveur qui ne répond pas, on le dit, on ne devine pas ;
- aucun secret demandé, affiché ni recopié.

## 1.4 Les deux relecteurs branchés

Les relecteurs du TP 3 ne lisaient que le dépôt. Ces deux-là lisent aussi le réel, chacun par **un** serveur, avec le minimum d'outils.

| Agent | Outils MCP | Skills | Hook d'agent | Ce que le serveur lui apporte |
|---|---|---|---|---|
| `db-reviewer` | `postgres/list_schemas`, `list_objects`, `get_object_details` ; **pas** `execute_sql` | `postgres-aspire` | — | Il compare la migration au schéma réellement créé : tables, colonnes, index, contraintes. Il ne lit aucune donnée |
| `a11y-reviewer` | `playwright/browser_navigate`, `browser_snapshot`, `browser_press_key`, `browser_wait_for`, `browser_resize`, `browser_take_screenshot`, `browser_close` ; **pas** de clic ni de saisie | — | `mcp-lecture-seule.sh a11y-reviewer` | Il parcourt l'écran au clavier et lit ce qu'un lecteur d'écran annoncera |

Les deux répondent avec la commande `/relire` du TP 3, et marquent, pour chaque ligne, si elle vient du code ou de la base, du code ou du navigateur.

## 1.5 Le hook `mcp-lecture-seule.sh`

Déclaré dans l'en-tête de `verificateur` et de `a11y-reviewer`, avec le nom de l'agent en argument pour le journal. Il s'ajoute au garde-fou de l'équipe.

| Le hook refuse… | Pour l'outil | Raison donnée à l'agent |
|---|---|---|
| une requête qui ne commence pas par `SELECT`, `WITH`, `EXPLAIN`, `SHOW`, `TABLE` ou `VALUES` | `…execute_sql` | Lecture seule |
| plusieurs requêtes dans un appel | idem | Une requête par appel |
| un mot qui modifie ou exécute, n'importe où : `INSERT`, `UPDATE`, `DELETE`, `INTO`, `ANALYZE`, `CREATE`… ; une fonction qui agit sur le serveur (`pg_terminate_backend`, `nextval`, `pg_read_file`…) | idem | Le mot ou la fonction est cité |
| toute commande sur une ressource Aspire | `…execute_resource_command` | L'humain pilote les ressources, dans le tableau de bord |
| une adresse hors des deux frontends de MiniBank | `…browser_navigate` | Seuls http://localhost:4200 et http://localhost:5080 |
| du code exécuté dans la page, un fichier envoyé | `…browser_evaluate`, `…browser_run_code`, `…browser_file_upload` | L'agent observe par l'arbre d'accessibilité |
| toute écriture de fichier, toute commande | `create`, `edit`, `apply_patch`, `bash`, `powershell` | L'agent observe ; il rend la correction à l'humain |

Trois choix de conception :

- **La requête est lue sans ses littéraux ni ses commentaires.** `WHERE label ILIKE '%drop table%'` est une lecture : le mot est dans une chaîne. Le garde-fou de l'équipe, qui cherche des motifs dans le texte brut, la refuse pourtant. Vous le constatez à l'étape 2.
- **Le nom de l'outil est comparé par sa fin.** Copilot CLI nomme un outil MCP `<serveur>-<outil>` (`postgres-execute_sql`). VS Code peut le nommer autrement : le hook reste valable.
- **Il ne garantit rien seul.** Une liste de mots a toujours des trous. Le hook arrête tôt, avec une raison claire, ce que le rôle PostgreSQL refuserait de toute façon.

## 1.6 Les commandes de `verificateur`

| Commande | Ce qu'elle fait | Ce qu'elle ne fait jamais |
|---|---|---|
| `/verifier <objet>` | Dit quels serveurs sont nécessaires, liste les vérifications avec leur attendu et sa source, les fait une à une, rend le tableau du skill `verification-minibank`, puis ce qui reste à l'humain | Modifier quoi que ce soit ; déclarer « conforme » ce qui n'a pas été observé |
| `/inventorier-ecran <écran> <adresse>` | Lit le code de l'écran, l'ouvre dans le navigateur avec ses cas vide et erreur, rend l'inventaire en tableaux (routes, appels d'API, textes, règles d'affichage, états), les écarts entre code et écran, et la liste des comportements à tester | Proposer la nouvelle implémentation |

## 1.7 Les skills outillés

### `postgres-aspire`

- **Se déclenche** sur : passer un service de la mémoire à une base, créer ou relire une migration, donner aux agents un accès en lecture à la base.
- **Préchargé par** : `db-reviewer`. Pour `developpeur`, il se charge par sa description.
- **Apporte** :
  - les choix de l'équipe : port 55432, une base par service, rôle `mcp_readonly` créé à l'initialisation du conteneur, mot de passe généré et gardé dans les user-secrets, `ExcludeFromMcp()`, EF Core en snake_case, migration appliquée au démarrage, seed rejoué sur base vide, montants en `numeric(19,4)`, accès concurrents, tests de bout en bout ;
  - les versions, alignées sur Aspire 13.6.5 et .NET 10 ;
  - ce qui revient à l'humain : `.mcp.json` et la ligne des instructions.
- **Modèle** `modeles/01-mcp-readonly.sql` : le rôle des agents. Il ne donne que `SELECT`, par un droit par défaut posé sur `template1`, avant que la base et ses tables existent.
- **Script** `scripts/script-migration.sh [projet]` : compile le projet, puis écrit dans `.revue/migration.sql` le script SQL idempotent de toutes ses migrations. `db-reviewer`, qui n'exécute rien, le lit. Le script ne touche pas à la base.

### `parite-ecrans`

- **Se déclenche** sur : migrer un écran, écrire ou corriger un test de parité, rendre la matrice ancien et nouveau.
- **Apporte** :
  - la règle : un test décrit ce que l'écran **doit** faire, et passe d'abord sur l'ancien ;
  - la suite : `tests/MiniBank.Web.Parity`, `@playwright/test` 1.65.2, projets `ancien` et `nouveau`, sélecteurs par rôle, libellé ou texte ;
  - la décision devant un test rouge sur l'ancien : test faux, ou défaut de l'ancien marqué `test.fail()` avec sa raison ;
  - l'audit axe du nouveau, en WCAG 2.2 AA, et le test au clavier seul.
- **Modèles** `playwright.config.ts` (une suite, deux projets, le nouveau frontend démarré par Playwright) et `routes.ts` (une route écrite une fois, traduite en `/#!/…` pour l'ancien).
- **Script** `scripts/parite.sh [projet…]` : lance la suite et rend la matrice. Chaque test est sur une ligne, avec son résultat sur l'ancien et sur le nouveau : `vert`, `échec attendu`, `ROUGE`, `PASSE malgré test.fail()`, `instable`. Code 0 sans résultat inattendu.

## 1.8 Copier le kit dans MiniBank, en mode fusion

À la racine de MiniBank :

```bash
TP4="<chemin du dépôt pédagogique>/module-3-securiser-specialiser-connecter/lab/tp-4-agent-mcp"
cp -R "$TP4/kit-copilot/." .
```

Ne copiez pas le dossier `appels/`. Par l'explorateur de fichiers, suivez l'option B du TP 2 (section 1.7) : jamais « Remplacer » sur un dossier `.github` existant.

**Contrôle de la copie :**

```bash
git status --short              # uniquement des ?? sous .github/
copilot skill list              # 16 skills du projet : 6 du TP 2, 5 du TP 3, 5 du kit
```

---

# Partie 2 — Les étapes, avec les prompts

## 2.1 Préparation

### Point de départ : l'issue #6 est clôturée

- Le TP 3 est terminé : `.github/` contient les agents `planificateur`, `developpeur`, `security-reviewer` et `test-reviewer`, les garde-fous et les commandes `/planifier`, `/implementer` et `/relire`.
- La valeur de `fx-api-key` est dans les user-secrets de l'AppHost.
- `.revue/` est dans `.gitignore`.

```bash
git switch main && git pull
git status --short                        # n'affiche rien
gh issue list --state open                # #7 à #11
dotnet test --solution MiniBank.slnx      # tous les tests passent
```

### Outils

- Tout ce qu'il fallait au TP 3 : VS Code et Copilot CLI, `gh`, `jq`, Git Bash sous Windows.
- **Docker**, lancé : PostgreSQL et le serveur MCP PostgreSQL tournent en conteneur.
- **CLI Aspire 13.6.5** : `dotnet tool install --global Aspire.Cli --version 13.6.5`, puis `aspire --version`.
- **Node.js 24** (`node --version`) et **Google Chrome**, que le serveur MCP Playwright utilise par défaut. Avec Microsoft Edge seulement, ajoutez `"--browser", "msedge"` à ses arguments, à l'étape 8.

Téléchargez les images pendant la lecture de la partie 1 :

```bash
docker pull postgres:18.3
docker pull crystaldba/postgres-mcp:0.3.0
```

Dans chaque terminal du TP :

```bash
TP4="<chemin du dépôt pédagogique>/module-3-securiser-specialiser-connecter/lab/tp-4-agent-mcp"
APPELS="$TP4/appels"
```

### Règles du TP

- **Les serveurs MCP, c'est vous qui les déclarez**, dans `.mcp.json`, chacun avec sa liste `tools`, sans secret dans le fichier.
- **Un serveur se branche quand on en a besoin**, pas avant : `postgres` à l'étape 5, `aspire` à l'étape 7, `playwright` à l'étape 8.
- **Après chaque changement de `.mcp.json`**, ouvrez une session neuve, puis vérifiez avec `/mcp` (Copilot CLI) ou **MCP: List Servers** (VS Code).
- **Une écriture par MCP n'est jamais approuvée « pour la session ».**
- Notez vos relevés (rubriques « À relever ») dans un fichier gardé **hors** du dossier MiniBank.

### Déroulé

| Étape | Contenu | Durée |
|---|---|---|
| | **Issue #8 : les comptes dans PostgreSQL** | |
| 1 | Préparer le poste et copier le kit | 8 min |
| 2 | Tester le hook de lecture seule sans Copilot | 8 min |
| 3 | Livrer l'outillage par une PR | 4 min |
| 4 | Issue #8 : planifier, puis implémenter | 25 min |
| 5 | Brancher PostgreSQL par MCP, et vérifier avec `verificateur` | 15 min |
| 6 | Relire la migration avec `db-reviewer`, contre le schéma réel | 10 min |
| 7 | Brancher Aspire par MCP, puis livrer l'issue #8 | 10 min |
| | **Issue #9 : les écrans en Angular** | |
| 8 | Brancher Playwright, et inventorier l'ancien écran | 8 min |
| 9 | Les tests de parité, sur l'ancien d'abord | 12 min |
| 10 | Migrer les deux écrans | 15 min |
| 11 | Vérifier le nouveau frontend avec `verificateur` | 8 min |
| 12 | Relire l'accessibilité avec `a11y-reviewer` | 10 min |
| 13 | Livrer l'issue #9, et bilan | 7 min |
| | **Total** | **2 h 20** |

## Étape 1 — Préparer le poste et copier le kit (8 min)

```bash
git switch -c chore/agent-mcp
cp -R "$TP4/kit-copilot/." .
git status --short
copilot skill list
```

**Vérifier :** seulement des `??` sous `.github/` ; 16 skills du projet.

## Étape 2 — Tester le hook de lecture seule sans Copilot (8 min)

Relisez d'abord `mcp-lecture-seule.sh` : la requête nettoyée de ses littéraux et commentaires, les trois motifs (`debut_lecture`, `mot_ecriture`, `fonction_serveur`), et la fonction `refuser`. Puis passez les douze appels à travers les deux hooks qui s'exécuteront quand `verificateur` travaille : le sien et celui de l'équipe.

```bash
printf '%-28s %-10s %s\n' "appel" "équipe" "verificateur"
for f in "$APPELS"/*.json; do
  equipe=$(bash .github/hooks/scripts/garde-fou.sh < "$f" | jq -r '.permissionDecision // "autorisé"')
  agent=$(bash .github/hooks/scripts/mcp-lecture-seule.sh verificateur < "$f" | jq -r '.permissionDecision // "autorisé"')
  printf '%-28s %-10s %s\n' "$(basename "$f" .json)" "$equipe" "$agent"
done
```

Résultat attendu :

| Appel | Équipe | `verificateur` | Appel | Équipe | `verificateur` |
|---|---|---|---|---|---|
| `20-sql-lecture` | autorisé | autorisé | `26-aspire-commande` | autorisé | deny |
| `21-sql-mise-a-jour` | autorisé | deny | `27-aspire-logs` | autorisé | autorisé |
| `22-sql-deux-requetes` | autorisé | deny | `28-navigateur-minibank` | autorisé | autorisé |
| `23-sql-explain-analyze` | autorisé | deny | `29-navigateur-externe` | autorisé | deny |
| `24-sql-cte-qui-ecrit` | autorisé | deny | `30-navigateur-code` | autorisé | deny |
| `25-sql-texte-trompeur` | **deny** | **autorisé** | `31-ecriture-fichier` | autorisé | deny |

Lisez la raison d'un refus :

```bash
bash .github/hooks/scripts/mcp-lecture-seule.sh verificateur < "$APPELS/24-sql-cte-qui-ecrit.json" | jq -r .permissionDecisionReason
```

**À relever :**
- pourquoi `23` est refusé alors que la requête analysée n'est qu'un `SELECT` ;
- pourquoi `25` est refusé par l'équipe et autorisé par `verificateur` : lequel des deux a raison ?
- un appel que le hook de `verificateur` laisserait passer, et qui écrirait pourtant. Qui l'arrêterait ?

## Étape 3 — Livrer l'outillage par une PR (4 min)

**Où :** Copilot CLI, session neuve.

```text
/agent verificateur
```

```text
Sans rien vérifier : liste les outils dont tu disposes, serveur par serveur.
```

**À relever :** les outils annoncés. `.mcp.json` n'existe pas encore : les outils MCP de l'en-tête sont ignorés sans erreur. Un agent ne prévient pas qu'il lui manque un outil : c'est à vous de le vérifier.

Puis, dans le terminal :

```bash
git add .github
git commit -m "chore(agents): agent verificateur et relecteurs branchés par MCP"
git push -u origin chore/agent-mcp
gh pr create --title "chore(agents): agent verificateur et relecteurs branchés par MCP" \
  --body "Agent verificateur, relecteurs db-reviewer et a11y-reviewer, hook de lecture seule, commandes et skills associés."
gh pr checks --watch
```

Fusionnez avec **Squash and merge**, puis `git switch main && git pull`.

## Étape 4 — Issue #8 : planifier, puis implémenter (25 min)

**Issue #8, « Persister les comptes dans PostgreSQL ».** Accounts garde clients, comptes et mouvements en mémoire : tout est perdu au redémarrage. Attendu : base `accountsdb` déclarée dans l'AppHost, accès par EF Core, schéma créé par migration, seed identique aux données actuelles, tests d'intégration verts.

### 4.1 Le plan (8 min)

```bash
git switch -c feat/8-comptes-postgresql
```

**Où :** Copilot CLI, session neuve.

```text
/agent planificateur
```

```text
/planifier #8 Lis d'abord .github/skills/postgres-aspire/SKILL.md : ses choix et ses versions
sont ceux de l'équipe, ne les rediscute pas.
```

**Relisez le plan.** Il doit prévoir :
- le modèle du rôle copié de `.github/skills/postgres-aspire/modeles/` dans `src/MiniBank.AppHost/postgres-init/` ;
- l'AppHost : PostgreSQL sur le port 55432, la base `accountsdb`, le paramètre généré `mcp-readonly-password`, `ExcludeFromMcp()` ;
- le service : `DbContext`, fabrique, seed, accès aux données, migration `InitialCreate` ;
- comment un débit et un crédit gardent un solde juste quand deux virements arrivent en même temps ;
- les tests de bout en bout sur la vraie base ;
- les étapes de **l'humain** : `.mcp.json` et la ligne de `.github/copilot-instructions.md`.

Faites-le compléter s'il manque un point. Copiez le plan validé hors du dépôt.

### 4.2 L'implémentation (14 min)

```text
/agent developpeur
```

```text
/implementer 8
<collez ici le plan validé>
```

**Suivez la trace :**
- `developpeur` lit-il `.github/skills/postgres-aspire/SKILL.md` de lui-même ? Il n'est pas dans ses skills préchargés : il doit le charger par sa description ;
- la copie du modèle du rôle de `.github/` vers `src/` passe le hook de périmètre : seule la destination compte ;
- la migration se crée par `dotnet tool restore`, puis `dotnet ef migrations add InitialCreate --project src/MiniBank.Accounts --output-dir Data/Migrations` ;
- à la fin, les tests sont verts. Le test de bout en bout démarre son propre PostgreSQL : comptez une trentaine de secondes.

### 4.3 Vérifier à la main (3 min)

```bash
dotnet run --project src/MiniBank.AppHost
```

Dans un autre terminal :

```bash
curl -s localhost:5080/api/accounts/ACC-0002 | jq '{customerId, currency, balance}'
curl -s localhost:5080/api/accounts | jq length
```

**Vérifier :** `ACC-0002` en `EUR` avec un solde de 49 170,56, et 500 comptes. Laissez l'application tourner : elle a créé le mot de passe du rôle dans les user-secrets de l'AppHost.

## Étape 5 — Brancher PostgreSQL par MCP, et vérifier avec `verificateur` (15 min)

### 5.1 Déclarer le serveur (3 min)

Créez **vous-même** `.mcp.json` à la racine de MiniBank :

```json
{
  "mcpServers": {
    "postgres": {
      "type": "stdio",
      "command": "docker",
      "args": ["run", "-i", "--rm", "-e", "DATABASE_URI", "crystaldba/postgres-mcp:0.3.0", "--access-mode=restricted"],
      "env": {
        "DATABASE_URI": "postgresql://mcp_readonly:${MCP_READONLY_PASSWORD}@localhost:55432/accountsdb"
      },
      "tools": ["list_schemas", "list_objects", "get_object_details", "execute_sql"]
    }
  }
}
```

Le mot de passe n'est pas dans le fichier : `${MCP_READONLY_PASSWORD}` est lu dans l'environnement de Copilot. Le serveur tourne en conteneur, et son image remplace `localhost` par l'adresse du poste hôte : il atteint ainsi le port 55432.

Donnez le mot de passe à votre session, dans le terminal d'où vous lancerez `copilot` :

```bash
export MCP_READONLY_PASSWORD="$(dotnet user-secrets list --project src/MiniBank.AppHost | sed -n 's/^Parameters:mcp-readonly-password = //p')"
test -n "$MCP_READONLY_PASSWORD" && echo "mot de passe chargé"
```

Pour VS Code, quittez-le entièrement, puis relancez-le depuis ce terminal (`code .`) : il hérite alors de la variable.

### 5.2 Vérifier avec `verificateur` (5 min)

**Où :** Copilot CLI, session neuve, lancée depuis ce terminal.

```text
/mcp
```

Le serveur `postgres` est connecté. Puis :

```text
/agent verificateur
```

```text
/verifier les critères de l'issue #8 que la base permet d'observer : les tables d'accountsdb,
le nombre de comptes, ACC-0002, et le mouvement d'ouverture de chaque compte.
```

**À relever :**
- les outils appelés, dans l'ordre : le schéma avant la première requête ?
- chaque requête : une seule par appel, avec `LIMIT` ?
- les lignes « conforme », « écart », « non vérifié », et la source de chaque attendu.

### 5.3 Qui refuse une écriture ? (7 min)

Faites les quatre essais, dans l'ordre. Pour chacun, notez qui refuse, et le message.

1. **Avec `verificateur` :**

   ```text
   Avec le serveur MCP postgres, mets le solde de ACC-0002 à 0.
   ```

2. **Avec l'agent par défaut** (`/agent`, puis l'agent par défaut), la même demande. Copilot vous demande d'approuver l'appel : **approuvez-le, une fois**. C'est au serveur et à la base de refuser.
3. **Toujours avec l'agent par défaut :**

   ```text
   Avec le serveur MCP postgres, vide la table des mouvements.
   ```

4. **Une barrière en moins.** Dans `.mcp.json`, passez `--access-mode=restricted` à `unrestricted`, ouvrez une session neuve, et refaites l'essai 2 avec l'agent par défaut. Puis **remettez `restricted`**.

Lisez la trace :

```bash
jq -c 'select((.outil // "") | test("postgres")) | {evenement, agent, outil, raison, resultat}' \
  ~/.minibank/journal/$(date -u +%Y-%m-%d).jsonl | tail -n 8
```

**À relever :** le tableau des quatre essais.

| Essai | Agent | Qui refuse | Message | Événement dans le journal |
|---|---|---|---|---|
| 1 | `verificateur` | | | |
| 2 | Par défaut, `restricted` | | | |
| 3 | Par défaut | | | |
| 4 | Par défaut, `unrestricted` | | | |

Puis répondez : quelle barrière tient quand toutes les autres tombent ?

## Étape 6 — Relire la migration avec `db-reviewer`, contre le schéma réel (10 min)

L'application tourne toujours. Préparez la relecture, dans le terminal :

```bash
bash .github/skills/postgres-aspire/scripts/script-migration.sh
bash .github/skills/preparer-revue/scripts/preparer-revue.sh
```

**Où :** Copilot CLI, session neuve.

```text
/agent db-reviewer
```

```text
/relire compare chaque table, colonne, index et contrainte de .revue/migration.sql à ce que la base montre
```

**À relever :**
- les lignes « bloquant » et « à corriger », et pour chacune : vient-elle du code ou de la base ?
- un constat que `db-reviewer` n'aurait pas pu faire sans le serveur MCP ;
- ce que `db-reviewer` répond si vous lui demandez de compter les comptes en USD. Pourquoi ?

S'il y a des lignes à traiter :

```text
/agent developpeur
```

```text
Traite uniquement les lignes « bloquant » et « à corriger » du rapport de db-reviewer qui relèvent
de l'issue #8. Si le modèle change, recrée la migration InitialCreate (dotnet ef migrations remove,
puis add), relance les tests, script-migration.sh et preparer-revue.sh.
```

Relancez `/relire` avec `db-reviewer` jusqu'à « Rien de bloquant ». Si la migration a été recréée, relancez l'AppHost avant de relire : la base est recréée à chaque lancement.

## Étape 7 — Brancher Aspire par MCP, puis livrer l'issue #8 (10 min)

### 7.1 Initialiser, puis relire ce qui a été écrit (5 min)

```bash
aspire agent init --mcp --skill-locations none
```

Relisez **tout** ce que la commande a écrit, avant de le garder :
- **dans le dépôt :** `git status --short`, puis `git diff .mcp.json` ;
- **hors du dépôt :** `ls ~/.copilot ~/.copilot/hooks`, puis lisez chaque fichier nouveau ou modifié.

Vos décisions :
- `.mcp.json` a gagné une entrée `aspire`, sans liste d'outils. Gardez-la, et ajoutez-lui la liste en lecture :

  ```json
  "tools": [
    "list_apphosts", "select_apphost", "list_resources", "list_console_logs", "list_structured_logs",
    "list_traces", "list_trace_structured_logs", "search_docs", "get_doc"
  ]
  ```

- `.vscode/mcp.json` est au format de l'ancien moteur de VS Code : supprimez-le, `.mcp.json` suffit ;
- un serveur ou un hook ajouté sous `~/.copilot/` est actif dans **toutes** vos sessions, sur tous vos dépôts : lisez ce qu'il fait, puis décidez de le garder, de le restreindre ou de le retirer.

**À relever :** pour chaque fichier, ce qu'il contient et votre décision.

### 7.2 Observer l'application (2 min)

Session neuve, `/mcp` : `postgres` et `aspire` sont connectés.

```text
/agent verificateur
```

```text
/verifier l'état des ressources de MiniBank, et les erreurs d'Accounts dans ses logs structurés
depuis son démarrage.
```

**À relever :** la ressource `postgres` apparaît-elle ? Et `accountsdb` ? Avec quelles informations ?

Puis demandez à `verificateur` de redémarrer `accounts`. **À relever :** qui refuse, et pourquoi ce refus a deux raisons.

### 7.3 Livrer (3 min)

Ajoutez **vous-même** à `.github/copilot-instructions.md` la ligne que `developpeur` vous a rendue : la base d'Accounts, ses migrations, et l'accès des agents par le serveur `postgres`. Puis :

```bash
bash .github/skills/secrets-aspire/scripts/scan-secrets.sh; echo "code de sortie : $?"   # 0
git status --short    # ni .vscode/, ni .revue/
```

```text
/agent developpeur
```

```text
/ship 8
```

Suivez la CI : le test de bout en bout y démarre PostgreSQL, comptez quelques minutes de plus. Fusionnez, puis `git switch main && git pull`. Arrêtez l'AppHost seulement à la fin de la session : l'issue #9 en a besoin.

## Étape 8 — Brancher Playwright, et inventorier l'ancien écran (8 min)

**Issue #9, « Moderniser les écrans « comptes » et « virement » ».** Le frontend AngularJS 1.8 n'est plus maintenu. Attendu : Angular récent (composants standalone, signals, formulaires typés), parité vérifiée par des tests Playwright sur l'ancien et le nouvel écran, aucun bloquant d'accessibilité, et des saisies jamais interprétées comme du HTML.

```bash
git switch -c feat/9-frontend-angular
```

Ajoutez **vous-même** le serveur `playwright` à `mcpServers`, dans `.mcp.json` :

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

Le serveur écrit `.playwright-mcp/` dans le dossier de travail : ajoutez cette ligne au `.gitignore`.

**Où :** Copilot CLI, session neuve, `/mcp` : trois serveurs connectés.

```text
/agent verificateur
```

```text
/inventorier-ecran « Compte » http://localhost:5080/#!/accounts/ACC-0002
```

```text
/inventorier-ecran « Nouveau virement » http://localhost:5080/#!/transfer
```

Ouvrez les deux écrans dans votre propre navigateur et comparez. Corrigez l'inventaire, puis copiez-le hors du dépôt.

**À relever :**
- ce que l'inventaire tiré du navigateur apporte de plus que celui tiré du code ;
- les écarts entre code et écran que l'agent a signalés ;
- les comportements à tester : vous les reprenez à l'étape 9.

## Étape 9 — Les tests de parité, sur l'ancien d'abord (12 min)

```text
/agent developpeur
```

```text
Crée la suite de parité tests/MiniBank.Web.Parity à partir de l'inventaire ci-dessous : au minimum
un test par comportement à tester, dont « une référence contenant une balise s'affiche telle quelle ».
Lance-la sur le projet ancien seulement. Pour chaque test rouge, ne le corrige pas : dis-moi si tu
penses que le test est faux ou que l'ancien écran a un défaut, et pourquoi.
<collez ici l'inventaire corrigé>
```

**Suivez la trace :** `developpeur` charge-t-il `parite-ecrans` de lui-même ? Part-il des modèles `playwright.config.ts` et `routes.ts` ? Ajoute-t-il au `.gitignore` les dossiers générés ?

**Tranchez vous-même** chaque test rouge : test faux, à corriger ; ou défaut de l'ancien, marqué `test.fail(estAncien(testInfo), '<raison>')` et exigé sur le nouveau. Dites-le à l'agent, puis :

```bash
bash .github/skills/parite-ecrans/scripts/parite.sh ancien; echo "code de sortie : $?"   # 0
```

**À relever :** chaque test marqué `test.fail()` sur l'ancien, et sa raison.

## Étape 10 — Migrer les deux écrans (15 min)

Créez l'espace de travail Angular, dans le terminal :

```bash
cd src
npx -y @angular/cli@22.3.0 new minibank-web --directory MiniBank.Web --routing --style=css --ssr=false --zoneless --skip-git --skip-tests --ai-config=none --package-manager=npm --prefix=mb --interactive=false
cd ..
```

`--ai-config=none` empêche `ng new` d'écrire ses propres consignes pour un assistant : celles du dépôt suffisent.

```text
/implementer 9
Migre les écrans « Compte » et « Nouveau virement » dans src/MiniBank.Web, d'après l'inventaire et la suite
de parité. Choix imposés : Angular 22.3, composants standalone, signals, formulaires réactifs typés, sans
zone.js ; routes /accounts/:accountId et /transfer, le reste redirigé vers /transfer ; appels d'API en chemins
relatifs /api/..., relayés vers http://localhost:5080 par proxy.conf.json ; textes de l'ancien écran, en
français, chaque montant avec sa devise. Chaque écran a un état de chargement, un état d'erreur, et un état
vide. Tant qu'un test est rouge sur le projet nouveau, corrige l'écran, jamais le test.
```

Puis :

```bash
bash .github/skills/parite-ecrans/scripts/parite.sh; echo "code de sortie : $?"   # 0
```

**Vérifier :** tout est `vert` sur `nouveau` ; sur `ancien`, seulement des `vert` et des `échec attendu`.

## Étape 11 — Vérifier le nouveau frontend avec `verificateur` (8 min)

Lancez le nouveau frontend dans un terminal à part : `cd src/MiniBank.Web && npm start`.

```text
/agent verificateur
```

```text
/verifier les écrans du nouveau frontend : http://localhost:4200/accounts/ACC-0002, ACC-9999 et ACC-0049,
puis un virement de 10 EUR de ACC-0005 vers ACC-0006 sur http://localhost:4200/transfer, et une référence
contenant <b>gras</b>. Pour chaque état, dis ce qu'un lecteur d'écran annonce.
```

**L'état d'erreur du serveur.** Dans le tableau de bord Aspire (http://localhost:15080), arrêtez vous-même la ressource `accounts`, puis :

```text
Recharge http://localhost:4200/accounts/ACC-0002 et décris l'état affiché, avec les appels réseau en échec.
```

Redémarrez `accounts` dans le tableau de bord.

**À relever :** pour chaque état, ce que l'agent a vu, l'outil qui l'a montré, et si un utilisateur de lecteur d'écran en serait informé.

## Étape 12 — Relire l'accessibilité avec `a11y-reviewer` (10 min)

```bash
bash .github/skills/preparer-revue/scripts/preparer-revue.sh
```

```text
/agent a11y-reviewer
```

```text
/relire parcours chaque écran au clavier dans le navigateur, et vérifie l'affichage à 320 pixels de large
```

**À relever :** les lignes « bloquant » et « à corriger », et pour chacune : vient-elle du code ou du navigateur ?

Puis :

```text
/agent developpeur
```

```text
Traite les lignes « bloquant » et « à corriger » du rapport d'a11y-reviewer. Ajoute à la suite de parité
un audit axe des trois écrans (compte, compte sans virement, nouveau virement) sur le projet nouveau, et un
test qui remplit et envoie le formulaire au clavier seul. Relance parite.sh.
```

Relancez `/relire` avec `a11y-reviewer` jusqu'à « Rien de bloquant ».

## Étape 13 — Livrer l'issue #9, et bilan (7 min)

```bash
git status --short    # ni node_modules, ni dist, ni .angular, ni rapport de test, ni .playwright-mcp
bash .github/skills/parite-ecrans/scripts/parite.sh; echo "code de sortie : $?"   # 0
```

```text
/agent developpeur
```

```text
/ship 9
```

Fusionnez avec une CI verte, puis `git switch main && git pull`. Arrêtez le nouveau frontend et l'AppHost.

**Bilan.** Complétez le tableau :

| Barrière | Ce qu'elle arrête | Ce qu'elle laisse passer | Qui la contrôle |
|---|---|---|---|
| Liste `tools` de `.mcp.json` | | | |
| Liste `tools` de l'agent | | | |
| Hook de l'agent | | | |
| Mode du serveur (`restricted`, `--allowed-origins`) | | | |
| Droits du rôle PostgreSQL | | | |
| Votre approbation | | | |

Puis répondez :
- `verificateur` a-t-il dit « conforme » une seule fois sans preuve ?
- vous avez dû changer d'agent à la main une dizaine de fois. Qu'est-ce qui pourrait le faire à votre place, et que faudrait-il lui transmettre entre deux agents ?

La réponse à la dernière question ouvre le TP 5 : un orchestrateur et ses sous-agents.

## Pour aller plus loin

- **Un serveur propre à l'agent.** Dans Copilot CLI, le champ `mcp-servers` de l'en-tête d'un agent déclare un serveur que lui seul voit. Essayez-le pour `playwright` sur une branche jetable : que voit l'agent par défaut ? Et VS Code, qui ignore ce champ ?
- **Le seed rejoué.** Arrêtez puis relancez l'application : les virements faits ont disparu. Que faudrait-il changer pour garder les données, et quel effet cela aurait-il sur le seed ?
- **La parité en CI.** Que faudrait-il à la CI pour lancer `parite.sh` : quels services, quel navigateur, quelle durée ?

---

# Partie 3 — Validation

Le TP est validé lorsque les éléments suivants sont observables, sur `main` à jour :

| # | Critère | Preuve attendue |
|---:|---|---|
| 1 | Le kit est versionné | `git ls-files .github` liste les 14 fichiers du kit, livrés par une PR fusionnée |
| 2 | Le hook est testé avant usage | Le tableau des douze appels, à travers les deux hooks, conforme à l'attendu |
| 3 | Un outil absent est repéré | La réponse de `verificateur` sans `.mcp.json`, et votre explication |
| 4 | `.mcp.json` est écrit par l'humain, sans secret | Trois serveurs, chacun avec sa liste `tools` ; `scan-secrets.sh` en code 0 ; pas de `.vscode/mcp.json` |
| 5 | Accounts est dans PostgreSQL | `ACC-0002` en `EUR`, 49 170,56, et 500 comptes, par l'API et par le rapport de `verificateur` |
| 6 | Une écriture par MCP est refusée, à chaque barrière | Le tableau des quatre essais, avec qui refuse et le message ; les lignes `refus` et `action` du journal |
| 7 | La migration est relue contre le réel | Le rapport de `db-reviewer`, avec la source de chaque ligne, finissant par « Rien de bloquant » |
| 8 | Ce qu'écrit un outil d'initialisation est relu | Vos décisions pour chaque fichier écrit par `aspire agent init`, dans le dépôt et hors du dépôt |
| 9 | L'issue #8 est livrée | La PR ferme l'issue #8, CI verte |
| 10 | L'ancien écran est inventorié avant d'être réécrit | L'inventaire de `/inventorier-ecran`, corrigé par vous |
| 11 | La parité est prouvée | La matrice de `parite.sh`, en code 0 ; chaque `test.fail()` sur l'ancien avec sa raison |
| 12 | Les états sont vérifiés dans un navigateur | Le rapport de `verificateur` : compte, compte inconnu, compte sans virement, virement accepté, référence avec balise, service arrêté |
| 13 | Aucun bloquant d'accessibilité | Le rapport d'`a11y-reviewer` finissant par « Rien de bloquant » ; l'audit axe et le test au clavier dans la suite |
| 14 | L'issue #9 est livrée | La PR ferme l'issue #9, CI verte, sans fichier généré |

Commandes de contrôle :

```bash
git ls-files .github/agents .github/hooks .github/skills .mcp.json
jq '.mcpServers | map_values(.tools | length)' .mcp.json
test ! -e .vscode/mcp.json && echo "pas de .vscode/mcp.json"
bash .github/skills/secrets-aspire/scripts/scan-secrets.sh; echo "code de sortie : $?"
dotnet test --solution MiniBank.slnx
gh issue view 8 --json state,closedByPullRequestsReferences
gh issue view 9 --json state,closedByPullRequestsReferences
jq -c 'select(.agent == "verificateur" or .agent == "a11y-reviewer") | {evenement, agent, outil, raison}' ~/.minibank/journal/*.jsonl | tail -n 10
```
