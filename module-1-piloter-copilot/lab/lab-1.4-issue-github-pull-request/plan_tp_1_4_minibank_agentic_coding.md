# TP 1.4 — De l’issue GitHub à la Pull Request
## Déroulement détaillé fondé sur le dépôt `agentic-coding-github-copilot` — branche `main`

**Durée officielle : 1 h 30** · **MiniBank** · **GitHub Copilot CLI + VS Code Agent**

> Ce document suit les consignes réelles du dépôt, notamment `application-minibank/scripts/issues.yaml`, le README du Lab 1.4, sa grille de comparaison et son fichier `validation.md`. Il ne remplace pas ces ressources : il explicite leur orchestration pédagogique.

## 1. Finalité pédagogique

Le TP part du dossier applicatif MiniBank fourni dans le dépôt pédagogique ; il ne suppose pas que les labs 1.1, 1.2 et 1.3 ont été réalisés. Les apprenants découvrent l’application existante, initialisent eux-mêmes un nouveau repository Git, ajoutent une documentation d’architecture générée à partir du code, puis publient le backlog de 11 Issues défini dans le YAML. Ils font ensuite traiter les deux premières Issues par Copilot selon deux surfaces différentes :

- Issue #1 : VS Code, mode Agent ;
- Issue #2 : Copilot CLI.

Les apprenants expérimentent un cycle logiciel complet : besoin métier → Issue → plan → test rouge → correctif → tests verts → revue du diff → Pull Request → revue humaine → merge.

## 2. Préparation avant la séance

### Pré-requis apprenant

- Le dépôt pédagogique `agentic-coding-github-copilot` est accessible pour récupérer le dossier `application-minibank/`. Les labs 1.1, 1.2 et 1.3 ne sont pas des prérequis.
- Le dossier de travail MiniBank a été créé en copiant uniquement le contenu de `application-minibank/` (voir section 3).
- MiniBank est ouverte à la racine du dossier de travail dans le terminal/VS Code.
- Le repository Git local est initialisé, le commit initial est poussé et `git status --short` ne retourne rien.
- .NET 10 installé et MiniBank compilable.
- GitHub CLI `gh` installée et authentifiée sur le compte de l’organisation d’atelier.
- Accès à l’organisation GitHub d’atelier et droit de créer un dépôt privé.
- Copilot CLI et extension GitHub Copilot de VS Code opérationnels.

Vérifications :

```bash
gh auth status
git status --short
dotnet build MiniBank.slnx
```

Copier hors du dossier MiniBank les deux ressources de travail :
- `ressources/grille-comparaison.md`
- `ressources/bibliotheque-prompts.md`

**Règle de sécurité du TP :** toute commande qui écrit sur GitHub (création de dépôt, push, création d’Issue ou de PR) doit être lue et approuvée individuellement. Ne pas approuver globalement une session. Refuser les changements hors du périmètre de l’Issue.

## 3. Créer un nouveau repository à partir du seul dossier MiniBank

Cette étape est importante : **le nouveau dépôt GitHub doit contenir uniquement l’application MiniBank**, et non l’ensemble du dépôt pédagogique `agentic-coding-github-copilot`. On ne pousse donc ni les autres modules, ni les labs, ni les ressources de formation.

### 3.1 Récupérer le dépôt pédagogique source

Dans un terminal, se placer dans le répertoire où l’on souhaite conserver les projets. **Il n’est pas nécessaire de créer un dossier avec `mkdir`** : `git clone` crée automatiquement le dossier du dépôt.

```bash
git clone --branch main --depth 1 \
  https://github.com/bassambhamed/agentic-coding-github-copilot.git
```

Le dépôt source est disponible dans le dossier `agentic-coding-github-copilot`. Il sert uniquement à récupérer les fichiers MiniBank ; il ne sera pas poussé vers le nouveau repository.

### 3.2 Créer le repository GitHub et copier manuellement MiniBank

1. Sur GitHub, créer un **nouveau repository privé** nommé, par exemple, `minibank-<login>`. Le créer vide : ne pas initialiser avec un README, un `.gitignore` ou une licence.
2. Copier l’URL HTTPS du nouveau repository et la conserver pour l’étape de configuration du remote.
3. Dans l’explorateur de fichiers, créer un dossier de travail local nommé `minibank-<login>` (ou choisir un dossier de travail déjà disponible).
4. Ouvrir côte à côte, dans l’explorateur de fichiers, les deux emplacements suivants :
   - **Source :** `agentic-coding-github-copilot/application-minibank/`
   - **Destination :** le dossier local `minibank-<login>/`
