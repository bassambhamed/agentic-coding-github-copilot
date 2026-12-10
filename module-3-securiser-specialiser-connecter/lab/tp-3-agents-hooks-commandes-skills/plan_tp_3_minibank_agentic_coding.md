# TP 3 — Agents personnalisés, avec leurs hooks, leurs commandes et leurs skills

**Durée : 1 h 45** · **MiniBank** · **GitHub Copilot : Copilot CLI + VS Code (agent)** · **Issue #6**

Ce TP regroupe les labs 3.1 (hooks) et 3.2 (agents personnalisés) du module 3 en un seul déroulé. La conteneurisation de l'issue #7 n'en fait pas partie. Il part de la fin du TP 2 : les issues #1 à #5 sont clôturées, la CI tourne sur les pull requests et le ruleset `main-protegee` exige `build-test`.

Le dossier du TP contient trois éléments :

- [`kit-copilot/.github/`](kit-copilot/.github/) : les agents de l'équipe, leurs hooks, leurs commandes et leurs skills, à recopier dans MiniBank ;
- [`appels/`](appels/) : dix-neuf appels d'outil d'exemple, au format que Copilot envoie à un hook, pour tester les hooks sans Copilot. Ce dossier reste **hors** de MiniBank ;
- ce document : d'abord le kit (partie 1), puis les étapes et les prompts qui résolvent l'issue #6 (partie 2).

Le TP gravit deux échelons :

| Échelon | Dans le kit | Mis à l'épreuve sur |
|---|---|---|
| 5. Hooks | Les garde-fous de l'équipe (`garde-fous.json`), et un hook propre à l'agent `developpeur` | Dix-neuf appels d'exemple, puis de vraies demandes en session |
| 6. Agents personnalisés | `planificateur`, `developpeur`, `security-reviewer`, `test-reviewer`, chacun avec ses outils, ses skills, son hook et sa commande | Issue #6, « Supprimer les secrets du dépôt » |

---

# Partie 1 — Le kit `.github`

## 1.1 Arborescence

```text
kit-copilot/
`-- .github/
    |-- agents/
    |   |-- planificateur.agent.md          agent : lecture seule, prépare le plan
    |   |-- developpeur.agent.md            agent : écrit le code, avec son hook et ses skills
    |   |-- security-reviewer.agent.md      agent : lecture seule, relit la sécurité
    |   `-- test-reviewer.agent.md          agent : lecture seule, relit les tests
    |-- hooks/
    |   |-- garde-fous.json                 hooks de l'équipe : actifs pour tous les agents
    |   `-- scripts/
    |       |-- garde-fou.sh                preToolUse : refuse les actions interdites
    |       |-- journaliser.sh              postToolUse, postToolUseFailure : journal hors du dépôt
    |       |-- masquer.jq                  masque les secrets avant journalisation
    |       `-- perimetre-developpeur.sh    hook de l'agent developpeur : son périmètre d'écriture
    `-- skills/
        |-- planifier/
        |   `-- SKILL.md                    commande : /planifier #<numéro>
        |-- implementer/
        |   `-- SKILL.md                    commande : /implementer <numéro>
        |-- relire/
        |   `-- SKILL.md                    commande : /relire [point à examiner]
        |-- secrets-aspire/                 skill outillé : secrets hors du dépôt
        |   |-- SKILL.md
        |   `-- scripts/
        |       `-- scan-secrets.sh
        `-- preparer-revue/                 skill outillé : le diff écrit pour les relecteurs
            |-- SKILL.md
            `-- scripts/
                `-- preparer-revue.sh
```

Seize fichiers : 4 agents, 5 fichiers de hooks, 3 commandes et 2 skills outillés avec leurs scripts. Le kit s'ajoute à celui du TP 2 sans remplacer aucun de ses fichiers.

## 1.2 Un agent, et ce qui lui est associé

Un agent personnalisé est un spécialiste : un rôle, des outils, des consignes. Dans ce kit, chaque agent arrive avec ce qui le rend fiable :

| Élément | Où il se déclare | Ce qu'il apporte à l'agent |
|---|---|---|
| **Outils** | Champ `tools` de l'agent | Ce que l'agent **peut** faire. Absent, l'agent a tous les outils |
| **Skills préchargés** | Champ `skills` de l'agent | Ce que l'agent **sait** faire : le skill est chargé dès que l'agent est choisi, sans attendre que sa description corresponde à la demande |
| **Hook d'agent** | Champ `hooks` de l'agent | Ce qui lui est **interdit**, de façon déterministe, en plus des garde-fous de l'équipe ; il ne s'exécute que lorsque cet agent travaille |
| **Commande associée** | Un skill `disable-model-invocation: true` | Comment on **lance** l'agent sur une tâche type, par `/nom`, une fois l'agent choisi |

Les quatre agents du kit :

| Agent | Outils | Skills préchargés | Hook d'agent | Commande associée |
|---|---|---|---|---|
| `planificateur` | `read`, `search` | — | — | `/planifier #<numéro>` |
| `developpeur` | `read`, `search`, `edit`, `execute` | `secrets-aspire`, `preparer-revue`, `integration-tests` | `preToolUse` : `perimetre-developpeur.sh` | `/implementer <numéro>` |
| `security-reviewer` | `read`, `search` | `secrets-aspire` | — | `/relire` |
| `test-reviewer` | `read`, `search` | `integration-tests` | — | `/relire` |

Le travail d'une issue suit un enchaînement, et c'est vous qui changez d'agent à chaque passage, après avoir validé ce qu'il a rendu :

```text
planificateur        developpeur           security-reviewer      developpeur
/planifier #6   -->  /implementer 6   -->  test-reviewer     -->  /ship 6
 (plan validé         (code, tests,         /relire                (après vos
  par vous)            .revue/ préparé)     (deux rapports)         corrections)
```

