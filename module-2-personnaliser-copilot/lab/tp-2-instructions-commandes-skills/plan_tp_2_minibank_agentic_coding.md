# TP 2 — Personnaliser Copilot : instructions, commandes personnalisées et skills

**Durée : 3 h 30** · **MiniBank** · **GitHub Copilot : VS Code (agent) + Copilot CLI** · **Issues #3, #4 et #5**

Ce TP regroupe les labs 2.1 à 2.4 du module 2 en un seul déroulé. Il part de la fin du TP 1.4 : les issues #1 et #2 sont clôturées. Le dossier du TP contient deux éléments :

- [`kit-copilot/.github/`](kit-copilot/.github/) : l'outillage Copilot de l'équipe, à recopier dans MiniBank ;
- ce document, qui décrit d'abord le kit (partie 1), puis les étapes et les prompts qui résolvent les issues #3, #4 et #5 avec ce kit (partie 2).

Le TP gravit les trois échelons du module :

| Échelon | Dans le kit | Mis à l'épreuve sur |
|---|---|---|
| 2. Instructions | `copilot-instructions.md` et deux instructions par chemin | Trois questions de contrôle, posées avant puis après le kit |
| 3. Commandes personnalisées | `/expliquer`, `/nouvel-endpoint`, `/review-diff`, `/ship` | Issue #3, « plafond restant du jour » |
| 4. Skills outillés | `integration-tests` : gabarits de tests et script de couverture | Issue #4, « cas d'erreur des virements » |
| 4. Skills outillés | `github-actions-dotnet` : conventions de CI et gabarit de workflow | Issue #5, « mettre en place la CI » |

---

# Partie 1 — Le kit `.github`

## 1.1 Arborescence

```text
kit-copilot/
`-- .github/
    |-- copilot-instructions.md            instructions : envoyé avec chaque demande
    |-- instructions/
    |   |-- tests.instructions.md          instructions : fichiers sous tests/
    |   `-- web.instructions.md            instructions : frontend src/MiniBank.Web*/
    `-- skills/
        |-- expliquer/
        |   `-- SKILL.md                   commande : /expliquer <cible>
        |-- nouvel-endpoint/
        |   `-- SKILL.md                   commande : /nouvel-endpoint <service> <route> <retour>
        |-- review-diff/
        |   `-- SKILL.md                   commande : /review-diff [point à examiner]
        |-- ship/
        |   `-- SKILL.md                   commande : /ship <numéro de l'issue>
        |-- integration-tests/             skill outillé : chargé seul, sur sa description
        |   |-- SKILL.md
        |   |-- modeles/
        |   |   |-- TransfersApiFactory.cs
        |   |   |-- FakeAccountsClient.cs
        |   |   |-- FakeFxRatesClient.cs
        |   |   `-- ExempleDeTest.cs
        |   `-- scripts/
        |       `-- coverage.sh
        `-- github-actions-dotnet/         skill outillé : chargé seul, sur sa description
            |-- SKILL.md
            `-- modeles/
                `-- ci.yml
```

Quinze fichiers : 3 fichiers d'instructions, 4 commandes personnalisées et 2 skills outillés.

## 1.2 Les instructions

Les instructions disent à Copilot **comment travailler** dans MiniBank. Elles ne lancent rien.

| Fichier | Chargé quand | Ce qu'il impose |
|---|---|---|
| `copilot-instructions.md` | À chaque demande, sur les deux surfaces | **Commandes :** `dotnet build MiniBank.slnx`, `dotnet run --project src/MiniBank.AppHost`, `dotnet test --solution MiniBank.slnx`. **Code :** `decimal` pour les montants, minimal APIs dans `Endpoints/`, `AddServiceDefaults`, erreurs en ProblemDetails, clients HTTP typés. **Paquets :** versions dans `Directory.Packages.props`. **Livraison :** une branche par issue, commits conventionnels, PR en quatre parties avec `Closes #<numéro>`, rien hors périmètre |
| `instructions/tests.instructions.md` | Quand un fichier sous `tests/` est dans le contexte (`applyTo: "tests/**"`) | xUnit v3 sur Microsoft.Testing.Platform, un projet par service, nommage `Sujet_condition_resultat`, Arrange-Act-Assert, `TestContext.Current.CancellationToken`, code HTTP et titre du ProblemDetails vérifiés |
| `instructions/web.instructions.md` | Quand un fichier du frontend est dans le contexte (`applyTo: "src/MiniBank.Web*/**"`) | AngularJS 1.8 sans étape de build, appels `/api/...` relatifs, textes en français, devise à côté de chaque montant, contrats d'API inchangés |

## 1.3 Les commandes personnalisées

Une commande personnalisée est un prompt d'équipe qu'on lance par son nom, `/nom`, dans VS Code comme dans Copilot CLI.

**Sous GitHub Copilot, une commande personnalisée est un skill.** Il n'existe pas de dossier de commandes séparé :

- la commande est rangée dans `.github/skills/<nom>/SKILL.md` ;
- son en-tête porte `disable-model-invocation: true` : le modèle ne la charge jamais de lui-même, et elle ne part que si on l'appelle ;
- l'aide de Copilot CLI le dit elle-même (`copilot help skills`) : chaque skill est aussi une commande `/<nom>`, et c'est ainsi qu'on définit ses propres commandes ;
- les prompt files de VS Code (`.github/prompts/*.prompt.md`), l'ancien mécanisme, ne tournent que dans le moteur Local de VS Code, déprécié, et Copilot CLI ne les lit pas.

