---
name: verification-minibank
description: Repères pour vérifier MiniBank lancé par les serveurs MCP de l'équipe (postgres, aspire, playwright) - adresses, valeurs de référence, outil à employer pour chaque question, format du rapport. À utiliser pour contrôler des données, une ressource, des logs, des traces ou un écran de MiniBank en cours d'exécution.
---
# Vérifier MiniBank par MCP

## Les adresses

| Quoi | Adresse | Qui y va |
|---|---|---|
| Gateway : API et ancien frontend | http://localhost:5080 (ancien frontend : `/#!/accounts/<id>`, `/#!/transfer`) | Agent et humain |
| Nouveau frontend (`ng serve`) | http://localhost:4200 (`/accounts/<id>`, `/transfer`) | Agent et humain |
| Tableau de bord Aspire | http://localhost:15080 | L'humain seulement : l'agent passe par le serveur MCP `aspire` |
| PostgreSQL | `localhost:55432`, base `accountsdb` | L'agent par le serveur MCP `postgres`, avec le rôle `mcp_readonly` |

## Les valeurs de référence

Ce sont les données de départ, recréées à chaque lancement de l'AppHost :

- 500 comptes, de `ACC-0001` à `ACC-0500`.
- `ACC-0002` : client `CUS-002`, devise `EUR`, solde initial 49 170,56, ouvert le 31 janvier 2019.
- `ACC-9999` n'existe pas : l'API répond 404.
- Chaque compte a un mouvement « Solde d'ouverture » à sa création.

Tout autre attendu vient de l'issue, du plan validé ou du code : cite d'où il vient.

## Quel serveur, pour quelle question

| Question | Serveur et outils | Bon usage |
|---|---|---|
| Quelles tables, colonnes, index, contraintes ? | `postgres` : `list_objects`, `get_object_details` | Avant toute requête : on ne devine pas un nom de colonne |
| Quelles données ? | `postgres` : `execute_sql` | Une seule requête `SELECT` par appel, avec `LIMIT` ; les noms sont en snake_case (`accounts`, `customers`, `movements`) |
| Une ressource tourne-t-elle ? Est-elle saine ? | `aspire` : `list_resources` | Avec plusieurs AppHost lancés, `list_apphosts` puis `select_apphost` d'abord |
| Pourquoi une requête a-t-elle échoué ? | `aspire` : `list_structured_logs`, `list_traces`, `list_trace_structured_logs` | Les logs d'une trace plutôt que toute la console |
| Que montre un écran ? Que dit-il à un lecteur d'écran ? | `playwright` : `browser_navigate`, puis `browser_snapshot` | L'arbre d'accessibilité, pas la capture d'écran |
| Un parcours fonctionne-t-il ? | `playwright` : `browser_fill_form`, `browser_click`, `browser_wait_for` | Par les rôles et les libellés de l'arbre ; attendre un texte, pas une durée |
| La page a-t-elle une erreur cachée ? | `playwright` : `browser_console_messages`, `browser_network_requests` | Les codes HTTP des appels `/api/...` |

## Ce que les serveurs ne donnent pas, volontairement

- **Aucune écriture en base** : le rôle `mcp_readonly` n'a que `SELECT`, le serveur est en mode `restricted`, et le hook de l'agent refuse ce qui n'est pas une lecture.
- **Aucune commande sur les ressources** : arrêter ou redémarrer une ressource se fait par l'humain, dans le tableau de bord. Pour vérifier un état d'erreur, demande-le-lui, puis observe.
- **Aucune valeur de variable d'environnement** : le serveur `aspire` les masque, et la ressource `postgres` lui est cachée.
- **Aucune autre origine** que les deux frontends de MiniBank dans le navigateur.

## Le rapport

Un tableau, une ligne par vérification :

| # | Vérification | Attendu, et sa source | Observé | Serveur et outil | Verdict |
|---|---|---|---|---|---|

Le verdict est « conforme », « écart » ou « non vérifié », avec la raison. Termine par une ligne : « Tout est conforme », ou « Écarts : … », ou « Non vérifié : … ».
