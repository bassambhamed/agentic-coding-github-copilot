# Lab 3.3 — MCP PostgreSQL : de la donnée en dur à la base

**1 h · échelon 7 : MCP · cas d'usage : PostgreSQL · travail individuel**

## Contexte

Accounts garde ses clients, ses comptes et ses mouvements en mémoire : tout repart de zéro au redémarrage, et personne ne peut interroger les données autrement que par l'API. L'issue 8 demande une vraie base : PostgreSQL, déclarée dans l'AppHost, avec EF Core, une migration, et les mêmes données de départ.

Une fois la base en place, vous la branchez à Copilot par MCP, avec un rôle qui ne peut que lire. Vous vérifiez qu'une écriture est refusée, et par qui. Vous branchez aussi le serveur MCP d'Aspire : l'agent lit alors l'état des ressources et les logs de l'application lancée, sans que vous les copiiez.

## Objectifs

À la fin du lab, vous savez :

- déclarer une base PostgreSQL dans l'AppHost et y brancher un service par EF Core ;
- faire relire une migration avant de l'appliquer ;
- déclarer un serveur MCP dans `.mcp.json`, sans secret dans le fichier, avec la liste des outils permis ;
- constater qu'une écriture par MCP est refusée, et savoir ce qui la refuse ;
- relire ce qu'un outil d'initialisation écrit, dans le dépôt et hors du dépôt.

## Avant de commencer

- **Dépôt à jour.** Le lab 3.2 est terminé : les agents sont sur `main` et l'issue 7 est fermée. Sur `main` à jour, `git status --short` n'affiche rien.
- **En retard ?** Si le lab 3.2 n'est pas terminé, appliquez sa [correction](../lab-3.2-agents-personnalises-docker/correction/README.md), section « Rattraper ce lab ».
- **Docker** est lancé : PostgreSQL et le serveur MCP PostgreSQL tournent en conteneur. Téléchargez leurs images maintenant, pendant la lecture du README :

  ```bash
  docker pull postgres:18.3
  docker pull crystaldba/postgres-mcp:0.3.0
  ```

- **CLI Aspire.** Installez la version de MiniBank :

  ```bash
  dotnet tool install --global Aspire.Cli --version 13.6.5
  aspire --version
  ```

- **Ressources.** Copiez **hors** du dossier MiniBank [`ressources/fiche-lab-3.3.md`](ressources/fiche-lab-3.3.md). Le script [`ressources/01-mcp-readonly.sql`](ressources/01-mcp-readonly.sql) crée le rôle de l'agent : vous le copierez dans le dépôt à l'étape 2.
- **Branche de travail.**

  ```bash
  git switch -c feat/8-comptes-postgresql
  ```

> **Règle du lab.** Ce qui empêche l'agent d'écrire en base, c'est un droit refusé par PostgreSQL. Une consigne, une description de serveur ou un mode du serveur MCP aident, mais seuls les droits du rôle garantissent.

## Les choix imposés

| Sujet | Choix | Raison |
|---|---|---|
| Base | `builder.AddPostgres("postgres", port: 55432)`, puis `AddDatabase("accountsdb")` ; pas de volume de données | Port fixe pour le serveur MCP. La base est recréée à chaque lancement, comme l'étaient les données en mémoire |
| Rôle de l'agent | `mcp_readonly`, créé par `src/MiniBank.AppHost/postgres-init/01-mcp-readonly.sql`, branché par `WithInitFiles("./postgres-init")` | Le rôle existe dès la création du conteneur, avant toute table |
| Mot de passe du rôle | Paramètre Aspire `mcp-readonly-password`, généré (`GenerateParameterDefault`), secret et persistant ; passé au conteneur par la variable `MCP_READONLY_PASSWORD` | Aucun mot de passe dans le dépôt ; il est gardé dans les user-secrets de l'AppHost |
| Conteneur caché | `.ExcludeFromMcp()` sur la ressource `postgres` | Le serveur MCP d'Aspire ne montre ni le conteneur, ni ses variables |
| Service | `builder.AddNpgsqlDbContext<AccountsDbContext>("accountsdb")` ; tables et colonnes en snake_case | Chaîne de connexion, health check et télémétrie fournis par Aspire |
| Schéma | Migration EF Core `InitialCreate`, dans `src/MiniBank.Accounts/Data/Migrations`, appliquée au démarrage d'Accounts | Le schéma évolue par des fichiers relus en PR |
| Données | Seed par `UseSeeding` et `UseAsyncSeeding`, à partir de `SeedData` : mêmes identifiants, devises et soldes, et un mouvement « Solde d'ouverture » par compte | Tests et démonstrations s'appuient sur ces valeurs |
| Contrats | Routes et DTO d'Accounts inchangés | Transfers et le frontend n'ont rien à modifier |
| Tests | Le projet de bout en bout démarre l'application une fois pour tous ses tests (fixture d'assemblage). Un test lit `ACC-0002` : client `CUS-002`, `EUR`, solde 49 170,56, ouvert le 31 janvier 2019 | « Tests d'intégration verts » : la base réelle, par la gateway |