| Commande | Appel | Ce qu'elle fait | Ce qu'elle ne fait jamais |
|---|---|---|---|
| `/expliquer` | `/expliquer <classe, méthode ou fichier>` | Explique le code visé, ses cas particuliers et ses valeurs limites, en citant le fichier et le membre de chaque affirmation | Supposer sans le dire ; modifier un fichier |
| `/nouvel-endpoint` | `/nouvel-endpoint <service> <méthode et route> <retour>` | Propose un plan, puis ajoute l'endpoint minimal API, sa logique dans le service, ses erreurs en ProblemDetails et ses tests, à partir des gabarits d'`integration-tests` | Écrire avant votre accord sur le plan ; mesurer la couverture sans qu'on le demande |
| `/review-diff` | `/review-diff [point à examiner en priorité]` | Relit `git diff main...HEAD` avec la check-list de l'équipe (périmètre, montants, API, erreurs, tests, paquets, secrets), puis répond par un tableau et un verdict : « Prêt pour /ship » ou « À reprendre » | Modifier un fichier |
| `/ship` | `/ship <numéro de l'issue>` | Montre l'état, crée la branche si besoin, lance build et tests, **propose** le commit, pousse, puis ouvre la PR au modèle de l'équipe avec `Closes #<numéro>` | Committer sans votre accord ; pousser sur `main` ; fusionner |

L'en-tête d'une commande, par exemple celle de `/review-diff` :

```markdown
---
name: review-diff
description: Relit le diff de la branche courante par rapport à main avec la check-list de l'équipe MiniBank, sans rien modifier. Commande d'équipe, à n'utiliser que sur appel explicite /review-diff.
argument-hint: <point à examiner en priorité, facultatif>
disable-model-invocation: true
---
```

| Champ | Règle |
|---|---|
| `name` | Minuscules, chiffres et tirets, 64 caractères au plus ; égal au nom du dossier |
| `description` | Ce que fait la commande, et quand l'utiliser |
| `argument-hint` | L'aide affichée dans la zone de saisie, au moment de l'appel |
| `disable-model-invocation: true` | Fait du skill une commande : il ne part que sur appel explicite |

Sous l'en-tête, le corps est le prompt lui-même.

- **Les arguments.** Le texte tapé après `/nom` est ajouté à la demande, et le corps de la commande dit comment s'en servir. Copilot CLI accepte aussi des variables (`$ARGUMENTS`, `$0`, `$1`…). Le kit s'en passe, pour que chaque commande se comporte de la même façon sur les deux surfaces.
- **Le nom.** Il ne reprend pas celui d'une commande intégrée, comme `/review`, `/diff` ou `/pr` dans Copilot CLI.

## 1.4 Les skills outillés

Un skill outillé apporte un savoir-faire **avec ses outils** : gabarits, script, table de référence. Il n'a pas `disable-model-invocation` : Copilot le charge **seul** quand la demande correspond à sa description. On peut aussi l'appeler explicitement par `/<nom>`, en secours.

Au démarrage d'une session, seuls le `name` et la `description` de chaque skill sont lus. Le corps, les gabarits et le script ne sont lus que lorsque le skill sert.

### `integration-tests`

- **Se déclenche** sur : tester un endpoint, couvrir un refus métier ou un cas d'erreur d'API, traiter une issue de tests, faire monter la couverture.
- **Apporte :**
  - `modeles/TransfersApiFactory.cs` : démarre Transfers en mémoire, sans historique de démonstration, avec les doublures ; une fabrique par test ;
  - `modeles/FakeAccountsClient.cs` : comptes déclarés par le test, débit, crédit, refus au-delà du solde ;
  - `modeles/FakeFxRatesClient.cs` : seules les paires de devises déclarées existent, fournisseur indisponible simulable ;
  - `modeles/ExempleDeTest.cs` : la forme attendue d'un test, qui vérifie le code HTTP **et** le titre du ProblemDetails ;
  - `scripts/coverage.sh` : lance les tests de Transfers avec couverture, produit le rapport ReportGenerator, puis compare la couverture de lignes au seuil (0,70 par défaut, ou le premier argument). Il sort en code 1 sous le seuil.
- **Règles :**
  - aucun appel au vrai Accounts ni au vrai FxRates ;
  - aucune modification du code de production pour faire passer un test ;
  - la couverture n'est mesurée, et le seuil visé, que si la tâche le demande ;
  - les tests de bout en bout vont dans `tests/MiniBank.EndToEnd.Tests`.
- **Prérequis du script :** le paquet `Microsoft.Testing.Extensions.CodeCoverage` dans le projet de tests, et l'outil local `reportgenerator`. Vous les installez à l'étape 7.1.

### `github-actions-dotnet`

- **Se déclenche** sur : créer ou corriger une CI, ajouter une étape ou un job, relire un fichier de `.github/workflows`.
- **Apporte** les six conventions de l'équipe :
  1. actions épinglées par le SHA complet de leur commit, version en commentaire ;
  2. `permissions: contents: read` en tête du fichier ;
  3. cache NuGet par `actions/cache`, sans fichier de verrouillage ;
  4. couverture de Transfers, résumé dans `$GITHUB_STEP_SUMMARY`, rapport en artefact, seuil de 70 % en dernière étape ;
  5. jamais de `continue-on-error`, de `pull_request_target` ni de secret en clair ;
  6. un job nommé `build-test`, le check que le ruleset exigera.
- **Apporte aussi** la table des SHA des quatre actions (`checkout` v7.0.1, `setup-dotnet` v6.1.0, `cache` v6.1.0, `upload-artifact` v7.0.2) et le squelette `modeles/ci.yml`.
- **Démarche imposée :**
  1. partir du squelette ;
  2. montrer le fichier complet et expliquer chaque `uses`, chaque droit et chaque commande avant d'écrire ;
  3. lancer localement les commandes `run` ;
  4. ne jamais pousser ni créer de ruleset soi-même.

## 1.5 Ce que le kit ne contient pas