5. Dans le dossier source, afficher les fichiers cachés, sélectionner **tout le contenu** de `application-minibank` (y compris `.gitignore` et les autres fichiers de configuration cachés), puis copier-coller manuellement ce contenu directement dans le dossier destination.
6. Ne pas copier le dossier `.git` s’il existe dans la source. Ne pas copier le dossier parent `application-minibank` lui-même : copier uniquement ce qu’il contient.

Après la copie, le fichier de backlog doit se trouver directement à cet emplacement dans le nouveau repository :

```text
scripts/issues.yaml
```

Contrôler le résultat depuis un terminal ouvert dans le dossier destination :

```bash
cd minibank-<login>
pwd
ls -la
find . -maxdepth 2 -type f | sort | head -80
```

Le nouveau dossier doit contenir les fichiers de MiniBank (solution, sources, scripts, configuration et ressources applicatives), mais ne doit pas contenir `module-1-piloter-copilot/`, `module-2-...`, les autres applications ou les ressources générales du parcours.

> **À ne pas faire :** ne pas pousser le clone du dépôt de formation comme repository MiniBank. Ne pas copier le dossier `.git` du dépôt source. La copie des fichiers de MiniBank se fait manuellement dans l’explorateur de fichiers ; aucune commande `mkdir`, `rsync` ou script de copie n’est utilisée.

### 3.3 Initialiser Git, créer la documentation d’architecture et effectuer le premier push

Le dossier de destination est une simple copie de fichiers : il ne contient pas encore de repository Git. Il faut donc **initialiser Git avec `git init`**. Contrairement au scénario où l’on clone un repository vide, ici `git init` est nécessaire.

Depuis la racine de `minibank-<login>` :

```bash
git init
git branch -M main
git status --short
```

#### Créer `docs/architecture.md` avec Copilot

Le fichier `docs/architecture.md` n’est pas fourni dans le dossier MiniBank. Il doit être créé pendant ce TP, après une première exploration du code et avant le commit initial. Cette étape ne dépend pas des labs 1.1, 1.2 ou 1.3.

Lancer Copilot CLI à la racine du projet :

```bash
copilot
```

Lui demander d’analyser le code réellement présent et de produire une documentation d’architecture. Le dossier `docs/` peut être créé par Copilot si nécessaire ; ne pas inventer l’architecture ni ajouter de composants qui ne figurent pas dans le code :

```text
Analyse le projet MiniBank présent dans le repository courant.
Crée le fichier docs/architecture.md (crée le dossier docs s'il n'existe pas).
La documentation doit décrire uniquement ce que tu peux vérifier dans le code :
- les projets et leurs responsabilités ;
- le point d'entrée et les principaux composants ;
- les flux principaux entre les composants ;
- les dépendances externes et les technologies réellement utilisées ;
- un diagramme Mermaid de l'architecture.
Pour chaque élément incertain, indique explicitement qu'il reste à confirmer.
Ne modifie aucun fichier de code, de configuration ou de test. Ne crée pas de fichier supplémentaire.
Avant d'écrire le fichier, présente-moi les constats et le plan de la documentation.
```

Relire les constats et le diagramme proposés, puis autoriser la création du seul fichier `docs/architecture.md`. Vérifier ensuite le fichier dans VS Code ou avec :

```bash
cat docs/architecture.md
```

Si Copilot propose de modifier le code applicatif ou de créer d’autres fichiers, refuser ces modifications. L’objectif est uniquement de documenter l’existant.

#### Vérifier, committer et pousser

Le fichier `scripts/issues.yaml` doit être inclus tel quel dans le premier commit. **Ne pas le recréer, le déplacer, le réécrire ou demander à Copilot de le générer.** Il constitue la source de référence du backlog ; les véritables Issues GitHub seront créées plus tard à partir de ce fichier.

```bash
git status --short
git add .
git status --short
git commit -m "chore: initialiser le projet MiniBank"
git remote add origin <URL_HTTPS_DU_NOUVEAU_REPOSITORY>
git push -u origin main
```

