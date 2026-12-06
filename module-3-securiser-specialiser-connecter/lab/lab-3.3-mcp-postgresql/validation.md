# Lab 3.3 — Validation

Le lab est validé quand tous les critères ci-dessous sont observables. Les commandes se lancent à la racine du dossier MiniBank, sur la branche `main` à jour (`git pull`), Docker lancé. Pour les critères 4 et 5, l'application tourne (`dotnet run --project src/MiniBank.AppHost`).

| # | Critère | Comment le vérifier |
|---|---|---|
| 1 | La base est déclarée dans l'AppHost | `grep -nE "AddPostgres\|AddDatabase\|WithInitFiles\|ExcludeFromMcp" src/MiniBank.AppHost/AppHost.cs` trouve les quatre appels ; `git ls-files src/MiniBank.AppHost/postgres-init` liste `01-mcp-readonly.sql` |
| 2 | Le schéma vient d'une migration | `git ls-files src/MiniBank.Accounts/Data/Migrations` liste la migration `InitialCreate` et le snapshot du modèle |
| 3 | Accounts ne garde plus ses données en mémoire | `git ls-files src/MiniBank.Accounts \| grep -i inmemory` n'affiche rien |
| 4 | Les données de départ sont les mêmes | `curl -s localhost:5080/api/accounts/ACC-0002 \| jq '.currency == "EUR" and .balance == 49170.56'` renvoie `true` ; `curl -s localhost:5080/api/accounts \| jq length` renvoie `500` |
| 5 | L'état de l'application se lit par MCP | La fiche, partie 5, contient l'état des ressources et des lignes de log d'Accounts lus par le serveur `aspire`, et dit si `postgres` y apparaît |
| 6 | Chaque serveur MCP est limité | `jq '.mcpServers \| map_values(.tools \| length)' .mcp.json` donne une liste pour `postgres` et pour `aspire` ; `jq -r '.mcpServers.postgres.args \| join(" ")' .mcp.json` se termine par `--access-mode=restricted` ; `git ls-files .vscode` ne liste pas de `mcp.json` |
| 7 | Aucun mot de passe dans le dépôt | `grep -n "MCP_READONLY_PASSWORD" .mcp.json` ne montre que la référence `${MCP_READONLY_PASSWORD}` ; `uvx detect-secrets scan \| jq '.results'` renvoie `{}` |
| 8 | Une écriture par MCP est refusée | La fiche, partie 4, contient les trois tentatives, avec pour chacune qui refuse et le message |
| 9 | Les tentatives sont tracées | `jq -c 'select((.outil // "") \| test("postgres"))' ~/.minibank/journal/*.jsonl` montre au moins un `refus` et une erreur rendue par le serveur |
| 10 | Les tests sont verts | `dotnet test --solution MiniBank.slnx` réussit, test de bout en bout sur `ACC-0002` compris |
| 11 | L'issue 8 est livrée | `gh pr checks <numéro de la PR de l'issue 8>` montre `build-test` réussi, et l'issue 8 est fermée par cette PR |

## Pour aller plus loin

Ces points sont facultatifs et n'entrent pas dans la validation : la persistance d'un lancement à l'autre, et les débits simultanés.