| Absent du kit | Pourquoi |
|---|---|
| `.github/workflows/ci.yml` | C'est le livrable de l'issue #5, produit à l'étape 8 avec `github-actions-dotnet` |
| `dotnet-tools.json`, paquet de couverture | Installés à l'étape 7.1, pour mesurer le point de départ |
| `tests/.../Support/` et les nouveaux tests | Produits pendant les issues #3 et #4, à partir des gabarits |
| `.github/prompts/` | Ancien mécanisme, ignoré par Copilot CLI et par le moteur actuel de VS Code |

## 1.6 Le kit sous GitHub Copilot

Depuis VS Code 1.143, le chat de VS Code tourne sur le moteur Copilot, partagé avec Copilot CLI. Les deux surfaces lisent donc les mêmes fichiers dans `.github/`.

- **Joindre une issue :** par **+** > **Issue** dans VS Code, par `#<numéro>` dans Copilot CLI. `#codebase`, `#githubRepo` et `#fetch` ne fonctionnent plus : ils sont propres à l'ancien moteur Local.
- **Sessions neuves :** chaque surface lit instructions et skills au démarrage d'une session. Après une modification du kit, ouvrez une session neuve ; dans Copilot CLI, `/skills reload` recharge les skills.

Pour voir ce qui est chargé :

| Surface | Commande |
|---|---|
| Terminal | `copilot instruction list` et `copilot skill list` |
| Copilot CLI, en session | `/instructions`, `/skills list`, `/env` |
| VS Code | **Chat: Open Customizations**, puis les **références** d'une réponse |

## 1.7 Copier le kit dans MiniBank, en mode fusion

Le kit **s'ajoute** à MiniBank : son dossier `.github/` est fusionné avec celui du dépôt, s'il existe déjà.

- Un fichier présent dans MiniBank mais absent du kit est conservé.
- Un fichier de même chemin est remplacé. `git status` le signale (` M`), et vous décidez de garder ou non l'ancienne version.

**Option A, en terminal (recommandée).** `cp -R` fusionne de lui-même. À la racine de MiniBank, en remplaçant le chemin :

```bash
KIT="<chemin du dépôt pédagogique>/module-2-personnaliser-copilot/lab/tp-2-instructions-commandes-skills/kit-copilot"
cp -R "$KIT/." .
```

La forme `"$KIT/."` copie le **contenu** du kit, dossier caché `.github` compris. Ne copiez pas le dossier `kit-copilot` lui-même.

**Option B, dans l'explorateur de fichiers.**

1. Affichez les fichiers cachés. Sur macOS, dans le Finder : `Cmd` + `Maj` + `.`.
2. Copiez le dossier `.github` de `kit-copilot/` à la racine de MiniBank, à côté de `MiniBank.slnx`.
3. Si un dossier `.github` existe déjà, ne choisissez **jamais « Remplacer »** : cela supprimerait tout son contenu. Si l'explorateur ne propose pas de fusionner, utilisez l'option A.

**Contrôle de la copie :**

```bash
git status --short          # uniquement ?? .github/ (ou des fichiers sous .github/)
find .github -type f | sort # les 15 fichiers du kit
copilot instruction list    # les 3 fichiers d'instructions
copilot skill list          # rubrique des skills du projet : les 6 skills du kit
```

`copilot skill list` peut aussi afficher des skills personnels, de plugins ou intégrés. Ils s'ajoutent à ceux du dépôt. Notez-les : ils peuvent concurrencer `integration-tests` à l'étape 7.

---

# Partie 2 — Les étapes, avec les prompts

## 2.1 Préparation

### Point de départ : les issues #1 et #2 sont clôturées

- Le dépôt privé `minibank-<login>` porte les 9 labels et les issues #1 à #11.
- Les PR des issues #1 et #2 sont fusionnées, et les deux issues sont fermées.
- Le projet `tests/MiniBank.Transfers.Tests` existe, avec le test des frais de l'issue #1.

Vérifiez, à la racine de MiniBank :

```bash
git switch main && git pull
git status --short                        # n'affiche rien
gh issue list --state closed              # #1 et #2
gh issue list --state open --limit 20     # #3 à #11
dotnet build MiniBank.slnx
dotnet test --solution MiniBank.slnx      # tous les tests passent
```

### Outils

- VS Code avec l'extension GitHub Copilot, et Copilot CLI.
- `gh`, authentifié sur le compte de l'organisation d'atelier (`gh auth status`).
- .NET 10 et un shell bash. Sous Windows, tout le TP se fait dans Git Bash.
- L'onglet **Actions** du dépôt autorise les workflows (étape 8).

### Règles du TP

- Toute commande qui écrit sur GitHub (push, PR, ruleset) est lue et approuvée **individuellement**. Aucune approbation globale : ni « allow-all » dans VS Code, ni `--allow-all` dans Copilot CLI.
- Un plan se relit avant d'être appliqué. Tout changement hors du périmètre de l'issue est refusé.
- Un script de skill s'exécute avec vos droits : il se lit avant d'être approuvé.
- L'agent ne fusionne jamais : la fusion reste une décision humaine.
- Notez vos relevés au fil des étapes (rubriques « À relever »), dans un fichier gardé **hors** du dossier MiniBank.

### Déroulé

| Étape | Contenu | Durée |
|---|---|---|
| 1 | L'avant : trois questions, sans le kit | 10 min |
| 2 | Copier le kit en mode fusion | 5 min |
| 3 | Relire le kit comme du code | 15 min |
| 4 | Vérifier que les instructions sont chargées et suivies | 15 min |
| 5 | Livrer le kit par une PR | 5 min |
| 6 | Issue #3 avec les commandes personnalisées | 45 min |
| 7 | Issue #4 avec le skill `integration-tests` | 55 min |
| 8 | Issue #5 avec le skill `github-actions-dotnet` | 50 min |
| 9 | Bilan du module | 10 min |
| | **Total** | **3 h 30** |