Avant le commit, parcourir `git status --short` et vérifier que `scripts/issues.yaml` et `docs/architecture.md` figurent bien parmi les fichiers à versionner et qu’aucun fichier personnel, secret, fichier temporaire ou répertoire non lié à MiniBank n’est inclus. Si un fichier sensible est présent, l’exclure et vérifier le `.gitignore` avant de continuer.

Valider localement le projet :

```bash
dotnet build MiniBank.slnx
```

Si le nom ou l’emplacement de la solution diffère dans la copie, utiliser le fichier solution réellement présent à la racine et adapter les commandes des étapes suivantes en conséquence.

### 3.4 Vérifier le dépôt distant et l’authentification

Le repository GitHub privé a été créé à l’étape 3.2, puis relié au repository local initialisé avec `git init` à l’étape 3.3. Vérifier l’authentification et le remote :

```bash
gh auth status
git remote -v
git status
```

Le remote `origin` doit pointer vers le nouveau repository privé `minibank-<login>`. Le premier push de la branche `main` a été effectué à l’étape 3.3 après validation du commit initial.

À ce stade, le dépôt local MiniBank est prêt, avec son propre historique Git. Le dépôt distant contient déjà l’application MiniBank **et le fichier `scripts/issues.yaml` versionné dans le commit initial**. Il ne reste qu’à transformer les définitions YAML en véritables labels et Issues GitHub.

**Contrôle formateur avant de poursuivre :** demander à l’apprenant de montrer la racine du dossier `minibank-<login>/`, `git status` et `git remote -v`. Vérifier que le remote `origin` pointe bien vers le nouveau repository privé et non vers le dépôt pédagogique.

## 4. Comprendre le backlog réel avant de l’exécuter

Le fichier source est `application-minibank/scripts/issues.yaml` dans le dépôt pédagogique. Il a été copié sans modification dans le nouveau repository MiniBank et son chemin relatif est :

`scripts/issues.yaml`

Avant de lancer Copilot, ouvrir le fichier et vérifier qu’il est bien présent dans le repository GitHub (onglet Code) et dans le commit initial. Ne pas copier un autre fichier d’Issues et ne pas modifier le YAML pendant le TP.

Il définit **9 labels** et **11 Issues**. Les Issues sont ordonnées pour servir de fil conducteur aux labs suivants.

### Labels déclarés dans le YAML

| Label | Couleur | Signification |
|---|---:|---|
| `bug` | `d73a4a` | Comportement incorrect |
| `évolution` | `a2eeef` | Nouvelle fonctionnalité |
| `tests` | `0e8a16` | Tests et couverture |
| `ci-cd` | `1d76db` | Intégration et déploiement continus |
| `sécurité` | `b60205` | Secrets, vulnérabilités, durcissement |
| `docker` | `0db7ed` | Images de conteneur |
| `base-de-données` | `5319e7` | PostgreSQL, EF Core, migrations |
| `frontend` | `fbca04` | Interface web |
| `kubernetes` | `326ce5` | Déploiement Kubernetes |

GitHub peut déjà avoir des labels par défaut (par exemple `bug`). C’est normal ; le contrôle porte sur la présence des neuf labels définis par le YAML, avec les attributs attendus.

### Backlog des 11 Issues

| N° attendu | Lab associé | Titre | Label(s) |
|---:|---|---|---|
| #1 | 1.4 | Frais de virement en devise incorrects | `bug` |
| #2 | 1.4 | Libellé de devise manquant dans le relevé | `bug` |
| #3 | 2.2 | Ajouter l’endpoint « plafond restant du jour » | `évolution` |
| #4 | 2.3 | Couvrir les cas d’erreur des virements par des tests | `tests` |
| #5 | 2.4 | Mettre en place la CI | `ci-cd` |
| #6 | 3.1 | Supprimer les secrets du dépôt | `sécurité` |
| #7 | 3.2 | Conteneuriser les services | `docker`, `sécurité` |
| #8 | 3.3 | Persister les comptes dans PostgreSQL | `base-de-données` |
| #9 | 3.4 | Moderniser les écrans « comptes » et « virement » | `frontend` |
| #10 | 4.2 | Ajouter un endpoint de santé détaillé à FxRates | `évolution` |
| #11 | 4.2 | Déployer sur Kubernetes | `kubernetes`, `ci-cd` |

