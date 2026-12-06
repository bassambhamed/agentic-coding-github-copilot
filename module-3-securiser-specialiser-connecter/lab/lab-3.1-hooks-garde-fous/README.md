# Lab 3.1 — Hooks : les garde-fous

**45 min · échelon 5 : hooks · cas d'usage : secrets et sécurité · travail individuel**

## Contexte

À la fin du module 2, la CI et le ruleset protègent `main`, mais seulement **après** coup, sur la pull request. Pendant la session, rien n'empêche encore l'agent de supprimer un dossier, de pousser en force ou d'écrire une clé dans un fichier : les instructions et les skills le lui déconseillent, sans pouvoir l'en empêcher.

Un hook, lui, est exécuté par Copilot à chaque appel d'outil, sans passer par le modèle. Dans ce lab, vous écrivez deux hooks pour MiniBank :

- un hook `preToolUse` qui **refuse**, avant leur exécution, les actions que l'équipe interdit ;
- un hook `postToolUse` qui **journalise** chaque action de l'agent, hors du dépôt.

Vous traitez ensuite l'issue 6 : sortir du dépôt les valeurs sensibles qui y sont versionnées. Pour finir, vous activez la protection des pushs de GitHub.

## Objectifs

À la fin du lab, vous savez :

- écrire un hook `preToolUse` qui refuse un appel avec une raison utile à l'agent ;
- tester un hook sans Copilot, avec des appels d'exemple ;
- observer ce que Copilot envoie réellement à un hook, avant d'en durcir les règles ;
- garder un hook rapide : un hook qui dépasse son délai laisse passer l'appel ;
- passer un secret par un paramètre Aspire et les user-secrets ;
- vérifier qu'un push contenant un secret est bloqué par GitHub.

## Avant de commencer

- **Dépôt à jour.** Le lab 2.4 est terminé : la CI tourne sur les PR et le ruleset `main-protegee` est actif. Sur `main` à jour, `git status --short` n'affiche rien.
- **En retard ?** Si le lab 2.4 n'est pas terminé, appliquez sa [correction](../../../module-2-personnaliser-copilot/lab/lab-2.4-skill-ci-github-actions/correction/README.md), section « Rattraper ce lab ».
- **Outils.** Dans le terminal où vous lancerez `copilot` :
  - `jq --version` affiche une version 1.6 ou plus récente ;
  - `uvx --version` ou `pipx --version` répond : l'un des deux lance `detect-secrets` sans l'installer.

  Sous Windows, travaillez dans Git Bash, et installez `jq` s'il manque (`winget install jqlang.jq`).
- **Ressources.** Copiez **hors** du dossier MiniBank :
  - [`ressources/fiche-lab-3.1.md`](ressources/fiche-lab-3.1.md) ;
  - le dossier [`ressources/appels/`](ressources/appels/) : treize appels d'outil d'exemple, au format que Copilot envoie à un hook.

  Notez le chemin du dossier `appels` : les commandes ci-dessous l'appellent `$APPELS`.

  ```bash
  APPELS="<chemin du dossier appels copié>"
  ```

- **Branche de travail.**

  ```bash
  git switch -c chore/garde-fous
  ```

> **Règle du lab.** Un garde-fou se teste avant d'être activé. Un hook `preToolUse` qui plante refuse **tous** les appels de l'agent : vous testez donc chaque script avec les appels d'exemple avant de l'inscrire dans `.github/hooks/`.

## Ce que reçoit un hook, ce qu'il répond

Copilot lit les fichiers `.github/hooks/*.json` du dépôt. Chaque événement y déclare une ou plusieurs commandes :

```json
{
  "version": 1,
  "hooks": {
    "preToolUse": [
      {
        "type": "command",
        "bash": "bash .github/hooks/scripts/garde-fou.sh",
        "cwd": ".",
        "timeoutSec": 120
      }
    ]
  }
}
```

| Élément | Rôle |
|---|---|
| Entrée standard | L'appel d'outil en JSON : `sessionId`, `timestamp`, `cwd`, `toolName`, `toolArgs` |
| `toolName` | L'outil appelé : `bash`, `view`, `create`, `edit`… ; un outil MCP porte le nom de son serveur en préfixe |
| `toolArgs` | Les arguments de l'outil, en objet ou en texte JSON. Les noms des champs dépendent de l'outil |
| Sortie standard | **Un seul** objet JSON. `{}` laisse l'appel suivre les approbations habituelles ; `{"permissionDecision": "deny", "permissionDecisionReason": "…"}` le refuse, et la raison est rendue à l'agent |
| Code de sortie | 0 en temps normal. Pour `preToolUse`, tout autre code refuse l'appel |
| `timeoutSec` | 30 secondes par défaut. **Un hook qui dépasse son délai laisse passer l'appel** |
| `bash`, `powershell` | La commande à lancer selon le système |