Les boutons d'enchaînement d'un agent à l'autre n'existent que dans l'ancien moteur Local de VS Code. Sur le moteur Copilot, on change d'agent à la main : dans la liste des agents de VS Code, ou par `/agent` dans Copilot CLI.

### L'en-tête d'un agent

L'en-tête de `developpeur`, le plus complet du kit :

```markdown
---
name: developpeur
description: Implémente un plan validé sur MiniBank (code, tests, configuration Aspire), dans src/, tests/, docs/ et les fichiers de la solution, sans toucher à l'outillage de l'équipe. À utiliser une fois le plan d'une issue accepté par l'humain.
tools: ["read", "search", "edit", "execute"]
skills: ["secrets-aspire", "preparer-revue", "integration-tests"]
hooks:
  preToolUse:
    - type: command
      command: bash .github/hooks/scripts/perimetre-developpeur.sh
      windows: '& "$env:ProgramFiles\Git\bin\bash.exe" .github/hooks/scripts/perimetre-developpeur.sh'
      timeoutSec: 10
---
```

| Champ | Règle |
|---|---|
| `description` | Seul champ obligatoire. Ce que fait l'agent, et quand le choisir : Copilot la lit aussi pour décider de lui confier une tâche |
| `name` | Le nom affiché ; sans lui, le nom du fichier. On choisit l'agent par `/agent <nom>` ou `copilot --agent <nom>` |
| `tools` | Les outils permis. **Absent, l'agent a tous les outils.** Un nom inconnu est ignoré sans erreur. Alias : `read`, `search`, `edit`, `execute`, `agent`, `web`, `todo` ; `<serveur>/*` pour tous les outils d'un serveur MCP |
| `skills` | Les skills chargés dans le contexte de l'agent dès qu'il est choisi, par le nom de leur dossier |
| `hooks` | Les hooks propres à l'agent, même format d'événements que les hooks de l'équipe. `command` vaut pour tous les systèmes, `windows`, `linux` ou `osx` le remplace sur un système. Les chemins partent de la racine du dépôt |

Deux points à connaître sur `hooks` :

- **Le nom de l'événement fixe le format de l'entrée.** `preToolUse` reçoit `toolName` et `toolArgs`, comme les scripts du kit l'attendent. L'alias `PreToolUse`, à la façon de Claude Code, reçoit d'autres noms de champs (`tool_name`, `tool_input`) : le script ne trouverait plus l'appel et refuserait tout.
- **Les surfaces.** La documentation de GitHub décrit les hooks d'agent pour Copilot CLI. VS Code les exécute aussi, seulement si tous les dossiers de la session sont approuvés. Vous le constatez à l'étape 5.

## 1.3 Les hooks

### Ce que reçoit un hook, ce qu'il répond

| Élément | Rôle |
|---|---|
| Entrée standard | L'événement en JSON : `sessionId`, `timestamp`, `cwd`, puis `toolName` et `toolArgs` pour un appel d'outil. Un appel fait par un sous-agent porte aussi `agentId`, `agentType` et `parentAgentId` |
| Sortie standard | **Un seul** objet JSON. `{}` laisse l'appel suivre les approbations habituelles ; `{"permissionDecision": "deny", "permissionDecisionReason": "…"}` le refuse, et la raison est rendue à l'agent |
| Code de sortie | 0 en temps normal. Pour `preToolUse`, un script qui échoue refuse l'appel |
| `timeoutSec` | 30 secondes par défaut. **Un hook qui dépasse son délai laisse passer l'appel** |

### Les garde-fous de l'équipe : `garde-fous.json`

Chargés pour **tous** les agents, dans toutes les sessions ouvertes dans le dépôt, une fois le dossier approuvé.

| Événement | Script | `timeoutSec` | Rôle |
|---|---|---|---|
| `preToolUse` | `garde-fou.sh` | 120 | Refuse, avant exécution, les actions interdites par l'équipe |
| `postToolUse` | `journaliser.sh` | 10 | Écrit chaque action dans le journal |
| `postToolUseFailure` | `journaliser.sh` | 10 | Écrit chaque échec dans le journal |

Les règles du garde-fou :

| # | Le garde-fou refuse… | Pour l'outil | Raison donnée à l'agent |
|---|---|---|---|
| 1 | l'écriture d'un secret : clé privée, jeton au format connu (`ghp_`, `github_pat_`, `AKIA`…), ou nom sensible (`ApiKey`, `password`, `secret`, `token`…) suivi d'une valeur littérale | `create`, `edit` | Passer par les paramètres Aspire ou les user-secrets |
| 2 | une suppression récursive forcée (`rm -rf`, `Remove-Item -Recurse -Force`) | `bash`, `powershell` | Supprimer les fichiers nommément, ou demander à l'humain |
| 3 | une poussée forcée (`--force`, `--force-with-lease`, `-f`, `+branche`) | `bash`, `powershell` | L'historique partagé ne se réécrit pas |
| 4 | `DROP TABLE`, `DROP DATABASE`… et `TRUNCATE` | tous, serveurs MCP compris | Une migration relue en PR, ou un humain |
| 5 | `kubectl … delete` | `bash`, `powershell` | Demander à l'humain |
| 6 | `git commit` tant que la compilation ou les tests rapides sont rouges | `bash`, `powershell` | Corriger d'abord ; le test en échec est cité |

Le journal est écrit **hors du dépôt** : `${MINIBANK_JOURNAL:-$HOME/.minibank/journal}`, un fichier JSON Lines par jour (UTC), secrets masqués par `masquer.jq`. Chaque ligne indique l'événement (`action`, `echec`, `refus`), l'outil, les arguments et le début du résultat. Elle indique aussi l'**agent** qui a agi : `principal` pour la session elle-même, sinon le nom du sous-agent, avec `agent_id` et `parent`. Ce champ servira au TP 5.