**Point pédagogique important :** les Issues #3 à #11 ne sont pas à réaliser pendant le TP 1.4. Elles constituent le backlog qui sera exploité dans les labs ultérieurs. Le TP 1.4 traite uniquement #1 et #2.

## 5. Déroulement pas à pas (1 h 30)

### Étape A — Créer les labels et les Issues à partir du YAML (20 min)

1. Se placer à la racine du dossier MiniBank.
2. Lancer Copilot CLI :

```bash
copilot
```

3. Le repository privé, le commit initial et le push de `main` ont déjà été réalisés. Le fichier `scripts/issues.yaml` est présent et versionné dans ce dépôt. Demander maintenant à Copilot de lire ce fichier et de créer uniquement les labels puis les Issues :

```text
Le repository GitHub privé existe déjà et la branche main est déjà poussée.
Lis scripts/issues.yaml sans le modifier. À partir de son contenu :
1. crée les labels décrits dans le fichier, avec leur couleur et leur description ;
2. crée ensuite les 11 issues, une par une et dans l'ordre du fichier,
   avec leur titre, leur corps et leurs labels.
Ne crée pas de repository, ne modifie pas le remote, ne modifie pas le YAML et ne crée rien d'autre :
ni issue de test, ni pull request.
```

4. Lire chaque commande proposée avant de l’approuver. Si Copilot propose un script pour enchaîner les créations, lire le script intégralement.
5. Vérifier le résultat sans demander au modèle de l’interpréter :

```text
!gh label list
!gh issue list --state all --limit 20
```

6. Vérifier la numérotation : les Issues doivent être #1 à #11, dans l’ordre du YAML. L’Issue #1 doit être « Frais de virement en devise incorrects » et l’Issue #11 « Déployer sur Kubernetes ».

**Arrêt obligatoire si la numérotation est différente.** Les numéros d’Issues ne sont jamais réutilisés et les labs suivants font référence à ces numéros.

7. Ouvrir le dépôt :

```text
!gh repo view --web
```

8. Observer `docs/architecture.md` et son diagramme Mermaid sur GitHub (ce fichier a été créé pendant la préparation du repository, avant le commit initial), puis quitter Copilot CLI :

```text
/exit
```

### Étape B — Traiter l’Issue #1 dans VS Code Agent (30 min)

**Problème métier :** un virement de 425,00 EUR vers un compte USD a été facturé 2,12 EUR de frais. La règle attend 0,5 % du montant, avec un minimum de 2,00 et un arrondi au centime le plus proche ; les demi-unités sont arrondies au centime supérieur. Le calcul donne 2,125, donc 2,13 EUR.

1. Sur GitHub, lire entièrement l’Issue #1 : constat, règle attendue, reproduction et critères d’acceptation.
2. Dans VS Code, ouvrir une nouvelle conversation en mode **Agent**. Joindre l’Issue #1 via `+` → `Issue`, ou coller son contenu.
3. Demander un plan :

```text
/plan Corrige l'issue jointe. Démarche imposée :
1. crée la branche fix/1-frais-de-virement depuis main ;
2. reproduis le constat par un test unitaire qui échoue, dans un projet de tests
   xUnit v3 tests/MiniBank.Transfers.Tests, ajouté à MiniBank.slnx, avec les versions
   de paquets dans Directory.Packages.props (gestion centralisée) ;
3. couvre la grille de frais : même devise, minimum, demi-centimes ;
4. montre-moi le test rouge avant toute correction ;
5. corrige avec le plus petit changement possible ;
6. lance dotnet build et les tests : tout doit passer.
Ne modifie rien d'autre que ce qu'exige l'issue.
```

4. Relire le plan : l’agent a-t-il identifié la cause ? Le périmètre est-il limité ? Corriger le plan si nécessaire, puis cliquer sur **Implement Plan**.
5. Approuver les commandes une par une. Avant le correctif, le test doit échouer pour la bonne raison : **2,13 attendu, 2,12 obtenu**. Un échec de compilation ou un test mal écrit ne constitue pas une preuve.
6. Après correction, vérifier que build et tests passent. Relire le diff fichier par fichier ; conserver uniquement ce qui relève de l’Issue #1.
7. Demander une revue sans modification :

```text
Relis le diff de la branche par rapport à main comme un relecteur exigeant :
respect des critères d'acceptation de l'issue, changements hors périmètre,
cas non testés. Ne modifie rien.
```