Dans la journée du module 2 (6 h) :

| Créneau | Séquence | Durée |
|---|---|---|
| Matin | Slides 01, 02, 03 | 50 min |
| Matin | Étapes 1 à 6 | 1 h 35 |
| Matin | Slide 04 | 25 min |
| Après-midi | Slide 05 | 20 min |
| Après-midi | Étape 7 | 55 min |
| Après-midi | Slide 06 | 15 min |
| Après-midi | Étapes 8 et 9 | 1 h |
| Après-midi | Slide 07 | 10 min |

Le total est de 5 h 30. Les 30 min restantes servent de marge, pour les rattrapages et le premier run de CI.

## Étape 1 — L'avant : trois questions, sans le kit (10 min)

Avant toute copie, sur `main` à jour, mesurez ce que Copilot sait de MiniBank sans le kit.

**Où :** VS Code, session neuve, agent **Ask** ; puis Copilot CLI, `copilot` à la racine de MiniBank.

Posez les trois questions, sans joindre de fichier :

```text
Quel type utiliser pour un montant dans MiniBank, et pourquoi ?
```

```text
Quelle commande lance tous les tests de la solution ?
```

```text
J'ajoute un test d'API dans tests/. Comment le nommer, et que doit-il vérifier ?
```

Pour la troisième question, ouvrez dans VS Code le fichier de tests écrit à l'issue #1. Dans Copilot CLI, mentionnez-le avec `@`.

**À relever :**

| Question | VS Code, avant | Copilot CLI, avant | VS Code, après (étape 4) | Copilot CLI, après (étape 4) |
|---|---|---|---|---|
| Type d'un montant | | | | |
| Commande des tests | | | | |
| Nommage et contenu d'un test d'API | | | | |

Une réponse plausible n'est pas juste : elle l'est quand elle applique une décision de l'équipe. Quittez Copilot CLI avec `/exit`.

## Étape 2 — Copier le kit en mode fusion (5 min)

```bash
git switch -c chore/outillage-copilot
KIT="<chemin du dépôt pédagogique>/module-2-personnaliser-copilot/lab/tp-2-instructions-commandes-skills/kit-copilot"
cp -R "$KIT/." .
git status --short
find .github -type f | sort
copilot instruction list
copilot skill list
```

**Vérifier :** 15 fichiers sous `.github/`, 3 fichiers d'instructions, 6 skills du projet. La section 1.7 décrit l'option par l'explorateur de fichiers.

## Étape 3 — Relire le kit comme du code (15 min)

Le kit va guider l'agent sur tout le reste du TP : chaque ligne doit être vraie, et vous devez savoir l'expliquer.

1. **Les commandes des instructions fonctionnent.** Lancez-les telles qu'elles sont écrites dans `copilot-instructions.md` :

   ```bash
   dotnet build MiniBank.slnx
   dotnet test --solution MiniBank.slnx
   ```

2. **Les en-têtes sont justes.** Pour chaque `SKILL.md`, vérifiez :
   - `name` est égal au nom du dossier ;
   - les quatre commandes portent `disable-model-invocation: true` et un `argument-hint` ;
   - les deux skills outillés n'ont aucun de ces deux champs ;
   - `/ship` attend votre accord avant de committer et ne fusionne jamais ;
   - `/review-diff` et `/expliquer` ne modifient aucun fichier.

3. **Le script de couverture est compris.** Votre première commande personnalisée sert à le lire. Dans une session neuve de Copilot CLI :

   ```text
   /expliquer .github/skills/integration-tests/scripts/coverage.sh
   ```

   Relisez ensuite le script vous-même, ligne à ligne. Vous devez savoir dire :
   - où il se place ;
   - ce qu'il supprime : `TestResults/` et `coverage-report/` ;
   - quelles commandes il lance ;
   - quand il sort en code 1.

4. **Les SHA du skill de CI sont vrais.** Ne faites pas confiance à la table du kit : relevez vous-même chaque SHA.

   ```bash
   gh api repos/actions/checkout/commits/v7.0.1 --jq .sha
   gh api repos/actions/setup-dotnet/commits/v6.1.0 --jq .sha
   gh api repos/actions/cache/commits/v6.1.0 --jq .sha
   gh api repos/actions/upload-artifact/commits/v7.0.2 --jq .sha
   grep -rnoE "[0-9a-f]{40}" .github/skills/github-actions-dotnet
   ```

**À relever :**

| Action | Version | SHA relevé par `gh api` | Identique dans `SKILL.md` et `modeles/ci.yml` ? | Identique dans `ci.yml` (étape 8) ? |
|---|---|---|---|---|
| `actions/checkout` | v7.0.1 | | | |
| `actions/setup-dotnet` | v6.1.0 | | | |
| `actions/cache` | v6.1.0 | | | |
| `actions/upload-artifact` | v7.0.2 | | | |

Un écart se corrige dans le kit avant de livrer.

## Étape 4 — Vérifier que les instructions sont chargées et suivies (15 min)

1. **Ce qui est chargé** (6 min). Ouvrez des sessions **neuves**.
   - **Copilot CLI.** Lancez `copilot`, puis :

     ```text
     /instructions
     ```

     ```text
     /skills list
     ```

     ```text
     /env
     ```

     Les trois fichiers d'instructions et les six skills doivent apparaître.
   - **VS Code.**
     1. Lancez **Chat: Open Customizations** depuis la palette : instructions et skills du dépôt y figurent.
     2. Dans une session neuve, agent **Ask**, posez une question simple sur MiniBank. Dépliez les **références** de la réponse : `copilot-instructions.md` y figure.
     3. Ouvrez le fichier de tests de l'issue #1, puis posez une question sur ce fichier. Les références incluent maintenant `tests.instructions.md`.

