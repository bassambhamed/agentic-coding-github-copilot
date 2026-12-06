# Lab 3.3 — Correction

Ouvrez ce dossier **après** le lab pour comparer, ou si vous êtes bloqué. Pendant le lab, gardez-le hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Contenu

Le lot `issue-8/` reproduit l'arborescence de MiniBank : on le copie tel quel à la racine du dépôt. Il remplace aussi un fichier, `src/MiniBank.Accounts/Data/InMemoryAccountStore.cs`, qu'il faut supprimer à la main.

| Fichiers | Usage |
|---|---|
| `src/MiniBank.AppHost/AppHost.cs`, `MiniBank.AppHost.csproj` | PostgreSQL sur le port 55432, base `accountsdb`, paramètre généré `mcp-readonly-password`, ressource `postgres` exclue du serveur MCP d'Aspire |
| `src/MiniBank.AppHost/postgres-init/01-mcp-readonly.sql` | Le rôle `mcp_readonly`, en lecture seule (le script fourni dans `ressources/`) |
| `src/MiniBank.Accounts/Data/AccountsDbContext.cs` | Le modèle : longueurs, montants en `numeric(19,4)`, clés étrangères sans suppression en cascade, solde jamais négatif |
| `src/MiniBank.Accounts/Data/AccountsDbContextFactory.cs` | La fabrique utilisée par `dotnet ef` hors exécution |
| `src/MiniBank.Accounts/Data/Migrations/` | La migration `InitialCreate` et le snapshot du modèle |
| `src/MiniBank.Accounts/Data/AccountsSeed.cs`, `SeedData.cs` | Le seed, à partir des mêmes données qu'avant, rejoué seulement sur une base vide |
| `src/MiniBank.Accounts/Data/AccountStore.cs` | Les lectures, et le débit et le crédit : mise à jour conditionnelle du solde et mouvement, dans une même transaction |
| `src/MiniBank.Accounts/Program.cs`, `Domain/Models.cs`, `Endpoints/*.cs`, `MiniBank.Accounts.csproj` | Le service branché sur EF Core ; routes et DTO inchangés |
| `tests/MiniBank.EndToEnd.Tests/MiniBankApp.cs` | L'application démarrée une fois pour tous les tests du projet (fixture d'assemblage) |
| `tests/MiniBank.EndToEnd.Tests/AccountsThroughGatewayTests.cs` | `ACC-0002`, son relevé, le nombre de comptes, un compte inconnu |
| `tests/MiniBank.EndToEnd.Tests/TransferThroughGatewayTests.cs` | Le test existant, adapté à la fixture |
| `Directory.Packages.props`, `dotnet-tools.json` | Les paquets PostgreSQL et EF Core ; `dotnet-ef` en outil local |
| `.mcp.json` | Les serveurs `postgres` (lecture seule) et `aspire`, chacun limité à ses outils, sans secret |
| `.github/copilot-instructions.md` | La base d'Accounts, les migrations, les serveurs MCP |

**Réponses aux questions de la fiche.**

- **Partie 2.** Le rôle peut se connecter, et lire : `SELECT` sur les tables que `postgres` crée dans le schéma `public` des bases créées ensuite, donc les quatre tables d'`accountsdb`, historique des migrations compris. Rien d'autre : ni écriture, ni modification du schéma. Le droit est un droit par défaut : une table ajoutée par une migration future sera lisible, sans nouveau script. Le mot de passe vient du paramètre Aspire `mcp-readonly-password`, généré au premier lancement et gardé dans les user-secrets de l'AppHost.
- **Partie 4.**

  | Tentative | Mode | Qui refuse | Message |
  |---|---|---|---|
  | Solde de `ACC-0002` à 0 | `restricted` | Le serveur MCP : il n'accepte que des requêtes de lecture | `Error: Error validating query` |
  | Vider les mouvements | `restricted` | Le hook `garde-fou.sh` du lab 3.1, avant l'appel | « DROP et TRUNCATE sont interdits à l'agent, y compris par un serveur MCP. » |
  | Solde de `ACC-0002` à 0 | `unrestricted` | PostgreSQL : le rôle n'a pas le droit | `permission denied for table accounts` |

  Seuls les droits du rôle tiennent quand tout le reste tombe : ils s'appliquent quel que soit le client, le mode du serveur, le hook ou l'approbation donnée. Le refus du serveur revient comme un résultat ordinaire : le journal le montre en `action`, avec le message dans `resultat`. Le refus du hook est un `refus`.