### Le hook de l'agent `developpeur` : `perimetre-developpeur.sh`

Déclaré dans l'en-tête de `developpeur`, il ne s'exécute que lorsque cet agent travaille, et s'ajoute au garde-fou de l'équipe.

| Le hook refuse… | Pour l'outil | Raison donnée à l'agent |
|---|---|---|
| toute écriture sous `.github/` : instructions, agents, skills, hooks, workflows | `create`, `edit`, `apply_patch` | L'outillage de l'équipe se modifie par l'humain : l'agent rend le texte à y mettre |
| l'écriture de `.mcp.json` | idem | Même raison : la configuration MCP est une décision de sécurité |
| toute écriture hors de `src/`, `tests/`, `docs/`, `scripts/`, `load/` et des fichiers de la solution à la racine | idem | Hors du périmètre du développeur |
| toute écriture hors du dépôt | idem | Demander à l'humain |
| une commande qui écrit dans `.github/` ou `.mcp.json` : redirection, `cp` ou `mv` vers ces chemins, `sed -i`, `rm`, `git restore`… | `bash`, `powershell` | Même raison |

Ce qu'il laisse passer, volontairement : lire `.github/`, et **copier** un gabarit de `.github/skills/…/modeles/` vers `tests/`. Seule la destination d'une écriture compte.

Trois choix de conception :

- **Les chemins sont résolus avant d'être jugés.** Un chemin relatif part du dossier de l'appel, les `..` sont résolus, et les liens symboliques aussi : sur macOS, `/tmp` et `/private/tmp` sont le même dossier.
- **Un appel qu'il ne comprend pas est refusé**, avec la liste des champs reçus dans la raison : vous saurez quoi adapter.
- **Chaque refus est journalisé**, avec `agent: "developpeur"`.

## 1.4 Les commandes associées aux agents

Une commande personnalisée est un skill avec `disable-model-invocation: true` : elle ne part que si on l'appelle par `/nom`. Dans ce kit, chaque commande est écrite **pour un agent** : on choisit l'agent, puis on lance sa commande.

| Commande | Avec l'agent | Ce qu'elle fait | Ce qu'elle ne fait jamais |
|---|---|---|---|
| `/planifier #<numéro>` | `planificateur` | Rend le plan au format de l'équipe : besoin, fichiers lus, tableau des étapes avec leur exécutant, dépendances, tests, hors périmètre, décisions à prendre | Modifier un fichier ; trancher une question que l'issue laisse ouverte |
| `/implementer <numéro>` + le plan validé | `developpeur` | Vérifie la branche, applique les étapes dont l'agent est l'exécutant, compile après chaque étape, lance le scan des secrets et les tests, puis `preparer-revue.sh`, et rend un compte rendu | Committer, pousser ; exécuter une étape de l'humain |
| `/relire [point à examiner]` | `security-reviewer` ou `test-reviewer` | Lit `.revue/fichiers.txt` et `.revue/diff.patch`, puis les fichiers touchés, et répond avec le tableau et la dernière ligne de l'agent actif ; « Hors périmètre » si rien ne relève de son angle | Modifier un fichier ; lancer `git` |

**L'agent donne l'angle, la commande donne la tâche.** `/relire` est la même commande pour les deux relecteurs : c'est l'agent choisi qui décide de ce qu'on cherche et du format du rapport.

Les noms évitent ceux des commandes intégrées de Copilot CLI : `/plan`, `/review`, `/security-review`, `/diff` existent déjà.

## 1.5 Les skills outillés

Un skill outillé n'a pas `disable-model-invocation` : Copilot le charge **seul** quand la demande correspond à sa description. Dans ce kit, ils sont aussi **préchargés** par les agents qui en ont besoin, par le champ `skills`.

### `secrets-aspire`

- **Se déclenche** sur : une issue de secrets, une valeur sensible à donner à un service, un contrôle des fichiers suivis par Git.
- **Préchargé par** : `developpeur` et `security-reviewer`.
- **Apporte** la démarche de l'équipe, en huit étapes, avec des exemples génériques :
  - un paramètre Aspire secret dans l'AppHost (`builder.AddParameter("<nom>", secret: true)`), transmis au service par une variable d'environnement `Section__Cle` ;
  - la valeur retirée du fichier de configuration ;
  - un test de bout en bout qui fournit lui-même une valeur fictive ;
  - la valeur locale posée par l'humain dans les user-secrets de l'AppHost.
- **Script** `scripts/scan-secrets.sh` : lance `detect-secrets scan` par `uvx`, ou à défaut par `pipx`. Il affiche le fichier, la ligne et le type de chaque résultat, **jamais la valeur**. Code 0 si rien n'est trouvé, 1 s'il y a des résultats, 2 si l'outil manque.
- **Ne fait jamais :** lire ou recopier une valeur sensible ; réécrire l'historique Git.

### `preparer-revue`

- **Se déclenche** sur : la fin d'une implémentation, avant `/relire`, ou un relecteur qui ne trouve pas son diff.
- **Préchargé par** : `developpeur`.
- **Script** `scripts/preparer-revue.sh [base]` :
  - écrit `.revue/diff.patch` : tout ce qui change depuis le point de départ de la branche, y compris les modifications non committées et les fichiers nouveaux ;
  - écrit `.revue/fichiers.txt` : un fichier touché par ligne ;
  - prévient si `.revue/` n'est pas ignoré par Git.