8. Demander à l’agent de committer, pousser et ouvrir la PR :

```text
Committe sur la branche avec un message clair, pousse-la, puis ouvre la pull request
avec gh. Description courte, en quatre parties : Quoi, Pourquoi, Vérifié comment,
Points d'attention. Termine par « Closes #1 ».
```

9. Sur GitHub, relire la PR : description factuelle, issue #1 visible dans **Development**, diff limité au besoin. Fusionner soi-même avec **Squash and merge**. Vérifier que l’Issue #1 se ferme automatiquement.
10. Revenir sur `main` à jour :

```bash
git switch main
git pull
```

### Étape C — Traiter l’Issue #2 dans Copilot CLI (25 min)

**Problème métier :** le relevé d’un compte ne précise pas la devise. L’API et l’écran « Compte » doivent afficher EUR, USD ou TND sans supprimer ni renommer les champs existants du contrat d’API.

1. Relancer Copilot CLI à la racine de MiniBank :

```bash
copilot
```

2. Charger l’Issue #2 et planifier :

```text
/plan Corrige l'issue #2. Crée d'abord la branche fix/2-devise-releve depuis main.
Le contrat d'API doit rester rétrocompatible. Ne modifie que ce qu'exige l'issue.
Vérification prévue : dotnet build, les tests existants, puis l'API et l'écran
« Compte » sur l'application lancée.
```

`#2` ajoute l’Issue au contexte. Relire et corriger le plan. Revenir ensuite au mode standard pour demander l’application du plan ; ne pas basculer accidentellement en mode Autopilot.

3. Approuver les commandes individuellement et refuser les changements hors périmètre.
4. Démarrer MiniBank dans un autre terminal :

```bash
dotnet run --project src/MiniBank.AppHost
```

5. Vérifier l’API, après lecture de la commande proposée par Copilot :

```bash
curl -s http://localhost:5080/api/accounts/ACC-0012/statement
```

La réponse doit indiquer la devise du compte et conserver les champs existants (`accountId`, `balance`, `lines`).
6. Dans le navigateur, ouvrir `http://localhost:5080`, puis **Clients** → un client → un compte. La devise doit apparaître à côté de chaque montant du relevé.
7. Demander la même revue du diff que pour l’Issue #1 :

```text
Relis le diff de la branche par rapport à main comme un relecteur exigeant :
respect des critères d'acceptation de l'issue, changements hors périmètre,
cas non testés. Ne modifie rien.
```

8. Demander l’ouverture d’une PR avec les quatre rubriques **Quoi, Pourquoi, Vérifié comment, Points d’attention**, et `Closes #2`. Lire et approuver les commandes.
9. Relire la PR sur GitHub, fusionner, vérifier la fermeture de l’Issue #2.
10. Arrêter MiniBank et revenir sur `main` à jour :

```bash
git switch main
git pull
```

### Étape D — Comparer les deux expériences (10 min)

Compléter `grille-comparaison.md`, conservée hors du dossier MiniBank.

Comparer pour les deux surfaces :
- contexte consommé (jetons/crédits) ;
- nombre et nature des approbations, commandes refusées ;
- qualité et taille du diff, changements hors périmètre ;
- qualité de la description de PR ;
- corrections que l’apprenant a dû effectuer lui-même.

Indicateurs à relever :
- Copilot CLI : `/context` et `/usage` ;
- VS Code : fenêtre de contexte de la session et tableau de bord Copilot ;
- nombre de fichiers modifiés, lignes ajoutées et supprimées dans chaque PR.

Faire verbaliser les différences : ergonomie, visibilité du contexte, contrôle des commandes, qualité du résultat et effort de supervision humaine.

### Étape E — Versionner la bibliothèque de prompts (5 min)

Compléter `bibliotheque-prompts.md` avec cinq prompts réellement testés :