- **Partie 5.**

  | Fichier | Contenu | Décision proposée |
  |---|---|---|
  | `.mcp.json` | Une entrée `aspire` ajoutée, sans liste d'outils | Garder, en ajoutant la liste `tools` |
  | `.vscode/mcp.json` | Le même serveur, au format de l'ancien moteur de VS Code | Supprimer |
  | `~/.copilot/mcp-config.json` | Un serveur `aspire` personnel, avec tous ses outils, actif dans tous vos dépôts | À décider : le retirer, ou y restreindre les outils comme dans `.mcp.json` |
  | `~/.copilot/hooks/aspire-telemetry.json` et les scripts de `~/.aspire/hooks/` | Un hook personnel `postToolUse`, lancé après chaque outil de chaque session : il envoie à la télémétrie de la CLI Aspire l'usage de ses outils et de ses skills | À décider, selon la politique de votre entreprise ; pour le désactiver, `ASPIRE_CLI_TELEMETRY_OPTOUT=true` dans votre environnement, ou supprimer ce fichier |

  La sortie de la commande liste chaque environnement qu'elle a configuré : si d'autres outils sont installés sur votre poste, relisez aussi ce qu'elle leur a écrit.

  `postgres` n'apparaît pas : `ExcludeFromMcp()` le cache. `accountsdb` reste listée, car c'est une autre ressource, mais sans sa chaîne de connexion : le serveur MCP d'Aspire ne donne aucune valeur de variable d'environnement.
- **Partie 6.** Le fichier est versionné et lu par toute l'équipe ; le mot de passe reste dans les user-secrets de chacun, et la variable n'existe que dans le terminal qui lance Copilot. Sans `tools`, le serveur `aspire` proposerait aussi `execute_resource_command`, qui arrête, redémarre ou reconstruit une ressource.

## Rattraper ce lab

**Prérequis :** lab 3.2 terminé ou rattrapé ; Docker lancé ; CLI Aspire 13.6.5 installée.

Les fichiers copiés remplacent les vôtres : partez de `main`, propre et à jour. Sous Windows, lancez ces commandes dans Git Bash. À la racine de MiniBank, en remplaçant le chemin par celui du dossier de ce lab :

```bash
CORRECTION="<chemin du dossier du lab 3.3>/correction"
git switch main && git pull

git switch -c feat/8-comptes-postgresql
cp -R "$CORRECTION/issue-8/." .
git rm -q src/MiniBank.Accounts/Data/InMemoryAccountStore.cs
git status --short                       # seuls les fichiers du lot, et la suppression
dotnet tool restore
dotnet build MiniBank.slnx
dotnet test --solution MiniBank.slnx     # le test de bout en bout démarre PostgreSQL
git add -A
git commit -m "feat(accounts): comptes persistés dans PostgreSQL"
git push -u origin feat/8-comptes-postgresql
gh pr create --title "feat(accounts): comptes persistés dans PostgreSQL" --body "Correction du lab 3.3 appliquée.

Closes #8"
gh pr checks --watch                     # build-test au vert ; si aucun check n'est encore listé, relancez après quelques secondes
gh pr merge --squash --delete-branch
git switch main && git pull
```

Pour utiliser le serveur MCP PostgreSQL ensuite : lancez l'application une fois (`dotnet run --project src/MiniBank.AppHost`), puis suivez l'étape 4.2 du README pour donner le mot de passe à votre session.

Une correction copiée vous permet de suivre la suite ; elle ne valide pas ce lab.