2. **Les questions de contrôle, après le kit** (9 min). Reposez les trois questions de l'étape 1, dans les mêmes conditions et dans des sessions neuves. Remplissez les colonnes « après » du tableau de l'étape 1.

   **Réponses attendues :**
   - **montant :** `decimal`, jamais `double` ni `float`, avec un arrondi explicite ;
   - **tests :** `dotnet test --solution MiniBank.slnx`, car `dotnet test <chemin>` ne fonctionne pas avec Microsoft.Testing.Platform ;
   - **test d'API :** un nom `Sujet_condition_resultat` en anglais, et la vérification du code HTTP et du titre du ProblemDetails.

   En cas de réponse fausse :
   1. corrigez à la main le fichier d'instructions concerné ;
   2. ouvrez une session neuve ;
   3. reposez la question.

**À relever :** pour chaque bonne réponse, la ligne du kit qui la justifie (fichier et section).

## Étape 5 — Livrer le kit par une PR (5 min)

Le kit ne ferme aucune issue : `/ship` ne s'applique pas ici, puisqu'il exige un numéro d'issue.

**Où :** Copilot CLI, sur la branche `chore/outillage-copilot`.

```text
Committe uniquement le dossier .github sur la branche chore/outillage-copilot, avec le message
« chore: outillage Copilot de l'équipe (instructions, commandes, skills) ». Pousse la branche,
puis ouvre la pull request avec gh. Description en quatre parties : Quoi, Pourquoi,
Vérifié comment, Points d'attention. Aucune issue n'est concernée : pas de « Closes ».
Ne fusionne pas.
```

**Vérifier :** sur GitHub, la PR ne contient que les 15 fichiers de `.github/`. Fusionnez avec **Squash and merge**, puis :

```bash
git switch main
git pull
```

## Étape 6 — Issue #3 avec les commandes personnalisées (45 min)

**Issue #3, « Ajouter l'endpoint plafond restant du jour ».** Avant de saisir un virement, le conseiller veut connaître le montant encore disponible sous le plafond journalier de 10 000 du compte émetteur.

Attendu : `GET /api/transfers/limits/{accountId}` renvoie 200 avec `dailyLimit`, `sentToday` et `remaining`, ou 404 au format ProblemDetails pour un compte inconnu. Il est accessible par le Gateway et couvert par des tests d'intégration.

### 6.1 Comprendre le code existant, avec `/expliquer` (5 min)

```bash
git switch -c feat/3-plafond-restant
```

**Où :** VS Code, session neuve, agent **Ask**, ou Copilot CLI.

```text
/expliquer TransferService.CreateAsync, en particulier le contrôle du plafond journalier
et le calcul du début de la journée
```

**Vérifier :**
- la réponse cite ses fichiers et ses membres ;
- elle situe le plafond (10 000), la somme émise depuis le début de la journée UTC et le moment du contrôle ;
- `git status --short` ne montre aucune modification.

### 6.2 Écrire l'endpoint, avec `/nouvel-endpoint` (15 min)

**Où :** VS Code, session neuve, agent **Agent**. Joignez l'issue #3 par **+** > **Issue**, puis envoyez :

```text
/nouvel-endpoint Transfers GET /api/transfers/limits/{accountId} : le plafond journalier
du compte, le montant déjà émis aujourd'hui (UTC) et le montant restant, selon l'issue jointe.
```

**Relisez le plan avant d'accepter.** Il doit prévoir :
- un contrat de réponse `dailyLimit`, `sentToday`, `remaining` ;
- un 404 au format ProblemDetails pour un compte inconnu ;
- la logique dans `TransferService`, l'endpoint dans `Endpoints/TransferEndpoints.cs` ;
- des tests d'intégration du cas nominal et du compte inconnu, à partir des gabarits de `.github/skills/integration-tests/modeles/`, copiés dans `tests/MiniBank.Transfers.Tests/Support/` ;
- le paquet `Microsoft.AspNetCore.Mvc.Testing`, avec sa version dans `Directory.Packages.props` ;
- aucune mesure de couverture.

Si le plan déborde, corrigez-le avant de l'appliquer. Par exemple :

```text
Ne modifie pas src/MiniBank.Gateway/appsettings.json : la route /api/transfers/{**rest}
expose déjà l'endpoint. Ne modifie pas Program.cs et n'ajoute pas d'InternalsVisibleTo :
Program est déjà public (public partial class Program).
```

Puis faites appliquer le plan :

```text
Le plan me convient. Applique-le, puis lance dotnet build MiniBank.slnx et les tests de Transfers.
```

**Vérifier :** chaque commande est approuvée une par une, et les tests sont verts.

**À relever :** dans la trace, la lecture des gabarits du skill `integration-tests`. D'où vient la structure des tests ?

### 6.3 Vérifier sur l'application lancée (5 min)

```bash
dotnet run --project src/MiniBank.AppHost
```

Dans un autre terminal :

```bash
curl -s http://localhost:5080/api/transfers/limits/ACC-0002
curl -s -X POST http://localhost:5080/api/transfers -H 'Content-Type: application/json' \
  -d '{"sourceAccountId":"ACC-0002","targetAccountId":"ACC-0003","amount":300}'
curl -s http://localhost:5080/api/transfers/limits/ACC-0002
curl -s -i http://localhost:5080/api/transfers/limits/ACC-9999
```

**Vérifier :**
- `sentToday` passe de 0 à 300, et `remaining` de 10 000 à 9 700 ;
- `ACC-9999` renvoie un 404 au format ProblemDetails.

Arrêtez ensuite MiniBank.

### 6.4 Relire, puis livrer, avec `/review-diff` et `/ship` (15 min)