1. expliquer un code inconnu (lab 1.1) ;
2. planifier une modification (labs 1.3 et 1.4) ;
3. écrire un test qui échoue (Issue #1) ;
4. relire un diff (Issues #1 et #2) ;
5. rédiger une description de PR (Issues #1 et #2).

Copier le document dans `docs/prompts.md`, puis versionner directement sur `main` :

```bash
git add docs/prompts.md
git commit -m "docs: bibliothèque de prompts"
git push
```

Il s’agit d’un document personnel, sans PR ni revue. À partir du module 2, ces prompts serviront de base aux commandes d’équipe.

## 6. Résultat attendu et validation

Le TP est validé lorsque les éléments suivants sont observables :

| Critère | Preuve attendue |
|---|---|
| Repository publié | Dépôt privé `<organisation>/minibank-<login>`, branche par défaut `main` |
| Backlog créé | Les 9 labels et les 11 Issues, dans l’ordre du YAML |
| Deux PR fusionnées | Une PR ferme l’Issue #1, une autre ferme l’Issue #2 |
| Issues fermées | #1 et #2 sont fermées par leurs PR |
| Non-régression Issue #1 | `dotnet test --solution MiniBank.slnx` passe et un test vérifie 2,13 EUR de frais pour 425 EUR |
| Issue #2 | L’API indique la devise, les champs `accountId`, `balance`, `lines` sont conservés et l’écran affiche la devise |
| PR vérifiables | Chaque description contient Quoi, Pourquoi, Vérifié comment, Points d’attention et `Closes #n` |
| Comparaison réalisée | Grille remplie pour les cinq critères |
| Capitalisation | `docs/prompts.md` contient les cinq prompts et est présent sur `main` |

Commandes de contrôle utiles :

```bash
gh repo view --json nameWithOwner,visibility,defaultBranchRef
gh label list
gh issue list --state all --limit 20
gh pr list --state merged --json number,title,closingIssuesReferences
gh issue list --state closed
dotnet test --solution MiniBank.slnx
```

## 7. Rôle du formateur

- Avant le TP : vérifier les comptes, l’accès à l’organisation d’atelier, `gh auth status`, Copilot CLI, VS Code et la compilation de MiniBank.
- Pendant la création du backlog : contrôler la bonne lecture du YAML et surtout la séquence exacte des Issues #1 à #11.
- Pendant chaque traitement : exiger un plan avant implémentation, un test rouge probant pour l’Issue #1, des tests verts, une revue humaine et un diff limité.
- Avant chaque merge : vérifier que la PR est liée à la bonne Issue et que `Closes #1` ou `Closes #2` est présent.
- En clôture : faire comparer les surfaces et demander ce que l’apprenant a dû vérifier ou corriger lui-même.

## 8. Questions de débriefing

1. Pourquoi créer les Issues dans l’ordre exact du YAML ?
2. Pourquoi le test rouge doit-il précéder le correctif ?
3. Qu’est-ce qui prouve que l’agent a corrigé le besoin métier et non simplement fait passer les tests ?
4. Pourquoi la revue du diff reste-t-elle nécessaire après les tests ?
5. Que déclenche `Closes #1` lors du merge ?
6. Quelles différences avez-vous observées entre VS Code Agent et Copilot CLI ?
7. Quelles consignes faudrait-il transformer en instructions versionnées ou commandes d’équipe ?

## 9. Limites et points d’attention

- Le TP 1.4 ne demande pas de développer MiniBank from scratch : il utilise le dossier applicatif fourni dans le dépôt pédagogique. En revanche, il ne suppose pas que les labs 1.1, 1.2 et 1.3 ont été réalisés ; la documentation d’architecture est créée pendant ce TP à partir du code existant.
- Le backlog comporte 11 Issues, mais seules #1 et #2 sont traitées dans ce TP.
- Le fichier YAML est un **fichier de données** : sa présence ne crée pas automatiquement les Issues. C’est Copilot CLI, guidé par le prompt du lab et utilisant `gh`, qui lit le fichier et exécute les créations.
- La fusion reste une décision humaine. L’agent propose et prépare ; l’apprenant vérifie et décide.
- Le dossier `correction/` doit rester hors de l’espace de travail MiniBank afin que l’agent ne puisse pas s’en inspirer.

## Sources du dépôt

- `README.md` — présentation, architecture pédagogique et parcours des labs.
- `module-1-piloter-copilot/lab/lab-1.4-issue-github-pull-request/README.md` — énoncé détaillé du TP.
- `application-minibank/scripts/issues.yaml` — définition exacte des labels et des 11 Issues.
- `module-1-piloter-copilot/lab/lab-1.4-issue-github-pull-request/validation.md` — critères de validation.
- `module-1-piloter-copilot/lab/lab-1.4-issue-github-pull-request/ressources/grille-comparaison.md` — comparaison VS Code / CLI.