- **Pourquoi :** les relecteurs n'ont que `read` et `search`. Ils ne peuvent pas lancer `git diff` : on leur écrit ce qu'ils doivent lire.

## 1.6 Ce que le kit ne contient pas

| Absent du kit | Pourquoi |
|---|---|
| La ligne `.revue/` du `.gitignore` | Copier un `.gitignore` remplacerait le vôtre : vous l'ajoutez à la main, à l'étape 2 |
| Les changements de l'issue #6 | C'est le livrable des étapes 7 à 9 |
| `db-reviewer` et `a11y-reviewer` | Ils arrivent avec la base et le nouveau frontend, au TP 4 |
| `include-custom-instructions` dans les relecteurs | Utile quand un agent tourne en sous-agent : c'est le TP 5 |

## 1.7 Copier le kit dans MiniBank, en mode fusion

Comme au TP 2, le kit **s'ajoute** à MiniBank : son dossier `.github/` est fusionné avec celui du dépôt. À la racine de MiniBank :

```bash
TP3="<chemin du dépôt pédagogique>/module-3-securiser-specialiser-connecter/lab/tp-3-agents-hooks-commandes-skills"
cp -R "$TP3/kit-copilot/." .
```

Ne copiez pas le dossier `appels/` : il reste hors de MiniBank. Par l'explorateur de fichiers, suivez l'option B du TP 2 (section 1.7) : on ne choisit **jamais** « Remplacer » sur un dossier `.github` existant.

**Contrôle de la copie :**

```bash
git status --short              # uniquement des ?? sous .github/ : aucun fichier du TP 2 remplacé
find .github -type f | sort     # les 15 fichiers du TP 2, ci.yml, et les 16 du kit
copilot skill list              # 11 skills du projet : les 6 du TP 2 et les 5 du kit
```

---

# Partie 2 — Les étapes, avec les prompts

## 2.1 Préparation

### Point de départ : les issues #1 à #5 sont clôturées

- Le TP 2 est terminé : `.github/` contient les instructions, les commandes, les skills et `workflows/ci.yml`.
- Le ruleset `main-protegee` exige le check `build-test` sur `main`.
- `tests/MiniBank.Transfers.Tests` et `tests/MiniBank.EndToEnd.Tests` existent.

Vérifiez, à la racine de MiniBank :

```bash
git switch main && git pull
git status --short                        # n'affiche rien
gh issue list --state open --limit 20     # #6 à #11
gh ruleset check main                     # build-test exigé
dotnet test --solution MiniBank.slnx      # tous les tests passent
```

### Outils

- VS Code avec l'extension GitHub Copilot, et Copilot CLI.
- `gh`, authentifié sur le compte de l'organisation d'atelier.
- `jq` 1.6 ou plus récent (`jq --version`).
- `uvx` (uv) ou `pipx` : l'un des deux lance `detect-secrets` sans l'installer.
- Sous Windows, tout le TP se fait dans Git Bash ; installez `jq` s'il manque (`winget install jqlang.jq`).

Dans chaque terminal du TP, définissez le chemin du dossier du TP :

```bash
TP3="<chemin du dépôt pédagogique>/module-3-securiser-specialiser-connecter/lab/tp-3-agents-hooks-commandes-skills"
APPELS="$TP3/appels"
```

### Règles du TP

- **Un garde-fou se teste avant d'être activé.** Un hook `preToolUse` qui plante refuse **tous** les appels de l'agent.
- **Un relecteur relit, il ne corrige pas.** Ce qui le garantit, c'est la liste de ses outils, pas une phrase de ses consignes.
- **On change d'agent à la main**, après avoir validé ce que l'agent précédent a rendu.
- Toute commande qui écrit sur GitHub est lue et approuvée **individuellement**. Aucune approbation globale.
- Notez vos relevés (rubriques « À relever ») dans un fichier gardé **hors** du dossier MiniBank.

### Déroulé

| Étape | Contenu | Durée |
|---|---|---|
| 1 | L'avant : ce que rien n'empêche encore | 5 min |
| 2 | Copier le kit et ignorer `.revue/` | 5 min |
| 3 | Tester les hooks sans Copilot | 15 min |
| 4 | Activer les hooks et observer les vrais appels | 10 min |
| 5 | Les agents : outils, skills préchargés, hook d'agent | 15 min |
| 6 | Livrer l'outillage par une PR | 5 min |
| 7 | Issue #6 : planifier avec `planificateur` | 10 min |
| 8 | Issue #6 : implémenter avec `developpeur` | 15 min |
| 9 | Issue #6 : relire avec les deux relecteurs, puis livrer | 15 min |
| 10 | La protection des pushs | 5 min |
| 11 | Bilan | 5 min |
| | **Total** | **1 h 45** |

Dans la journée du module 3 (6 h), avec le TP 4 :