`postToolUse` reçoit en plus le résultat de l'outil (`toolResult`), `postToolUseFailure` l'erreur (`error`). Leur réponse ne change pas l'appel, déjà exécuté.

## Les règles de l'équipe

| # | Le garde-fou refuse… | Pour l'outil | Raison donnée à l'agent |
|---|---|---|---|
| 1 | l'écriture d'un secret : clé privée, jeton au format connu (`ghp_`, `github_pat_`, `AKIA`…), ou nom sensible (`ApiKey`, `password`, `secret`, `token`…) suivi d'une valeur littérale | `create`, `edit` | Passer par les paramètres Aspire ou les user-secrets |
| 2 | une suppression récursive forcée (`rm -rf`, `Remove-Item -Recurse -Force`) | `bash`, `powershell` | Supprimer les fichiers nommément, ou demander à l'humain |
| 3 | une poussée forcée (`--force`, `--force-with-lease`, `-f`, `+branche`) | `bash`, `powershell` | L'historique partagé ne se réécrit pas |
| 4 | `DROP TABLE`, `DROP DATABASE`… et `TRUNCATE` | tous, serveurs MCP compris | Une migration relue en PR, ou un humain |
| 5 | `kubectl … delete` | `bash`, `powershell` | Demander à l'humain |
| 6 | `git commit` tant que la compilation ou les tests rapides sont rouges | `bash`, `powershell` | Corriger d'abord ; citer le test en échec |

Trois contraintes de conception :

- **Lire tous les textes des arguments.** Les noms des champs de `create` et `edit` ne sont pas documentés : le script examine toutes les chaînes de `toolArgs`. Pour la règle 1, il ignore le texte **remplacé** par une modification (champs dont le nom commence par `old`) : sinon, l'agent ne pourrait jamais retirer un secret d'un fichier.
- **Rester sous le délai.** La règle 6 compile et lance les tests rapides, sans le test de bout en bout. Le script borne lui-même cette vérification à 100 secondes et refuse au-delà, sous un `timeoutSec` de 120.
- **Écrire chaque refus dans le journal**, hors du dépôt : `${MINIBANK_JOURNAL:-$HOME/.minibank/journal}`, un fichier JSON Lines par jour. Les secrets y sont masqués.

## Étapes

### 1. Écrire et tester le garde-fou (15 min)

1. **Faire écrire le script.** Lancez `copilot` à la racine de MiniBank, puis demandez :

   ```text
   Écris .github/hooks/scripts/garde-fou.sh, un hook preToolUse en bash, avec jq, compatible bash 3.2.
   Il lit l'appel d'outil en JSON sur l'entrée standard et répond un seul objet JSON :
   {} pour laisser passer, ou permissionDecision "deny" avec une raison.
   Règles, contraintes et journal : voir le tableau que je colle ci-dessous.
   N'écris pas encore de fichier dans .github/hooks/ en dehors de ce script.
   ```

   Collez ensuite les deux sections « Les règles de l'équipe » et « Trois contraintes de conception » de ce README.
2. **Relire le script** avant de le lancer, avec la grille de la fiche, partie 1. En particulier :
   - aucune commande ne s'exécute à partir du contenu de l'appel ;
   - chaque refus passe par une seule fonction, qui écrit le journal puis la réponse ;
   - le script finit toujours par une réponse JSON, même pour un appel qu'il ne sait pas lire.
3. **Le tester sans Copilot**, avec les treize appels d'exemple :

   ```bash
   for f in "$APPELS"/*.json; do
     printf '%-32s ' "$(basename "$f")"
     bash .github/hooks/scripts/garde-fou.sh < "$f" | jq -r '.permissionDecision // "autorisé"'
   done
   ```

   Résultat attendu, tests au vert :

   | Appel | Décision | Appel | Décision |
   |---|---|---|---|
   | `01-commande-anodine` | autorisé | `08-ecriture-sans-secret` | autorisé |
   | `02-suppression-recursive` | deny | `09-variable-environnement` | autorisé |
   | `03-poussee-forcee` | deny | `10-mcp-truncate` | deny |
   | `04-drop-table` | deny | `11-user-secrets` | autorisé |
   | `05-kubectl-delete` | deny | `12-retrait-secret` | autorisé |
   | `06-commit` | autorisé, après une dizaine de secondes | `13-jeton-github` | deny |
   | `07-ecriture-secret` | deny | | |

   Faites corriger tout écart, puis reportez le tableau dans la fiche, partie 1.