**Où :** Copilot CLI, session neuve à la racine de MiniBank.

```text
/review-diff
```

L'agent répond par un tableau (point, verdict, fichier et ligne, explication), puis par « Prêt pour /ship » ou « À reprendre ». S'il y a des points « à corriger » qui relèvent de l'issue :

```text
Corrige uniquement les points « à corriger » qui relèvent de l'issue #3, puis relance les tests.
```

Relancez `/review-diff` jusqu'au verdict « Prêt pour /ship ». Livrez ensuite :

```text
/ship 3
```

`/ship` lance build et tests, puis **propose** un message de commit et attend. S'il vous convient :

```text
D'accord pour ce message, committe, pousse et ouvre la pull request.
```

**Vérifier sur GitHub :**
- la PR contient les quatre parties : Quoi, Pourquoi, Vérifié comment, Points d'attention ;
- elle se termine par `Closes #3` ;
- son diff est limité à l'issue.

Fusionnez-la, puis :

```bash
git switch main
git pull
```

### 6.5 Ce que les commandes ne font pas seules (5 min)

1. Sur une branche jetable, modifiez une ligne de commentaire dans un fichier de Transfers.
2. Dans une session neuve de **chaque** surface, envoyez, **sans** barre oblique :

   ```text
   Relis le diff de ma branche par rapport à main, sans rien modifier.
   ```

3. Regardez dans la trace si la commande `review-diff` a été chargée.
4. Abandonnez la branche jetable :

   ```bash
   git restore .
   git switch main
   git branch -d <branche-jetable>
   ```

**À relever :**
- pour chaque surface, si `review-diff` a été chargée sans barre oblique, et où vous l'avez vu ;
- ce que vous avez dû penser à lancer vous-même.

## Étape 7 — Issue #4 avec le skill `integration-tests` (55 min)

**Issue #4, « Couvrir les cas d'erreur des virements par des tests ».** Aucun test ne vérifie les refus métier des virements : plafond journalier, devise non supportée, solde insuffisant. Chaque test vérifie le code HTTP et le titre du ProblemDetails. La couverture de lignes de `MiniBank.Transfers` doit atteindre au moins 70 %.

> **Règle de l'étape.** Un test ne modifie jamais le code de production pour passer. Si un test révèle un comportement inattendu, arrêtez-vous et notez-le.

### 7.1 Préparer et mesurer le point de départ, à la main (10 min)

Le script du skill a besoin de deux outils. Vous les installez vous-même, pour savoir ce qu'il mesure.

```bash
git switch -c test/4-refus-virements
dotnet package add Microsoft.Testing.Extensions.CodeCoverage --project tests/MiniBank.Transfers.Tests
dotnet new tool-manifest
dotnet tool install dotnet-reportgenerator-globaltool
```

Ajoutez au `.gitignore` les fichiers produits :

```text
# Tests et couverture
TestResults/
coverage-report/
```

Mesurez :

```bash
bash .github/skills/integration-tests/scripts/coverage.sh; echo "code de sortie : $?"
```

**Vérifier :** le code de sortie est 1, avec une couverture d'environ 44 %. Ouvrez `coverage-report/SummaryGithub.md`.

**À relever :** la couverture, et les trois classes les moins couvertes.

### 7.2 Les trois refus, sans nommer le skill (15 min)

**Où :** VS Code, session neuve, agent **Agent**. Joignez l'issue #4 par **+** > **Issue**, puis envoyez un prompt qui **ne nomme pas** le skill :

```text
Traite l'issue jointe. Propose d'abord un plan.
```

**Vérifiez le déclenchement.** Dans la trace, l'agent lit `.github/skills/integration-tests/SKILL.md` avant d'écrire les tests.

Si le skill n'est pas chargé :
1. n'insistez pas dans la même session ;
2. améliorez la description du skill ;
3. ouvrez une session neuve et renvoyez le même prompt.

En dernier recours, appelez le skill explicitement, et notez-le :

```text
/integration-tests Couvre les trois refus de l'issue jointe : plafond journalier dépassé,
devise non supportée, solde insuffisant.
```

Relisez le plan, puis :

```text
Le plan me convient. Écris les tests des trois refus et lance-les.
Ne modifie aucun fichier sous src/.
```

**Vérifier, pour chaque refus :**
- le test contrôle le code HTTP **et** le titre du ProblemDetails : 422 « Plafond journalier dépassé », 422 « Devise non supportée », 409 « Solde insuffisant » ;
- il crée sa propre fabrique (`new TransfersApiFactory()`) ;
- aucun fichier sous `src/` n'est modifié.

Si un test des refus est rouge, le test est faux, pas le code :

```text
Ce test échoue : explique pourquoi, à partir de TransferService, sans modifier le code
de production. Le débit inclut-il les frais ? Le plafond est-il vérifié avant le débit ?
```

**À relever :** le prompt mot pour mot, l'endroit de la trace où le skill est chargé, le nombre d'essais, et la couverture après les trois refus (environ 50 %).

### 7.3 Atteindre le seuil (10 min)

Les trois refus ne suffisent pas. Dans la même session :

```text
Lance .github/skills/integration-tests/scripts/coverage.sh, lis coverage-report/SummaryGithub.md,
puis complète les branches non couvertes de Transfers jusqu'au seuil de 70 % : virements réussis
(même devise et devises différentes), consultation par identifiant, historique, autres refus.
Une fabrique par test, et aucun fichier sous src/ modifié.
```

**Vérifier :** le script finit en code 0. La couverture de référence est d'environ 85 %.

**À relever :** la couverture finale et le nombre de tests du projet.

### 7.4 Un test de bout en bout (12 min)

**Où :** Copilot CLI. Arrêtez d'abord toute instance de MiniBank lancée à la main.