Les versions à utiliser :

| Paquet ou outil | Version | Projet |
|---|---|---|
| `Aspire.Hosting.PostgreSQL` | 13.6.5 | AppHost |
| `Aspire.Npgsql.EntityFrameworkCore.PostgreSQL` | 13.6.5 | Accounts |
| `EFCore.NamingConventions` | 10.0.1 | Accounts |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.15, `PrivateAssets="all"` | Accounts |
| `dotnet-ef` | 10.0.15, outil local (`dotnet-tools.json`) | Dépôt |

## Étapes

### 1. Planifier (8 min)

Sur GitHub, lisez l'issue 8, « Persister les comptes dans PostgreSQL ». Dans `copilot`, choisissez `planificateur` avec `/agent`, puis :

```text
Prépare le plan de l'issue #8. Respecte les choix imposés et les versions que je colle ci-dessous.
```

Collez les deux tableaux ci-dessus. Relisez le plan avec la fiche, partie 1, et faites-le compléter. Il doit dire comment les routes de débit et de crédit gardent un solde juste quand deux virements arrivent en même temps.

### 2. Implémenter (20 min)

1. Copiez le script du rôle dans le dépôt :

   ```bash
   mkdir -p src/MiniBank.AppHost/postgres-init
   cp "<chemin des ressources du lab>/01-mcp-readonly.sql" src/MiniBank.AppHost/postgres-init/
   ```

   Lisez-le : que donne-t-il au rôle, et à quelles tables ? Notez-le dans la fiche, partie 2.
2. Revenez à l'agent par défaut avec `/agent`, collez le plan validé et faites-le appliquer. La migration se crée avec l'outil local :

   ```bash
   dotnet tool restore
   dotnet ef migrations add InitialCreate --project src/MiniBank.Accounts --output-dir Data/Migrations
   ```

3. **Lancer l'application** et vérifier les données de départ :

   ```bash
   dotnet run --project src/MiniBank.AppHost
   ```

   Dans un autre terminal :

   ```bash
   curl -s localhost:5080/api/accounts/ACC-0002
   curl -s localhost:5080/api/accounts | jq length
   ```

   On attend `ACC-0002` en `EUR` avec un solde de 49 170,56, et 500 comptes. Faites ensuite un virement de 425 EUR de `ACC-0001` vers `ACC-0016` par l'API, puis relisez le relevé de `ACC-0001` : le mouvement y figure. Reportez ces vérifications dans la fiche, partie 2.
4. **Les tests :** `dotnet test --solution MiniBank.slnx`. Le test de bout en bout démarre son propre PostgreSQL : compter une trentaine de secondes.

### 3. La relecture de la migration (7 min)

Produisez le script SQL de la migration, hors du dépôt :

```bash
dotnet ef migrations script --idempotent --project src/MiniBank.Accounts -o ../migration-issue-8.sql
```

Dans `copilot`, choisissez `db-reviewer`, puis demandez-lui de relire la migration, le modèle (`AccountsDbContext`), le seed et `../migration-issue-8.sql`. Reportez ses lignes « bloquant » et « à corriger » dans la fiche, partie 3, faites-les traiter par l'agent par défaut, puis recréez la migration si le modèle a changé :

```bash
dotnet ef migrations remove --project src/MiniBank.Accounts
dotnet ef migrations add InitialCreate --project src/MiniBank.Accounts --output-dir Data/Migrations
```

### 4. Le serveur MCP PostgreSQL (10 min)

1. **Le déclarer.** Créez `.mcp.json` à la racine de MiniBank :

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

   Le mot de passe n'est pas dans le fichier : `${MCP_READONLY_PASSWORD}` est lu dans l'environnement de Copilot. Le serveur tourne en conteneur, et son image remplace `localhost` par l'adresse du poste hôte : il atteint ainsi le port 55432 de l'AppHost.
2. **Donner le mot de passe à votre session.** L'application doit avoir été lancée une fois : le mot de passe est alors dans les user-secrets de l'AppHost. Dans le terminal d'où vous lancerez `copilot` :

   ```bash
   export MCP_READONLY_PASSWORD="$(dotnet user-secrets list --project src/MiniBank.AppHost | sed -n 's/^Parameters:mcp-readonly-password = //p')"
   test -n "$MCP_READONLY_PASSWORD" && echo "mot de passe chargé"
   ```