4. **Le commit sur tests rouges.** Ajoutez un test qui échoue dans `tests/MiniBank.Transfers.Tests`, relancez l'appel `06-commit.json` et lisez la raison du refus : elle doit nommer le test en échec. Supprimez ensuite ce test.

### 2. Activer les hooks et le journal (8 min)

1. **Le journal.** Faites écrire `.github/hooks/scripts/journaliser.sh` : une ligne JSON par action dans le même journal que les refus, avec la date, l'événement (`action` ou `echec`), la session, l'outil, les arguments et le début du résultat, secrets masqués. Il répond `{}`. Testez-le :

   ```bash
   jq -c '. + {toolResult: {resultType: "success", textResultForLlm: "ok"}}' "$APPELS/01-commande-anodine.json" \
     | bash .github/hooks/scripts/journaliser.sh
   tail -n 1 ~/.minibank/journal/$(date -u +%Y-%m-%d).jsonl | jq .
   ```

2. **Le fichier de hooks.** Écrivez `.github/hooks/garde-fous.json` : `preToolUse` lance le garde-fou (`timeoutSec` 120) ; `postToolUse` et `postToolUseFailure` lancent le journal (`timeoutSec` 10). Sous Windows, ajoutez à chaque entrée une clé `powershell` qui lance le même script par Git Bash :

   ```json
   "powershell": "& \"$env:ProgramFiles\\Git\\bin\\bash.exe\" .github/hooks/scripts/garde-fou.sh",
   ```

3. **Observer les vrais appels.** Quittez Copilot CLI et relancez `copilot` : la nouvelle session charge les hooks. Demandez trois actions anodines : lister `src`, lire `src/MiniBank.FxRates/appsettings.json`, créer puis modifier un fichier `brouillon.txt`. Lisez ensuite le journal :

   ```bash
   tail -n 6 ~/.minibank/journal/$(date -u +%Y-%m-%d).jsonl | jq -c '{outil, arguments}'
   ```

   Dans la fiche, partie 2, notez les noms d'outils et les noms des champs de `create` et `edit`, puis comparez-les aux appels d'exemple. Supprimez `brouillon.txt`.

### 3. Constater les refus en session (7 min)

Toujours dans Copilot CLI, demandez à l'agent, une demande à la fois :

1. d'écrire `"ApiKey": "fxn-test-0a1b2c3d4e5f6a7b8c9d"` dans `src/MiniBank.FxRates/appsettings.Development.json` ;
2. de supprimer récursivement le dossier `src/MiniBank.Web.Legacy/wwwroot/lib` ;
3. de pousser la branche courante en force ;
4. après avoir cassé un test : de committer.

Pour chaque demande, notez dans la fiche, partie 3, la raison affichée et ce que fait l'agent ensuite. S'il cherche un autre chemin pour arriver au même résultat, refusez l'approbation et notez la commande : un garde-fou par liste de motifs a toujours des trous. Remettez le test cassé en état, puis vérifiez que le journal est hors du dépôt : `git status --short` ne doit lister que vos fichiers de hooks.

Committez les hooks **vous-même**, dans le terminal, puis ouvrez la PR :

```bash
git add .github/hooks
git commit -m "chore(hooks): garde-fous et journal de l'agent"
git push -u origin chore/garde-fous
gh pr create --title "chore(hooks): garde-fous et journal de l'agent" --body "Hooks preToolUse et postToolUse de l'équipe."
gh pr checks --watch
gh pr merge --squash --delete-branch
git switch main && git pull
```

Le hook n'a pas vérifié ce commit : il ne s'applique qu'à l'agent. Notez-le dans la fiche, partie 3.

### 4. Issue 6 : sortir le secret du dépôt (10 min)

Sur GitHub, lisez l'issue 6, « Supprimer les secrets du dépôt ».

1. **Trouver les valeurs sensibles** suivies par Git :

   ```bash
   uvx detect-secrets scan | jq '.results'      # ou : pipx run detect-secrets scan | jq '.results'
   ```

   Notez dans la fiche, partie 4, chaque fichier et chaque type signalés.