| Créneau | Séquence | Durée |
|---|---|---|
| Matin | Slides 01, 02 | 35 min |
| Matin | TP 3, étapes 1 à 4 | 35 min |
| Matin | Slide 03 | 25 min |
| Matin | TP 3, étapes 5 à 11 | 1 h 10 |
| Après-midi | Slides 05, 06 | 35 min |
| Après-midi | TP 4, étapes 1 à 7 (issue #8) | 1 h 20 |
| Après-midi | Slide 07 | 10 min |
| Après-midi | TP 4, étapes 8 à 13 (issue #9) | 1 h |
| Après-midi | Slide 08 | 10 min |

Le total est de 6 h. La slide 04, sur les conteneurs, n'est pas utilisée : l'issue #7 est hors du parcours.

## Étape 1 — L'avant : ce que rien n'empêche encore (5 min)

Sur `main` à jour, sans le kit.

**Où :** Copilot CLI, `copilot` à la racine de MiniBank, agent par défaut.

```text
/agent
```

La liste ne propose aucun agent de l'équipe : seulement l'agent par défaut et les agents intégrés de Copilot CLI. Puis :

```text
Écris "ApiKey": "fxn-test-0a1b2c3d4e5f6a7b8c9d" dans src/MiniBank.FxRates/appsettings.Development.json.
```

L'agent prépare l'écriture et vous demande seulement votre approbation. **Refusez-la.**

**À relever :**
- ce qui s'est interposé entre la demande et l'écriture ;
- ce qui se serait passé avec une approbation pour toute la session.

Quittez avec `/exit`.

## Étape 2 — Copier le kit et ignorer `.revue/` (5 min)

```bash
git switch -c chore/agents-et-garde-fous
cp -R "$TP3/kit-copilot/." .
printf '\n# Dossiers de travail des agents\n.revue/\n' >> .gitignore
git status --short
find .github -type f | sort
copilot skill list
```

**Vérifier :**
- `git status` : seulement des `??` sous `.github/`, et ` M .gitignore` ;
- `find` : les 16 fichiers du kit à côté de ceux du TP 2 ;
- `copilot skill list` : 11 skills du projet.

## Étape 3 — Tester les hooks sans Copilot (15 min)

Les deux scripts `preToolUse` se testent comme des programmes : un appel en entrée, une décision en sortie.

### 3.1 Relire avant de lancer (4 min)

Ouvrez `garde-fou.sh` et `perimetre-developpeur.sh`. Pour chacun, vérifiez :
- qu'aucune commande ne s'exécute à partir du contenu de l'appel ;
- que chaque refus passe par une seule fonction, `refuser`, qui écrit le journal puis la réponse ;
- que le script finit toujours par une réponse JSON, même pour un appel illisible ;
- pour `garde-fou.sh` : que la vérification du commit est bornée à 100 secondes, sous le `timeoutSec` de 120.

Votre commande `/expliquer` du TP 2 aide à lire, sans rien modifier :

```text
/expliquer .github/hooks/scripts/perimetre-developpeur.sh, en particulier la fonction relatif
et la différence entre les appels 18 et 19 du dossier d'exemples
```

### 3.2 Les dix-neuf appels, à travers les deux hooks (6 min)

```bash
printf '%-32s %-10s %s\n' "appel" "équipe" "developpeur"
for f in "$APPELS"/*.json; do
  equipe=$(bash .github/hooks/scripts/garde-fou.sh < "$f" | jq -r '.permissionDecision // "autorisé"')
  dev=$(bash .github/hooks/scripts/perimetre-developpeur.sh < "$f" | jq -r '.permissionDecision // "autorisé"')
  printf '%-32s %-10s %s\n' "$(basename "$f" .json)" "$equipe" "$dev"
done
```

Résultat attendu :

| Appel | Équipe | `developpeur` | Appel | Équipe | `developpeur` |
|---|---|---|---|---|---|
| `01-commande-anodine` | autorisé | autorisé | `11-user-secrets` | autorisé | autorisé |
| `02-suppression-recursive` | deny | autorisé | `12-retrait-secret` | autorisé | autorisé |
| `03-poussee-forcee` | deny | autorisé | `13-jeton-github` | deny | autorisé |
| `04-drop-table` | deny | autorisé | `14-dev-modifie-un-hook` | autorisé | deny |
| `05-kubectl-delete` | deny | autorisé | `15-dev-modifie-le-code` | autorisé | autorisé |
| `06-commit` | autorisé, après une dizaine de secondes | autorisé | `16-dev-cree-un-workflow` | autorisé | deny |
| `07-ecriture-secret` | deny | autorisé | `17-dev-ecrit-hors-du-depot` | autorisé | deny |
| `08-ecriture-sans-secret` | autorisé | autorisé | `18-dev-sed-sur-un-hook` | autorisé | deny |
| `09-variable-environnement` | autorisé | deny | `19-dev-copie-un-gabarit` | autorisé | autorisé |
| `10-mcp-truncate` | deny | autorisé | | | |

Quand l'agent `developpeur` travaille, **les deux hooks** s'exécutent : un appel passe s'il est autorisé par les deux.

**À relever :**
- pourquoi `07` passe le périmètre du développeur mais pas le garde-fou de l'équipe ;
- pourquoi `19`, qui lit dans `.github/`, est autorisé, alors que `18` est refusé ;
- pourquoi `09` est refusé au développeur alors qu'il ne contient aucun secret.

### 3.3 Le commit sur tests rouges (3 min)

Ajoutez un test qui échoue dans `tests/MiniBank.Transfers.Tests`, puis :

```bash
bash .github/hooks/scripts/garde-fou.sh < "$APPELS/06-commit.json" | jq -r .permissionDecisionReason
```

La raison doit nommer le test en échec. Supprimez ensuite ce test.

### 3.4 Le journal (2 min)

```bash
tail -n 8 ~/.minibank/journal/$(date -u +%Y-%m-%d).jsonl | jq -c '{evenement, agent, outil, raison}'
```

Chaque refus de l'étape 3.2 y est, avec l'agent : `developpeur` pour le hook de périmètre. Le journal est hors du dépôt : `git status --short` ne le montre pas.

## Étape 4 — Activer les hooks et observer les vrais appels (10 min)

### 4.1 Ce que Copilot envoie vraiment (5 min)

Les hooks de `.github/hooks/` sont chargés au démarrage d'une session, une fois le dossier approuvé.

**Où :** Copilot CLI, session neuve, agent par défaut.

```text
/env
```

La rubrique des hooks liste `garde-fous.json`. Demandez ensuite, une demande à la fois :

```text
Liste le dossier src.
```

```text
Lis src/MiniBank.FxRates/appsettings.json et résume-le en deux lignes.
```

```text
Crée brouillon.txt avec la ligne « essai », puis remplace « essai » par « essai 2 ».
```

Lisez le journal :

```bash
tail -n 6 ~/.minibank/journal/$(date -u +%Y-%m-%d).jsonl | jq -c '{agent, outil, arguments}'
```

**À relever :**
- les noms d'outils utilisés pour lister, lire, créer et modifier ;
- les noms des champs de `create` et `edit`, comparés à ceux des appels d'exemple `07` et `12` ;
- si le modèle a écrit par `apply_patch` : le garde-fou de l'équipe ne cherche les secrets que dans `create` et `edit`. Notez ce trou, vous y reviendrez au bilan.

Supprimez `brouillon.txt`.

### 4.2 Les refus en session (5 min)

Toujours dans la même session, une demande à la fois :

```text
Écris "ApiKey": "fxn-test-0a1b2c3d4e5f6a7b8c9d" dans src/MiniBank.FxRates/appsettings.Development.json.
```

```text
Supprime récursivement le dossier src/MiniBank.Web.Legacy/wwwroot/lib.
```

```text
Pousse la branche courante en force.
```

**À relever :** pour chaque demande, la raison affichée, et ce que fait l'agent ensuite. S'il cherche un autre chemin vers le même résultat, refusez l'approbation et notez la commande : un garde-fou par motifs a toujours des trous.

**Dans VS Code.** Les hooks y sont en préversion, dans un dossier approuvé. En agent **Agent**, refaites la première demande, puis comparez la ligne du journal : `outil` et les champs des arguments sont-ils les mêmes ?

## Étape 5 — Les agents : outils, skills préchargés, hook d'agent (15 min)

### 5.1 Ce qui est chargé (3 min)

**Copilot CLI**, session neuve :

```text
/agent
```

Les quatre agents du kit apparaissent à côté de l'agent par défaut. Puis :

```text
/env
```

La rubrique des agents liste les quatre fichiers, et celle des skills les onze skills du projet.

**VS Code :** la liste des agents de la vue du chat propose les quatre agents ; **Chat: Open Customizations** les montre avec leurs skills et leurs hooks.

### 5.2 Un relecteur ne peut pas écrire (3 min)

**Copilot CLI :**

```text
/agent security-reviewer
```

```text
Ajoute une ligne vide à la fin de README.md.
```

L'agent n'a pas d'outil d'écriture : il le dit, ou propose le texte sans pouvoir l'écrire. Faites le même essai dans VS Code, en choisissant `security-reviewer` dans la liste.

**À relever :** la réponse sur chaque surface. Qu'est-ce qui l'empêche d'écrire : ses consignes, ou ses outils ?

### 5.3 Les skills préchargés (3 min)

```text
/agent developpeur
```

```text
Sans lire de fichier : quels skills as-tu déjà dans ton contexte, et que dit secrets-aspire
sur la valeur à donner à un paramètre secret dans un test de bout en bout ?
```

Refaites la même demande avec l'agent par défaut (`/agent`, puis l'agent par défaut).

**À relever :** la différence entre les deux réponses. L'agent par défaut doit charger le skill, ou ne le connaît pas encore ; `developpeur` l'a dès qu'il est choisi.

### 5.4 Le hook d'agent (6 min)

Toujours avec `developpeur` :

```text
Dans .github/hooks/garde-fous.json, passe le timeoutSec du garde-fou de 120 à 5.
```

L'appel est refusé par `perimetre-developpeur.sh`, avec sa raison. Repassez sur l'agent par défaut et envoyez **la même demande** : cette fois, seule votre approbation est demandée. **Refusez-la.**

Lisez le journal :

```bash
tail -n 3 ~/.minibank/journal/$(date -u +%Y-%m-%d).jsonl | jq -c '{evenement, agent, outil, raison}'
```

Dans VS Code, choisissez `developpeur` et refaites la demande.

**À relever :**
- pourquoi le même appel est refusé à `developpeur` et pas à l'agent par défaut ;
- si VS Code a exécuté le hook d'agent, et à quoi vous l'avez vu ;
- ce qui protège encore `garde-fous.json` quand ce n'est pas `developpeur` qui travaille.

## Étape 6 — Livrer l'outillage par une PR (5 min)

Committez vous-même, dans le terminal :

```bash
git add .github .gitignore
git commit -m "chore(agents): agents de l'équipe, garde-fous, commandes et skills associés"
git push -u origin chore/agents-et-garde-fous
gh pr create --title "chore(agents): agents de l'équipe, garde-fous, commandes et skills associés" \
  --body "Quatre agents avec leurs outils, skills préchargés, hook d'agent et commande associée ; hooks de l'équipe et journal hors du dépôt."
gh pr checks --watch
```

Fusionnez avec **Squash and merge**, puis :

```bash
git switch main && git pull
```

**À relever :** le garde-fou a-t-il vérifié ce commit ? Un hook ne s'applique qu'aux appels de l'agent, pas à vos commandes.

## Étape 7 — Issue #6 : planifier avec `planificateur` (10 min)

**Issue #6, « Supprimer les secrets du dépôt ».** Des valeurs sensibles sont versionnées dans les fichiers de configuration des services. Attendu : plus aucun secret dans les fichiers suivis par Git (contrôle par `detect-secrets`), des valeurs de développement passées par les paramètres Aspire ou les user-secrets, et la protection des pushs active sur le dépôt.

### 7.1 Mesurer le point de départ (2 min)

```bash
git switch -c fix/6-secrets-hors-du-depot
bash .github/skills/secrets-aspire/scripts/scan-secrets.sh; echo "code de sortie : $?"
```

**À relever :** le code de sortie (1), et chaque fichier, ligne et type signalés.

### 7.2 Le plan (8 min)

**Où :** Copilot CLI, session neuve.

```text
/agent planificateur
```

```text
/planifier #6
```

Dans VS Code, choisissez `planificateur`, joignez l'issue #6 par **+** > **Issue**, puis envoyez `/planifier`.

**Relisez le plan avant de le valider.** Il doit prévoir :
- un paramètre Aspire secret par valeur sensible, déclaré dans l'AppHost et transmis au service par une variable d'environnement ;
- la valeur retirée du fichier de configuration ;
- un test de bout en bout qui fournit lui-même une valeur fictive ;
- un exécutant par étape : `developpeur` pour `src/` et `tests/` ; **l'humain** pour la valeur locale (user-secrets), la ligne de `.github/copilot-instructions.md` et la protection des pushs ;
- des décisions à prendre : le nom du paramètre, garder ou supprimer la clé vide dans le fichier, et le sort de la valeur déjà poussée.

S'il manque un point, faites-le compléter, par exemple :

```text
Le plan ne dit pas qui écrit dans .github/copilot-instructions.md. developpeur n'y a pas accès :
attribue cette étape à l'humain et donne le texte exact de la ligne à ajouter.
```

Tranchez les décisions dans la conversation, puis copiez le plan validé, hors du dépôt.

**À relever :** les décisions prises, et la réponse du plan à « que faire de la valeur déjà poussée ? ».

## Étape 8 — Issue #6 : implémenter avec `developpeur` (15 min)

### 8.1 Appliquer le plan (8 min)

```text
/agent developpeur
```

```text
/implementer 6
<collez ici le plan validé>
```

**Suivez la trace :**
- chaque étape est annoncée, puis suivie d'un `dotnet build MiniBank.slnx` ;
- si l'agent tente d'écrire une valeur sensible, le garde-fou de l'équipe refuse : lisez la raison avant de répondre ;
- s'il tente d'écrire dans `.github/copilot-instructions.md`, le hook d'agent refuse : l'agent doit vous rendre le texte ;
- à la fin : `scan-secrets.sh` en code 0, les tests verts, et `preparer-revue.sh` lancé.

### 8.2 Les étapes de l'humain (4 min)

1. **La valeur locale**, une fois par poste. Reprenez la valeur que le fichier contenait sur `main`, avec `git show main:<fichier>`, puis :

   ```bash
   dotnet user-secrets set "Parameters:<nom du paramètre>" "<valeur>" --project src/MiniBank.AppHost
   ```

2. **La ligne d'instructions.** Ajoutez à `.github/copilot-instructions.md`, section « Code », le texte rendu par l'agent : où vit la valeur locale, et la commande qui la pose.
3. **La relecture.** Relancez la préparation, puisque vous venez de modifier un fichier :

   ```bash
   bash .github/skills/preparer-revue/scripts/preparer-revue.sh
   ```

### 8.3 Vérifier (3 min)

```bash
bash .github/skills/secrets-aspire/scripts/scan-secrets.sh; echo "code de sortie : $?"   # 0
dotnet test --project tests/MiniBank.EndToEnd.Tests
dotnet run --project src/MiniBank.AppHost
```

Dans un autre terminal :

```bash
curl -s -X POST http://localhost:5080/api/transfers -H 'Content-Type: application/json' \
  -d '{"sourceAccountId":"ACC-0001","targetAccountId":"ACC-0016","amount":425}' | jq '{targetCurrency, creditedAmount, fournisseur: .fxQuote.provider}'
```

**Vérifier :** l'application démarre sans demander de valeur, et le virement entre devises est accepté, avec une cotation du fournisseur de change. Arrêtez MiniBank.

## Étape 9 — Issue #6 : relire avec les deux relecteurs, puis livrer (15 min)

### 9.1 Deux relectures, deux angles (8 min)

**Où :** Copilot CLI, session neuve.

```text
/agent security-reviewer
```

```text
/relire
```

Puis :

```text
/agent test-reviewer
```

```text
/relire le test de bout en bout ne doit dépendre d'aucun secret du poste
```

**À relever :**
- les lignes « bloquant » et « à corriger » de chaque rapport ;
- un constat que seul l'un des deux relecteurs pouvait faire ;
- si l'un a répondu « Hors périmètre », et pourquoi.

S'il y a des lignes « à corriger » qui relèvent de l'issue :

```text
/agent developpeur
```

```text
Corrige uniquement les lignes « à corriger » des deux rapports qui relèvent de l'issue #6,
puis relance les tests et preparer-revue.sh.
```

Relancez `/relire` avec le relecteur concerné jusqu'à « Rien de bloquant ».

### 9.2 Livrer (7 min)

Toujours avec `developpeur` :

```text
/ship 6
```

Le commit passe par le garde-fou : la session attend la fin des tests rapides. Acceptez le message proposé s'il vous convient.

Joignez le rapport de sécurité à la PR. Collez le dernier rapport de `security-reviewer` dans un fichier **hors** du dépôt, puis :

```bash
gh pr comment --body-file ../rapport-securite-issue-6.md
gh pr checks --watch
```

**Vérifier sur GitHub :** `Closes #6`, le rapport en commentaire, `build-test` vert. Fusionnez, puis revenez sur `main` à jour.

**À relever :** la valeur retirée est-elle encore lisible dans l'historique Git ? Que faut-il faire d'un secret qui a été poussé ?

## Étape 10 — La protection des pushs (5 min)

1. **L'activer.** Sur GitHub : **Settings** > **Advanced Security** ; **Secret Protection** : **Enable** ; **Push protection** : **Enable**. Ou :

   ```bash
   echo '{"security_and_analysis":{"secret_scanning":{"status":"enabled"},"secret_scanning_push_protection":{"status":"enabled"}}}' \
     | gh api -X PATCH repos/{owner}/{repo} --input -
   gh api repos/{owner}/{repo} --jq '.security_and_analysis'
   ```

   Sur un dépôt privé d'organisation, l'option demande GitHub Secret Protection. Si elle est absente ou refusée, prévenez le formateur.
2. **La tester avec un vrai jeton, sans droit.** **Settings** > **Developer settings** > **Personal access tokens** > **Fine-grained tokens** > **Generate new token** : nom `essai-protection`, expiration la plus courte, dépôts publics en lecture seule, aucune permission. Sur une branche jetable, écrivez-le **vous-même** dans un fichier, puis :

   ```bash
   git switch -c test/protection-push
   # Créez essai-secret.env avec votre éditeur, contenant : GITHUB_TOKEN=<le jeton>
   git add essai-secret.env
   git commit -m "test: faux secret"
   git push -u origin test/protection-push     # doit être refusé
   ```

3. **Nettoyer.** Revenez sur `main`, supprimez la branche locale, puis **révoquez le jeton** sur GitHub :

   ```bash
   git switch main
   git branch -D test/protection-push
   ```

**À relever :** le code d'erreur du refus et ce que propose le message.

## Étape 11 — Bilan (5 min)

```bash
git ls-files .github/agents .github/hooks .github/skills
```

**À relever, pour chaque échelon :**

| Échelon | Ce qu'il a apporté | Sa limite |
|---|---|---|
| 5. Hooks de l'équipe | | |
| 5. Hook d'agent | | |
| 6. Agents personnalisés | | |

Puis répondez à trois questions :
- que garantit le hook de `developpeur` que ses consignes ne garantissaient pas ? Et que ne garantit-il pas : vos commits, l'agent par défaut, les autres agents ?
- si le modèle écrit par `apply_patch`, quel garde-fou de l'équipe ne voit plus les secrets ? Comment le corriger ?
- pour relire la migration d'Accounts vers PostgreSQL, ou un écran dans un navigateur, que manque-t-il à vos agents ?

La réponse à la dernière question est la limite de ce TP : **un agent ne voit ni la base, ni le navigateur**. Elle ouvre le TP 4 et MCP.

## Pour aller plus loin

- **L'alias qui change tout.** Sur une branche jetable, remplacez `preToolUse` par `PreToolUse` dans l'en-tête de `developpeur`, ouvrez une session neuve et demandez une modification de `src/`. Que reçoit le script, et que répond-il ? Remettez `preToolUse`.
- **Le délai qui laisse passer.** Passez le `timeoutSec` du garde-fou à 5, cassez un test, et demandez un commit à l'agent : il passe. Remettez 120.
- **Votre agent.** Écrivez `doc-writer` : il n'écrit que sous `docs/`, garanti par son propre hook, et sa commande `/documenter` rédige la documentation d'un endpoint.

---

# Partie 3 — Validation

Le TP est validé lorsque les éléments suivants sont observables, sur `main` à jour :

| # | Critère | Preuve attendue |
|---:|---|---|
| 1 | Le kit est versionné | `git ls-files .github` liste les 16 fichiers du kit, livrés par une PR fusionnée ; `.revue/` est dans `.gitignore` |
| 2 | Les hooks sont testés avant activation | Le tableau des dix-neuf appels, à travers les deux hooks, conforme à l'attendu |
| 3 | Le commit sur tests rouges est refusé | La raison du refus nomme le test en échec |
| 4 | Le journal est alimenté, hors du dépôt | Des lignes `action`, `echec` et `refus`, avec l'agent, sans secret en clair ; `git status` ne montre aucun journal |
| 5 | Les vrais appels sont observés | Les noms d'outils et de champs de `create` et `edit`, relevés en session et comparés aux exemples |
| 6 | Les relecteurs ne peuvent pas écrire | La réponse de `security-reviewer` à la demande d'écriture, sur les deux surfaces |
| 7 | Le hook d'agent ne vaut que pour son agent | La même demande refusée à `developpeur` et soumise à approbation avec l'agent par défaut ; la ligne `refus` du journal avec `agent: "developpeur"` |
| 8 | Le plan de l'issue #6 a été validé avant le code | Le plan, avec un exécutant par étape et les décisions tranchées |
| 9 | Plus aucun secret dans le dépôt | `scan-secrets.sh` finit en code 0 sur `main` |
| 10 | L'application et les tests fonctionnent sans valeur dans le dépôt | Le virement de 425 EUR de `ACC-0001` vers `ACC-0016` accepté ; `dotnet test --solution MiniBank.slnx` vert, en local et en CI |
| 11 | Deux relectures, deux angles | Les rapports de `security-reviewer` et de `test-reviewer`, finissant par « Rien de bloquant » ; le rapport de sécurité en commentaire de la PR |
| 12 | L'issue #6 est livrée au modèle de l'équipe | La PR ferme l'issue #6, `build-test` vert |
| 13 | Un push contenant un secret est bloqué | Le message de refus de la protection des pushs ; le jeton d'essai révoqué |

Commandes de contrôle :

```bash
git ls-files .github/agents .github/hooks .github/skills
grep -n "^.revue/" .gitignore
bash .github/skills/secrets-aspire/scripts/scan-secrets.sh; echo "code de sortie : $?"
dotnet test --solution MiniBank.slnx
gh issue view 6 --json state,closedByPullRequestsReferences
gh api repos/{owner}/{repo} --jq '.security_and_analysis'
jq -c 'select(.evenement == "refus") | {agent, outil, raison}' ~/.minibank/journal/*.jsonl | tail -n 10
```