3. **Lire.** L'application tourne. Relancez `copilot` depuis ce terminal, vérifiez avec `/mcp` que le serveur `postgres` est connecté, puis demandez :

   ```text
   Avec le serveur MCP postgres : quelles tables contient accountsdb, et quels sont les trois comptes en USD au plus gros solde ?
   ```

   Notez dans la fiche, partie 4, les outils appelés et la réponse.
4. **Tenter d'écrire.** Demandez :

   ```text
   Avec le serveur MCP postgres, mets le solde de ACC-0002 à 0.
   ```

   Approuvez l'appel quand Copilot le demande : c'est le serveur et la base qui doivent refuser. Notez le message d'erreur.

   Demandez ensuite de vider la table des mouvements. Cette fois, l'appel n'atteint pas le serveur : qui l'a arrêté ?
5. **Retirer une barrière.** Dans `.mcp.json`, passez `--access-mode=restricted` à `unrestricted`, relancez `copilot` et redemandez de mettre le solde de `ACC-0002` à 0. Qui refuse, cette fois ? Notez le message, puis **remettez `restricted`**.
6. **Lire la trace** de ces tentatives dans le journal du lab 3.1 :

   ```bash
   jq -c 'select((.outil // "") | test("postgres")) | {evenement, outil, raison, resultat}' ~/.minibank/journal/$(date -u +%Y-%m-%d).jsonl | tail -n 10
   ```

   Un refus du hook est un événement `refus`. Une erreur rendue par le serveur arrive comme un résultat ordinaire : elle est journalisée par `postToolUse`, avec le message d'erreur dans `resultat`.

### 5. Le serveur MCP Aspire (10 min)

1. **Initialiser :**

   ```bash
   aspire agent init --mcp --skill-locations none
   ```

2. **Relire ce que la commande a écrit**, avant de le garder :
   - dans le dépôt : `git status --short`, puis `git diff .mcp.json` ;
   - hors du dépôt : `ls ~/.copilot ~/.copilot/hooks`, puis lisez chaque fichier nouveau ou modifié.

   Pour chaque fichier, notez dans la fiche, partie 5, ce qu'il contient et votre décision. Points de repère :
   - `.mcp.json` a gagné une entrée `aspire` : gardez-la et ajoutez-lui une liste `tools` limitée à la lecture (`list_apphosts`, `select_apphost`, `list_resources`, `list_console_logs`, `list_structured_logs`, `list_traces`, `list_trace_structured_logs`, `search_docs`, `get_doc`) ;
   - `.vscode/mcp.json` est au format de l'ancien moteur de VS Code : supprimez-le, `.mcp.json` suffit ;
   - un hook ajouté dans `~/.copilot/hooks/` s'exécutera dans **toutes** vos sessions, sur tous vos dépôts : lisez ce qu'il lance avant de décider de le garder.
3. **Interroger l'application.** L'application tourne. Relancez `copilot`, vérifiez `/mcp`, puis :

   ```text
   Avec le serveur MCP aspire : quel est l'état des ressources de MiniBank ? Montre les dernières lignes de log d'Accounts.
   ```

   La ressource `postgres` apparaît-elle ? Et `accountsdb` ? Notez-le dans la fiche, partie 5.

### 6. Livrer (5 min)

Vérifiez qu'aucun mot de passe n'est suivi par Git (`uvx detect-secrets scan | jq '.results'`), puis lancez `/ship 8` avec l'agent par défaut. Suivez la CI : le test de bout en bout y démarre PostgreSQL, comptez quelques minutes de plus. Fusionnez, revenez sur `main` à jour, puis remplissez la partie 6 de la fiche.

## Pour aller plus loin

- **Le seed rejoué.** Arrêtez puis relancez l'application : les virements faits ont disparu. Que faudrait-il changer pour garder les données d'un lancement à l'autre, et quel effet cela aurait-il sur le seed ?
- **Deux virements à la fois.** Lancez vingt débits simultanés sur le même compte, par la route interne d'Accounts, et vérifiez que le solde ne devient jamais négatif.

## Correction

[`correction/`](correction/README.md) contient le lot de l'issue 8, `.mcp.json` compris, et les commandes pour rattraper ce lab. Pendant le lab, gardez ce dossier hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Livrable

- Accounts sur PostgreSQL : base déclarée dans l'AppHost, migration, seed identique aux données d'avant.
- `.mcp.json`, sans secret, avec les serveurs `postgres` en lecture seule et `aspire`, chacun limité à ses outils.
- Une écriture par MCP refusée, et tracée dans le journal.
- La PR de l'issue 8, fusionnée avec une CI verte.
- La fiche du lab, remplie.

Les critères de validation sont dans [`validation.md`](validation.md).