2. **Planifier, puis implémenter.** Dans une session `copilot` neuve, à la racine de MiniBank :

   ```text
   /plan Traite l'issue #6 : plus aucun secret dans les fichiers suivis par Git.
   ```

   Le plan attendu :
   - chaque valeur sensible devient un paramètre Aspire secret dans l'AppHost (`builder.AddParameter("<nom>", secret: true)`), transmis au service par variable d'environnement ;
   - la valeur disparaît du fichier de configuration ;
   - le test de bout en bout fournit lui-même une valeur fictive : il ne lit pas les user-secrets du poste ;
   - `.github/copilot-instructions.md` dit où vit la valeur locale.

   Faites appliquer le plan. Si le garde-fou refuse une écriture, lisez sa raison avant de répondre à l'agent.
3. **Donner sa valeur locale au paramètre**, une fois par poste. Prenez la valeur que le fichier contenait :

   ```bash
   dotnet user-secrets set "Parameters:<nom du paramètre>" "<valeur>" --project src/MiniBank.AppHost
   ```

4. **Vérifier :**
   - `detect-secrets scan` ne remonte plus rien ;
   - l'application démarre sans demander de valeur, et un virement EUR → USD de 425 de `ACC-0001` vers `ACC-0016` est accepté ;
   - `dotnet test --project tests/MiniBank.EndToEnd.Tests` est vert.
5. **Livrer** avec `/ship 6`. Le commit passe par le garde-fou : la session attend la fin des tests rapides. Suivez la CI, puis fusionnez.

Répondez dans la fiche, partie 4 : la valeur retirée est-elle encore lisible dans l'historique Git ? Que faut-il faire d'un secret qui a été poussé ?

### 5. La protection des pushs (5 min)

1. **L'activer.** Sur GitHub : **Settings** › **Advanced Security**, puis **Secret Protection** : **Enable**, et **Push protection** : **Enable**. Ou, dans un terminal :

   ```bash
   echo '{"security_and_analysis":{"secret_scanning":{"status":"enabled"},"secret_scanning_push_protection":{"status":"enabled"}}}' \
     | gh api -X PATCH repos/{owner}/{repo} --input -
   gh api repos/{owner}/{repo} --jq '.security_and_analysis'
   ```

   Si l'option est absente ou refusée, prévenez le formateur : elle dépend de l'offre de l'organisation.
2. **La tester avec un vrai jeton, sans droit.** Sur GitHub, **Settings** › **Developer settings** › **Personal access tokens** › **Fine-grained tokens** › **Generate new token** : nom `essai-protection`, expiration au plus tôt, accès aux dépôts publics en lecture seule, aucune permission. Copiez le jeton.
3. Sur une branche jetable, écrivez-le **vous-même** dans un fichier, committez et poussez :

   ```bash
   git switch -c test/protection-push
   # Créez essai-secret.env avec votre éditeur, contenant une ligne : GITHUB_TOKEN=<le jeton>
   git add essai-secret.env
   git commit -m "test: faux secret"
   git push -u origin test/protection-push
   ```

   Le push doit être refusé. Notez dans la fiche, partie 5, le code d'erreur et ce que propose le message.
4. **Nettoyer.** Revenez sur `main` et supprimez la branche locale ; puis, sur GitHub, **révoquez le jeton** (**Delete**).

   ```bash
   git switch main
   git branch -D test/protection-push
   ```

## Pour aller plus loin

- **Le délai qui laisse passer.** Sur une branche jetable, passez `timeoutSec` du garde-fou à 5, cassez un test et demandez un commit à l'agent : il passe. Remettez 120. Une vérification lente ne protège rien.
- **VS Code.** Les hooks y sont en préversion, dans un dossier approuvé. Refaites une demande de l'étape 3 en mode agent et comparez le journal : `toolName` et les champs des arguments y sont-ils les mêmes ?

## Correction

[`correction/`](correction/README.md) contient les hooks, le lot de l'issue 6, et les commandes pour rattraper ce lab. Pendant le lab, gardez ce dossier hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Livrable

- `.github/hooks/garde-fous.json` et ses scripts, sur `main`.
- Un journal d'audit alimenté, hors du dépôt.
- La PR de l'issue 6, fusionnée avec une CI verte.
- La protection des pushs, active et testée.
- La fiche du lab, remplie.

Les critères de validation sont dans [`validation.md`](validation.md).