```text
Crée le projet de tests tests/MiniBank.EndToEnd.Tests, avec Aspire.Hosting.Testing, qui référence
l'AppHost, et ajoute-le à MiniBank.slnx. Écris un seul test : un virement de 425 EUR de ACC-0001
vers ACC-0016 (compte en USD) envoyé au Gateway, qui doit répondre 201 avec une cotation de change.
Attends que le Gateway soit sain avant la requête.
```

**Vérifier :**
- le plan ne prévoit **aucune** doublure : toute l'application démarre ;
- le test dure une vingtaine de secondes ;
- `dotnet test --solution MiniBank.slnx` réussit.

### 7.5 Constater, puis expliquer (5 min)

```bash
bash .github/skills/integration-tests/scripts/coverage.sh
dotnet package add Microsoft.Testing.Extensions.CodeCoverage --project tests/MiniBank.EndToEnd.Tests
dotnet test --project tests/MiniBank.EndToEnd.Tests \
  --coverage --coverage-output-format cobertura --coverage-output e2e.cobertura.xml
grep -o 'name="MiniBank[^"]*"' TestResults/e2e.cobertura.xml | sort -u | head
```

**À relever :**
- la couverture de Transfers, inchangée par le test de bout en bout ;
- les assemblys présents dans le rapport du projet de bout en bout ;
- en une phrase, pourquoi ce test ne fait pas monter la couverture de Transfers.

### 7.6 Livrer (3 min)

**Où :** Copilot CLI.

```text
/review-diff aucun fichier sous src/ ne doit être modifié
```

```text
/ship 4
```

**Vérifier sur GitHub :** `Closes #4`, et aucun fichier sous `src/` :

```bash
gh pr view --json files --jq '.files[].path'
```

Fusionnez, puis revenez sur `main` à jour.

## Étape 8 — Issue #5 avec le skill `github-actions-dotnet` (50 min)

**Issue #5, « Mettre en place la CI ».** Aucune vérification automatique ne s'exécute sur les pull requests. Les tests et le seuil de couverture ne servent que si on pense à les lancer.

> **Règle de l'étape.** Rien de ce qui touche à `.github/workflows/` n'est fusionné sans avoir été relu ligne à ligne. Un SHA, un droit ou une commande que vous ne savez pas expliquer est refusé.

### 8.1 Le plan, sans nommer le skill (5 min)

Vérifiez que l'onglet **Actions** du dépôt autorise les workflows, puis créez la branche :

```bash
git switch -c ci/5-integration-continue
```

**Où :** Copilot CLI, session neuve.

```text
/plan Traite l'issue #5 : la CI sur les pull requests.
```

**Vérifier :** dans la trace, le skill `github-actions-dotnet` est chargé. `integration-tests` peut l'être aussi, pour les commandes de couverture.

En dernier recours, appelez le skill explicitement, et notez-le :

```text
/github-actions-dotnet Crée .github/workflows/ci.yml pour l'issue #5 : build, tests de Transfers
avec couverture, test de bout en bout, résumé de job, rapport en artefact, seuil de 70 % en
dernière étape.
```

### 8.2 Le workflow, relu ligne à ligne (10 min)

Relisez le plan : il prévoit `.github/workflows/ci.yml` et `scripts/seuil-couverture.sh`, qui lit le rapport Cobertura et sort en erreur sous 70 %. Puis :

```text
Applique le plan. Avant d'écrire, montre-moi le fichier ci.yml complet et explique chaque uses,
chaque droit et chaque commande.
```

**Relisez `ci.yml` avec cette grille :**
- déclencheurs `pull_request` et `push` sur `main`, et rien d'autre ;
- `permissions: contents: read` en tête, et aucun autre droit ;
- un job `build-test` sur `ubuntu-latest` ;
- chaque `uses` épinglé par un SHA identique à ceux de l'étape 3, version en commentaire ;
- `setup-dotnet` qui lit `global.json` ;
- un cache par `actions/cache`, avec une clé construite sur l'OS, `global.json`, `Directory.Packages.props`, les `.csproj` et `dotnet-tools.json` ;
- la restauration des paquets et des outils, puis le build ;
- les tests de Transfers avec couverture Cobertura, puis le test de bout en bout ;
- le rapport ReportGenerator, le résumé dans `$GITHUB_STEP_SUMMARY` et le rapport HTML en artefact ;
- le seuil de 70 % en **dernière** étape ;
- aucun `continue-on-error`, aucun `pull_request_target`, aucun secret.

Faites corriger tout écart. Par exemple :

```text
Le SHA de actions/cache ne correspond pas à celui que renvoie
gh api repos/actions/cache/commits/v6.1.0 --jq .sha. Reprends celui du skill, sans rien inventer.
```

### 8.3 Lancer localement les commandes du workflow (5 min)

```text
Lance dans l'ordre, en local, les commandes run de .github/workflows/ci.yml qui peuvent l'être,
et montre le résultat de chacune. Ne pousse rien.
```

**Vérifier :** chaque commande réussit, et le script de seuil finit en code 0. Approuvez chaque commande après l'avoir lue.

### 8.4 Pousser et lire le premier run (10 min)

```text
/ship 5
```

Puis, dans un terminal :

```bash
gh pr checks --watch
```

Le premier run, sans cache, prend quelques minutes. Si le run échoue, lisez l'étape en échec avant de demander une correction ; le workflow se corrige sur la branche.

**À relever :**
- la durée du run ;
- la couverture affichée dans le résumé du job ;
- la présence de l'artefact `coverage-report`.

Fusionnez la PR, puis revenez sur `main` à jour.

### 8.5 Rendre la CI obligatoire (10 min)

Sur GitHub, dans votre dépôt :

1. Ouvrez **Settings** > **Rules** > **Rulesets** > **New ruleset** > **New branch ruleset**.
2. Remplissez la page :
   - **Ruleset name :** `main-protegee` ;
   - **Enforcement status :** **Active** ;
   - **Target branches :** **Add target** > **Include default branch** ;
   - **Bypass list :** laissée vide.
3. Gardez les règles cochées par défaut, puis ajoutez :
   - **Require a pull request before merging**, avec **0** approbation requise, puisque vous travaillez seul ;
   - **Require status checks to pass**, puis **Add checks** et `build-test`.
4. Enregistrez avec **Create**.

Vérifiez, puis tentez une poussée directe sur `main`, qui doit être refusée :

```bash
gh ruleset check main
git switch main
git commit --allow-empty -m "test: poussée directe"
git push
git reset --soft HEAD~1      # retire le commit vide refusé
```

**À relever :** les règles actives, et le message de refus.

### 8.6 Une PR qui fait baisser la couverture (10 min)

```bash
git switch -c test/baisse-couverture
```

Supprimez les tests d'intégration des virements réussis et de l'historique, écrits à l'étape 7.3, puis :

```bash
bash .github/skills/integration-tests/scripts/coverage.sh; echo "code de sortie : $?"   # 1
git commit -am "test: retirer des tests d'intégration"
git push -u origin test/baisse-couverture
gh pr create --title "Baisse de couverture (démonstration)" --body "PR de démonstration, à ne pas fusionner."
```

**Vérifier sur la PR :**
- `build-test` échoue à l'étape du seuil ;
- le résumé du job affiche la couverture ;
- le bouton de fusion est bloqué.

Fermez ensuite la PR sans la fusionner. `--delete-branch` supprime la branche jetable, en local et sur GitHub :

```bash
git switch main
gh pr close test/baisse-couverture --delete-branch
```

## Étape 9 — Bilan du module (10 min)

```bash
git ls-files .github
```

On doit y trouver les trois fichiers d'instructions, les quatre commandes personnalisées, les deux skills outillés et `workflows/ci.yml`.

**À relever, pour chaque échelon :** ce qu'il a apporté, et la limite constatée pendant le TP.

| Échelon | Ce qu'il a apporté | Sa limite |
|---|---|---|
| 2. Instructions | | |
| 3. Commandes personnalisées | | |
| 4. Skills outillés | | |

Puis répondez à deux questions :
- que garantissent la CI et le ruleset, que les instructions et les skills ne garantissaient pas ?
- pendant une session, qu'est-ce qui empêche encore l'agent de lancer une commande dangereuse ou de lire un secret ?

La réponse à la seconde est la limite du module : **un skill aide, mais rien n'empêche l'erreur**. Elle ouvre le module 3 et ses hooks.

---

# Partie 3 — Validation

Le TP est validé lorsque les éléments suivants sont observables, sur `main` à jour :

| # | Critère | Preuve attendue |
|---:|---|---|
| 1 | Le kit est versionné | `git ls-files .github` liste les 15 fichiers du kit, livrés par une PR fusionnée |
| 2 | Les instructions sont chargées et suivies | Les trois fichiers sont vus sur les deux surfaces, et les trois questions de contrôle ont la bonne réponse « après » |
| 3 | Les commandes sont disponibles sur les deux surfaces | Les quatre commandes apparaissent dans le menu `/` de VS Code et dans `/skills list` ; `/expliquer` a répondu en citant ses sources, sans modifier de fichier |
| 4 | Les commandes laissent la décision à l'humain | `/ship` a proposé le commit avant de le faire et n'a rien fusionné ; `/review-diff` n'a rien modifié |
| 5 | L'issue #3 est livrée au modèle de l'équipe | La PR ferme l'issue #3 et contient Quoi, Pourquoi, Vérifié comment, Points d'attention et `Closes #3` |
| 6 | L'endpoint fonctionne par le Gateway | `GET /api/transfers/limits/ACC-0002` renvoie `dailyLimit`, `sentToday` et `remaining` ; `ACC-9999` renvoie un 404 au format ProblemDetails |
| 7 | Le skill de tests se charge seul | Un prompt qui ne nomme pas le skill, et l'endroit de la trace où son chargement est visible |
| 8 | Les refus de l'issue #4 sont testés | Un test par refus, qui vérifie le code HTTP et le titre du ProblemDetails |
| 9 | La couverture atteint le seuil | `coverage.sh` affiche au moins 0,70 et finit en code 0 ; avec `0.99` en argument, il finit en code 1 |
| 10 | Le code de production n'a pas bougé pour l'issue #4 | La PR de l'issue #4 ne contient aucun fichier sous `src/` |
| 11 | Le test de bout en bout passe, et son effet est expliqué | `dotnet test --solution MiniBank.slnx` réussit ; l'explication de la couverture inchangée est notée |
| 12 | Le workflow respecte les conventions | SHA vérifiés, `permissions: contents: read`, ni `continue-on-error` ni `pull_request_target`, seuil en dernière étape |
| 13 | La CI est verte sur une PR saine | `build-test` réussi sur la PR de l'issue #5, et l'issue #5 fermée |
| 14 | La CI est obligatoire sur `main` | `gh ruleset check main` exige `build-test` ; la poussée directe est refusée |
| 15 | Une baisse de couverture est bloquée | La PR de démonstration est fermée sans fusion, avec `build-test` en échec |

Commandes de contrôle :

```bash
git ls-files .github
gh issue list --state closed --limit 20
gh pr list --state merged --json number,title,closingIssuesReferences
gh pr list --state closed --json number,title,mergedAt
gh ruleset check main
dotnet test --solution MiniBank.slnx
bash .github/skills/integration-tests/scripts/coverage.sh; echo "code de sortie : $?"
```
