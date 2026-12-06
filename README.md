<p align="center">
  <img src="github-copilot.jpeg" alt="GitHub Copilot" width="640">
</p>

<h1 align="center">Agentic coding avec GitHub Copilot</h1>

<p align="center">
  <strong>Formation de 4 jours · 16 labs · une application fil rouge, MiniBank</strong><br>
  Dix échelons, des commandes natives aux plugins d'équipe.<br>
  <em>L'IA propose, l'ingénieur décide et vérifie.</em>
</p>

<p align="center">
  <img alt="GitHub Copilot" src="https://img.shields.io/badge/GitHub%20Copilot-VS%20Code%20%C2%B7%20CLI%20%C2%B7%20cloud-000000?logo=githubcopilot&logoColor=white">
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white">
  <img alt="Aspire 13" src="https://img.shields.io/badge/Aspire-13-512BD4">
  <img alt="Durée : 4 jours" src="https://img.shields.io/badge/dur%C3%A9e-4%20jours-6D6F71">
  <img alt="16 labs" src="https://img.shields.io/badge/labs-16-6D6F71">
  <img alt="Langue : français" src="https://img.shields.io/badge/langue-fran%C3%A7ais-6D6F71">
</p>

---

## Sommaire

- [À propos](#à-propos)
- [En bref](#en-bref)
- [Objectifs pédagogiques](#objectifs-pédagogiques)
- [Parcours des 4 jours](#parcours-des-4-jours)
- [La progression en dix échelons](#la-progression-en-dix-échelons)
- [Les cas d'usage couverts](#les-cas-dusage-couverts)
- [MiniBank, l'application fil rouge](#minibank-lapplication-fil-rouge)
- [Organisation du dépôt](#organisation-du-dépôt)
- [Démarrage rapide](#démarrage-rapide)
- [Module 1 — Piloter GitHub Copilot](#module-1--piloter-github-copilot)
- [Module 2 — Personnaliser Copilot](#module-2--personnaliser-copilot)
- [Module 3 — Sécuriser, spécialiser, connecter](#module-3--sécuriser-spécialiser-connecter)
- [Module 4 — Orchestrer, automatiser, exploiter](#module-4--orchestrer-automatiser-exploiter)
- [Six garde-fous, appliqués techniquement](#six-garde-fous-appliqués-techniquement)
- [Évaluation et livrables](#évaluation-et-livrables)
- [Prérequis](#prérequis)
- [Auteur](#auteur)

---

## À propos

Les assistants de complétion ont fait gagner quelques minutes par jour. Les **agents de codage** changent d'échelle : ils lisent le dépôt, planifient, éditent plusieurs fichiers, exécutent les tests et ouvrent la pull request. Le facteur limitant n'est plus le modèle, c'est la **méthode** :

- cadrer l'agent ;
- lui donner la mémoire du projet ;
- imposer des garde-fous qui ne dépendent pas de sa bonne volonté ;
- partager l'outillage avec l'équipe.

Chaque brique est apprise dans **GitHub Copilot**, sur ses surfaces (extension VS Code, Copilot CLI, agent cloud), qui lisent **une même configuration de dépôt**, versionnée dans le dossier `.github`.

Ce dépôt réunit les supports de la formation intra-entreprise **« Agentic coding avec GitHub Copilot »** : les slides des quatre modules, les énoncés des 16 labs avec leurs critères de validation, ressources et corrections, et l'application MiniBank sur laquelle tous les labs se déroulent.

## En bref

| | |
|---|---|
| **Public** | Développeurs full-stack, tech leads, développeurs IA, QA automation, support applicatif et exploitation |
| **Durée** | 4 modules d'une journée, 6 h de contenu chacun ; 4 jours consécutifs ou 2 + 2 |
| **Format** | Présentiel ou distanciel, 8 à 12 personnes, travail individuel |
| **Horaires** | 9 h 00 – 12 h 15 et 13 h 15 – 16 h 30, une pause de 15 min par demi-journée |
| **Pédagogie** | 31 supports de slides, 16 labs capstone compris ; environ deux tiers du temps en pratique |
| **Outils** | GitHub Copilot uniquement : extension VS Code, Copilot CLI, agent cloud, revue de code, MCP, GitHub Actions |

## Objectifs pédagogiques

À l'issue de la formation, chaque participant sait :

- piloter Copilot avec ses **commandes natives**, dans VS Code et dans le terminal : plan, contexte, approbations, retour arrière ;
- donner au projet une **mémoire versionnée**, capitaliser les prompts en **commandes d'équipe** et les savoir-faire en **skills** ;
- imposer des **garde-fous déterministes** par des hooks : secrets, actions destructrices, tests rouges, audit ;
- confier la relecture à des **agents personnalisés**, et ouvrir par **MCP** la base en lecture seule et un navigateur de test aux outils limités ;
- paralléliser avec des **sous-agents**, confier des issues à l'**agent cloud** et déployer par CI/CD sur Kubernetes ;
- analyser un **incident sous charge** de bout en bout, puis partager l'outillage en **plugin d'équipe**.

## Parcours des 4 jours

```mermaid
flowchart LR
  J1["Jour 1<br/>Piloter GitHub Copilot<br/>commandes natives"]
  J2["Jour 2<br/>Personnaliser Copilot<br/>instructions · commandes · skills"]
  J3["Jour 3<br/>Sécuriser, spécialiser, connecter<br/>hooks · agents · MCP"]
  J4["Jour 4<br/>Orchestrer, automatiser, exploiter<br/>sous-agents · agent cloud · plugins"]
  J1 --> J2 --> J3 --> J4
```

| Jour | Module | Échelons | Niveau | Slides | Labs |
|---|---|---|---|---|---|
| 1 | [Piloter GitHub Copilot](#module-1--piloter-github-copilot) | 1 | N1 | 8 supports, 2 h 15 | 1.1 à 1.4, 3 h 45 |
| 2 | [Personnaliser Copilot](#module-2--personnaliser-copilot) | 2 à 4 | N2 | 7 supports, 2 h | 2.1 à 2.4, 4 h |
| 3 | [Sécuriser, spécialiser, connecter](#module-3--sécuriser-spécialiser-connecter) | 5 à 7 | N3 | 8 supports, 2 h 05 | 3.1 à 3.4, 3 h 55 |
| 4 | [Orchestrer, automatiser, exploiter](#module-4--orchestrer-automatiser-exploiter) | 8 à 10 | N4 | 8 supports, 1 h 55 | 4.1 à 4.4, 4 h 05 |

## La progression en dix échelons

Les labs gravissent une **échelle de dix échelons**. Chaque échelon est introduit au moment où le précédent atteint sa limite, et toujours sur un cas d'usage concret de MiniBank. Chaque brique vit dans un fichier versionné du dépôt : configurée une fois, elle sert dans l'IDE, dans le terminal et dans l'agent cloud.

| # | Échelon | Ce qu'il apporte | La limite qui mène au suivant | Labs |
|---|---|---|---|---|
| 1 | **Commandes natives** | Piloter Copilot tel qu'il est livré : chat, mode agent, plan, CLI | « Il ignore nos conventions à chaque session » | 1.1 → 1.4 |
| 2 | **Instructions** | Mémoire projet versionnée | « Je retape les mêmes prompts tous les jours » | 2.1 |
| 3 | **Commandes d'équipe** | Prompts d'équipe réutilisables, appelés par `/nom` (skills à appel explicite) | « Il faut penser à l'appeler, et elle n'apporte ni script ni gabarit » | 2.2 |
| 4 | **Skills outillés** | Savoir-faire outillé (instructions, scripts, ressources), déclenché par sa description | « Un skill aide, mais rien n'empêche l'erreur » | 2.3, 2.4 |
| 5 | **Hooks** | Garde-fous déterministes, exécutés à chaque fois | « Un hook sait dire non, pas relire avec un regard neuf » | 3.1 |
| 6 | **Agents personnalisés** | Spécialistes aux outils restreints | « Il ne voit ni la base, ni le navigateur » | 3.2 |
| 7 | **MCP** | Accès borné aux systèmes | « Une revue complète sature la session » | 3.3, 3.4 |
| 8 | **Sous-agents** | Travail en parallèle, contexte isolé | « Un humain reste au clavier » | 4.1 |
| 9 | **Agent cloud et CI/CD** | Copilot sans terminal : issue → PR, revue, pipeline | « Chaque dépôt réinvente sa configuration » | 4.2, 4.3 |
| 10 | **Plugins et gouvernance** | Partager et encadrer l'outillage à l'échelle de l'équipe | — | 4.4 |

> [!NOTE]
> La prise en charge de chaque brique varie selon la surface (VS Code, Copilot CLI, agent cloud) et la version. GitHub Copilot évolue chaque semaine : les supports sont revérifiés sur la version courante avant chaque session.

## Les cas d'usage couverts

| Cas d'usage | Ce qui est réalisé | Labs |
|---|---|---|
| **GitHub : issues, PR, revue, agent cloud** | Backlog publié en issues, PR liées à leur issue, revue parallèle d'une PR, issue confiée à l'agent cloud | 1.4, 2.2, 4.1, 4.2 |
| **CI/CD GitHub Actions** | CI générée par un skill, seuil de couverture bloquant, ruleset ; CD vers Kubernetes derrière un environnement protégé | 2.4, 4.2 |
| **Tests d'intégration et couverture** | Tests des refus métier générés par un skill, couverture mesurée et seuillée, test de bout en bout | 2.3 |
| **Docker** | Images construites par le SDK .NET, non root, analysées par Trivy ; Dockerfile multi-étapes du frontend | 3.2, 3.4 |
| **Kubernetes** | Chart Helm généré par `aspire publish`, relu puis déployé sur kind ; redéploiement après incident | 4.2, 4.3 |
| **PostgreSQL** | Des données en dur à la base, migration relue ; base interrogée par MCP en lecture seule | 3.3, 4.3 |
| **Modernisation frontend** | D'AngularJS à Angular récent, tests de parité, parcours vérifié dans le navigateur par l'agent | 3.4 |
| **Test de charge k6** | Test de fumée bloquant dans la CD ; test de charge confronté au SLO p95 < 300 ms | 4.2, 4.3 |
| **Observabilité** | Tableau de bord Aspire dès le premier jour, puis Grafana : traces, métriques et logs d'un virement | 1.3, 4.3 |
| **Analyse des incidents** | Enquête en sous-agents parallèles, cause racine prouvée, correctif livré, post-mortem sans blâme | 4.3 |

## MiniBank, l'application fil rouge

Tous les labs se font sur **MiniBank**, une banque fictive construite pour la formation : des clients, leurs comptes en plusieurs devises, des virements avec frais et conversion de change.

- **Pile technique :** .NET 10, Aspire 13, microservices ASP.NET Core (Gateway YARP, Accounts, Transfers, FxRates) et frontend AngularJS 1.8 hérité.
- **Exécution :** uniquement en local, en processus natifs, sans Docker ni base de données ; toutes les données sont en mémoire et régénérées à chaque lancement.
- **Ce qui manque volontairement :** Git et GitHub, tests, base de données, conteneurs, CI/CD et Kubernetes. Tout cela est construit pendant les labs, avec les skills et les agents de GitHub Copilot.

Architecture, données de démonstration, API et règles métier : voir [`application-minibank/README.md`](application-minibank/README.md).

## Organisation du dépôt

```text
.
├── README.md
├── application-minibank/                  application fil rouge (.NET 10, Aspire 13)
├── module-1-piloter-copilot/
│   ├── slides/
│   │   └── <nn>-<titre>.pdf               un support par séquence, numéroté dans l'ordre du module
│   └── lab/
│       └── lab-<n>.<m>-<titre>/
│           ├── README.md                  énoncé : contexte, objectifs, étapes, livrable
│           ├── validation.md              critères de validation observables
│           ├── ressources/                fichiers de départ fournis (gabarits, scripts, fiches)
│           └── correction/                corrigé et lots de rattrapage, un par pull request
├── module-2-personnaliser-copilot/
├── module-3-securiser-specialiser-connecter/
└── module-4-orchestrer-automatiser-exploiter/
```

- **Validation.** Chaque lab se valide sur les critères observables de son `validation.md` (commandes à lancer, fiche remplie) et par la revue du formateur.
- **Corrections et rattrapage.** Le dossier `correction/` d'un lab contient le corrigé des étapes à questions et un lot de fichiers par pull request, qui reproduit l'arborescence de MiniBank. Un stagiaire en retard applique les lots des labs précédents, dans l'ordre, depuis la racine de MiniBank (`cp -R <lot>/. .`) ; le `README.md` de chaque correction donne les commandes `git` et `gh` correspondantes.
- **Fichiers propres à un lab.** Configuration du cluster kind, pile d'observabilité, scripts de charge k6 : ils sont fournis dans le dossier `ressources/` du lab qui les utilise, jamais dans MiniBank.

## Démarrage rapide

1. **Cloner ce dépôt**, puis copier MiniBank **hors** du clone. Au lab 1.2, le dossier MiniBank devient votre propre dépôt Git ; ouvert seul dans VS Code, il tient aussi les corrections hors de portée de l'agent.

   ```bash
   git clone <url-de-ce-dépôt> formation-agentic-coding
   cp -R formation-agentic-coding/application-minibank ~/minibank
   cd ~/minibank
   ```

   Sous Windows, copiez le dossier avec l'Explorateur ou `Copy-Item -Recurse`.

2. **Compiler et lancer MiniBank** (seul le SDK .NET 10 est nécessaire) :

   ```bash
   dotnet build MiniBank.slnx
   dotnet run --project src/MiniBank.AppHost
   ```

   | Adresse | Contenu |
   |---|---|
   | http://localhost:5080 | Frontend MiniBank et API, par le Gateway |
   | http://localhost:15080 | Tableau de bord Aspire : ressources, logs, traces, métriques (lien de connexion affiché dans la console) |

3. **Commencer par le [lab 1.1](module-1-piloter-copilot/lab/lab-1.1-prise-en-main-extension-vscode/README.md)**, avec le dossier `~/minibank` ouvert à sa racine dans VS Code.

---

## Module 1 — Piloter GitHub Copilot

> **Jour 1** · échelon 1 · niveau N1 · [`module-1-piloter-copilot/`](module-1-piloter-copilot/)

**Objectif.** Prendre en main Copilot dans VS Code et dans le terminal, avec ses seules commandes natives, puis mener une session complète de l'issue GitHub à la pull request.

### Déroulé

| Créneau | Séquence | Durée |
|---|---|---|
| Matin | Slides 01 à 05 | 1 h 25 |
| Matin | Lab 1.1 Prise en main de l'extension VS Code | 45 min |
| Matin | Lab 1.2 Prise en main de Copilot CLI | 45 min |
| Après-midi | Slide 06 | 20 min |
| Après-midi | Lab 1.3 Mode agent : comprendre MiniBank | 45 min |
| Après-midi | Slide 07 | 15 min |
| Après-midi | Lab 1.4 De l'issue GitHub à la pull request | 1 h 30 |
| Après-midi | Slide 08 | 15 min |

### Slides

| # | Support | Durée | Contenu |
|---|---|---|---|
| 01 | [Introduction](module-1-piloter-copilot/slides/01-introduction.pdf) | 20 min | Objectifs, tour de table ; les 4 modules et les dix échelons ; MiniBank ; les six garde-fous (R1 à R6) |
| 02 | [LLM et agents pour le code](module-1-piloter-copilot/slides/02-llm-et-agents-pour-le-code.pdf) | 20 min | Tokens, fenêtre de contexte, coût, non-déterminisme, API inventées ; la boucle lire → planifier → éditer → exécuter → vérifier |
| 03 | [Les surfaces GitHub Copilot](module-1-piloter-copilot/slides/03-surfaces-github-copilot.pdf) | 15 min | Extension VS Code, Copilot CLI, application, agent cloud, revue de code ; la configuration partagée ; licences, modèles, consommation |
| 04 | [Prompting orienté code](module-1-piloter-copilot/slides/04-prompting-oriente-code.pdf) | 15 min | Rôle, tâche, contexte, critères d'acceptation ; décomposition, exemples ; versions et conventions explicites |
| 05 | [Les commandes natives](module-1-piloter-copilot/slides/05-commandes-natives.pdf) | 15 min | VS Code : modes Ask, Agent et Plan, `/plan`, `/compact`, `/fork`, `#<fichier>`, `#selection` ; CLI : `/model`, `/context`, `/permissions`, `/usage`, `@fichier`, `!commande`, `--deny-tool` |
| 06 | [Mode agent : plan, approbations, points de contrôle](module-1-piloter-copilot/slides/06-mode-agent.pdf) | 20 min | Aucun fichier édité avant un plan validé ; niveaux d'approbation ; points de contrôle, qui ne défont pas les commandes du terminal |
| 07 | [GitHub dans la boucle](module-1-piloter-copilot/slides/07-github-dans-la-boucle.pdf) | 15 min | Issue → branche → PR liée (`Closes #n`) ; modèles d'issue et de PR ; `gh` ; une bonne description de PR |
| 08 | [Synthèse et quiz N1](module-1-piloter-copilot/slides/08-synthese-et-quiz-n1.pdf) | 15 min | De l'IDE au terminal : ce qui se transpose, ce qui diffère ; quiz N1 |

### Labs

#### [Lab 1.1 — Prise en main de l'extension VS Code](module-1-piloter-copilot/lab/lab-1.1-prise-en-main-extension-vscode/README.md)
`45 min` · échelon 1 · comprendre un dépôt inconnu

- Complétion en ligne et suggestions de prochaine modification sur `TransferFeeCalculator.cs`.
- Mode Ask : faire expliquer le calcul des frais sans contexte, puis avec `#<fichier>` et `#selection`, et comparer.
- Cinq questions sur MiniBank, en exigeant que Copilot cite ses fichiers sources.
- `/compact` sur une conversation longue, puis `/fork` pour explorer une hypothèse sans perdre le fil.

**Validation :** fiche des cinq réponses avec leurs sources ; une question piège pour détecter une invention.

#### [Lab 1.2 — Prise en main de Copilot CLI](module-1-piloter-copilot/lab/lab-1.2-prise-en-main-copilot-cli/README.md)
`45 min` · échelon 1 · comprendre un dépôt inconnu

- Installer Copilot CLI, se connecter et accorder la confiance au dossier MiniBank.
- Faire initialiser le dépôt Git par Copilot, puis relire et valider le premier commit.
- Explorer avec `@fichier`, observer `/context`, changer de modèle avec `/model`.
- Distinguer `!dotnet build` (sortie hors du contexte) d'un build lancé par l'agent, qui en analyse les avertissements.
- Régler les permissions : `/permissions`, puis `--deny-tool 'shell(rm)'` et refus constaté ; consommation suivie avec `/usage`.

**Validation :** dépôt Git initialisé avec un premier commit ; refus de `rm` capturé ; build lancé depuis la CLI.

#### [Lab 1.3 — Mode agent : comprendre MiniBank](module-1-piloter-copilot/lab/lab-1.3-mode-agent-comprendre-minibank/README.md)
`45 min` · échelon 1 · dépôt inconnu, premier contact avec l'observabilité

- `/plan` : plan de cartographie (services, dépendances, chemin d'un virement), validé avant toute action.
- MiniBank démarrée par l'agent, chaque commande approuvée ; virement suivi dans le **tableau de bord Aspire** (trace distribuée Gateway → Transfers → FxRates, logs structurés).
- `docs/architecture.md` rédigé par l'agent, puis relu et corrigé.
- Modification hasardeuse demandée volontairement, puis **point de contrôle restauré**.

**Validation :** `docs/architecture.md` décrit correctement les quatre services, le frontend et le stockage en mémoire ; arbre de travail propre après restauration.

#### [Lab 1.4 — De l'issue GitHub à la pull request](module-1-piloter-copilot/lab/lab-1.4-issue-github-pull-request/README.md)
`1 h 30` · échelon 1 · GitHub

- Dans Copilot CLI : MiniBank publiée sur un dépôt personnel de l'organisation d'atelier, puis labels et issues #1 à #11 créés depuis le backlog fourni (`scripts/issues.yaml`).
- Issue #1, « Frais de virement en devise incorrects », dans VS Code en mode agent : test rouge, plan, correctif, test vert, PR avec `Closes #1`, relue puis fusionnée.
- Issue #2, « Libellé de devise manquant dans le relevé », dans Copilot CLI : `#2` pour charger l'issue, `/plan`, correctif, PR via `gh`, relue puis fusionnée.
- Les deux sessions comparées : contexte consommé, approbations demandées, qualité du diff et de la description.
- Bibliothèque de cinq prompts de référence versionnée dans `docs/prompts.md`.

**Validation :** deux PR fusionnées, liées à leur issue ; tests verts ; test de non-régression présent.

> **Livrable du module :** deux PR propres et une bibliothèque de cinq prompts de référence.
>
> **La limite du module :** l'agent ignore nos conventions.

---

## Module 2 — Personnaliser Copilot

> **Jour 2** · échelons 2 à 4 · niveau N2 · [`module-2-personnaliser-copilot/`](module-2-personnaliser-copilot/)

**Objectif.** Donner à Copilot la mémoire du projet, transformer les prompts répétés en commandes d'équipe, puis encoder les savoir-faire en skills.

**Cas d'usage :** GitHub (flux de PR), tests d'intégration et couverture, CI GitHub Actions.

### Déroulé

| Créneau | Séquence | Durée |
|---|---|---|
| Matin | Slides 01, 02 | 30 min |
| Matin | Lab 2.1 Mémoire projet | 45 min |
| Matin | Slide 03 | 20 min |
| Matin | Lab 2.2 Commandes d'équipe | 45 min |
| Matin | Slides 04, 05 | 45 min |
| Après-midi | Lab 2.3 Skill de tests d'intégration et couverture | 1 h 15 |
| Après-midi | Slide 06 | 15 min |
| Après-midi | Lab 2.4 Skill de CI GitHub Actions | 1 h 15 |
| Après-midi | Slide 07 | 10 min |

### Slides

| # | Support | Durée | Contenu |
|---|---|---|---|
| 01 | [Rappel et limite du module 1](module-2-personnaliser-copilot/slides/01-rappel-et-limite-du-module-1.pdf) | 10 min | L'agent ignore nos conventions : démonstration en direct |
| 02 | [Mémoire projet : les instructions](module-2-personnaliser-copilot/slides/02-memoire-projet-les-instructions.pdf) | 20 min | `.github/copilot-instructions.md`, `/init` ; instructions par chemin (`applyTo`) ; `AGENTS.md` ; niveaux et priorités ; mémoire apprise contre instructions versionnées |
| 03 | [Commandes d'équipe](module-2-personnaliser-copilot/slides/03-commandes-d-equipe.pdf) | 20 min | Skills à appel explicite (`disable-model-invocation: true`), appelés par `/nom` ; `/skills list` ; les prompt files, mécanisme précédent ; relues en PR comme du code |
| 04 | [Skills](module-2-personnaliser-copilot/slides/04-skills.pdf) | 25 min | `SKILL.md`, scripts et ressources, divulgation progressive ; une description qui déclenche ; format ouvert ; quelle granularité pour quel savoir-faire |
| 05 | [Tests d'intégration .NET 10 et couverture](module-2-personnaliser-copilot/slides/05-tests-d-integration-et-couverture.pdf) | 20 min | WebApplicationFactory et doublures ; Aspire.Hosting.Testing, hors processus ; Microsoft Code Coverage, ReportGenerator, seuil vérifié par script |
| 06 | [GitHub Actions pour .NET](module-2-personnaliser-copilot/slides/06-github-actions-pour-dotnet.pdf) | 15 min | Permissions minimales, actions épinglées, cache NuGet ; résumé de job ; vérifications obligatoires par ruleset |
| 07 | [Synthèse et quiz N2](module-2-personnaliser-copilot/slides/07-synthese-et-quiz-n2.pdf) | 10 min | Ce que chaque brique du module apporte ; quiz N2 |

### Labs

#### [Lab 2.1 — Mémoire projet](module-2-personnaliser-copilot/lab/lab-2.1-memoire-projet/README.md)
`45 min` · échelon 2 · conventions d'équipe

- Premier jet généré par `/init` dans la CLI, puis corrigé à la main : `decimal` pour les montants, minimal APIs, `ServiceDefaults` dans chaque service, xUnit et nommage des tests, commandes de lancement et de test.
- Instructions par chemin : `tests.instructions.md` (`applyTo: tests/**`) et `web.instructions.md` (`applyTo: src/MiniBank.Web*/**`).
- Chargement vérifié dans une nouvelle session : `/instructions` dans la CLI, « Chat: Open Customizations » dans VS Code.
- Question piège posée dans l'IDE et dans la CLI : « quel type pour un montant ? ».

**Validation :** instructions présentes ; bonne réponse à la question piège sur les deux surfaces.

#### [Lab 2.2 — Commandes d'équipe](module-2-personnaliser-copilot/lab/lab-2.2-commandes-d-equipe/README.md)
`45 min` · échelon 3 · GitHub (flux de PR)

- Trois commandes, skills à appel explicite dans `.github/skills/` :
  - `/ship` : branche, commit conventionnel, PR argumentée liée à l'issue ;
  - `/review-diff` : revue du diff contre `main` selon une check-list ;
  - `/nouvel-endpoint` : endpoint et service passés en arguments, annoncés par `argument-hint`.
- Issue #3, « Ajouter l'endpoint plafond restant du jour », livrée avec `/nouvel-endpoint`, `/review-diff`, puis `/ship`.
- Commandes appelées dans VS Code et dans Copilot CLI ; ce qu'elles ne font pas seules mène aux skills outillés.

**Validation :** trois commandes versionnées dans `.github/skills/` ; PR de l'issue #3 conforme au modèle produit par `/ship`.

#### [Lab 2.3 — Skill de tests d'intégration et couverture](module-2-personnaliser-copilot/lab/lab-2.3-skill-tests-integration-couverture/README.md)
`1 h 15` · échelon 4 · tests d'intégration et couverture

- Skill `integration-tests` : `SKILL.md`, gabarit de classe de test WebApplicationFactory avec doublures d'Accounts et de FxRates, script `coverage.sh` (tests, couverture, rapport ReportGenerator).
- Issue #4 : tests des branches non couvertes générés avec le skill (plafond journalier, devise non supportée, solde insuffisant), puis suite complétée jusqu'au seuil à partir du rapport de couverture.
- Test de bout en bout Aspire.Hosting.Testing (virement Gateway → Transfers → FxRates), et constat qu'il ne fait **pas** monter la couverture : pourquoi ?

**Validation :** tests verts ; couverture de lignes de Transfers ≥ 70 % ; skill déclenché sans être nommé dans le prompt.

#### [Lab 2.4 — Skill de CI GitHub Actions](module-2-personnaliser-copilot/lab/lab-2.4-skill-ci-github-actions/README.md)
`1 h 15` · échelon 4 · CI GitHub Actions

- Skill `github-actions-dotnet` : conventions d'équipe et gabarit de workflow (actions épinglées par SHA, `permissions` minimales, cache NuGet par `actions/cache`, seuil de couverture bloquant, résumé de job).
- Issue #5 : `.github/workflows/ci.yml` généré par le skill, puis relu ligne à ligne.
- CI rendue obligatoire sur `main` par un ruleset.
- PR qui retire des tests et fait baisser la couverture : blocage constaté, puis PR fermée.

**Validation :** CI verte sur une PR saine, rouge sur la PR qui fait baisser la couverture ; ruleset actif.

> **Livrable du module :** instructions, trois commandes et deux skills versionnés dans `.github`.
>
> **La limite du module :** un skill aide, mais rien n'empêche l'erreur.

---

## Module 3 — Sécuriser, spécialiser, connecter

> **Jour 3** · échelons 5 à 7 · niveau N3 · [`module-3-securiser-specialiser-connecter/`](module-3-securiser-specialiser-connecter/)

**Objectif.** Rendre certaines erreurs impossibles par des hooks, confier la relecture à des agents spécialisés, et ouvrir à Copilot la base en lecture seule et un navigateur de test pilotable, avec une liste d'outils limitée.

**Cas d'usage :** secrets, Docker, PostgreSQL, modernisation frontend.

### Déroulé

| Créneau | Séquence | Durée |
|---|---|---|
| Matin | Slides 01, 02 | 35 min |
| Matin | Lab 3.1 Hooks : les garde-fous | 45 min |
| Matin | Slides 03, 04 | 35 min |
| Matin | Lab 3.2 Agents personnalisés et Docker | 1 h |
| Après-midi | Slides 05, 06 | 35 min |
| Après-midi | Lab 3.3 MCP PostgreSQL | 1 h |
| Après-midi | Slide 07 | 10 min |
| Après-midi | Lab 3.4 MCP Playwright : modernisation du frontend | 1 h 10 |
| Après-midi | Slide 08 | 10 min |

### Slides

| # | Support | Durée | Contenu |
|---|---|---|---|
| 01 | [Rappel et limite du module 2](module-3-securiser-specialiser-connecter/slides/01-rappel-et-limite-du-module-2.pdf) | 10 min | Un skill aide, mais rien n'empêche de committer un secret : démonstration |
| 02 | [Hooks : les garde-fous déterministes](module-3-securiser-specialiser-connecter/slides/02-hooks-les-garde-fous-deterministes.pdf) | 25 min | `.github/hooks/*.json`, événements `preToolUse`, `postToolUse`… ; refus motivé ; secrets, commandes destructrices, tests rouges ; audit hors dépôt ; un hook lent ne protège rien ; protection des pushs et rulesets |
| 03 | [Agents personnalisés](module-3-securiser-specialiser-connecter/slides/03-agents-personnalises.pdf) | 25 min | `.github/agents/*.agent.md` : description, outils, modèle, consignes ; planifier → implémenter → relire, validation humaine à chaque passage ; l'équipe de relecteurs MiniBank |
| 04 | [Conteneurs .NET 10](module-3-securiser-specialiser-connecter/slides/04-conteneurs-dotnet-10.pdf) | 10 min | Images construites par le SDK (`dotnet publish /t:PublishContainer`), non root par défaut ; Dockerfile multi-étapes ; Trivy |
| 05 | [MCP : principes et sécurité](module-3-securiser-specialiser-connecter/slides/05-mcp-principes-et-securite.pdf) | 25 min | `.mcp.json`, `~/.copilot/mcp-config.json`, `/mcp` ; serveurs PostgreSQL, Playwright, GitHub, Aspire ; droits bornés par construction ; gouvernance, injection et exfiltration (R6) |
| 06 | [PostgreSQL avec Aspire et EF Core](module-3-securiser-specialiser-connecter/slides/06-postgresql-avec-aspire-et-ef-core.pdf) | 10 min | Base déclarée dans l'AppHost, migrations, seed déterministe, rôles |
| 07 | [Moderniser un frontend sans régression](module-3-securiser-specialiser-connecter/slides/07-moderniser-un-frontend-sans-regression.pdf) | 10 min | Inventaire, tests de parité, migration écran par écran, vérification dans le navigateur |
| 08 | [Synthèse et quiz N3](module-3-securiser-specialiser-connecter/slides/08-synthese-et-quiz-n3.pdf) | 10 min | Ce que hooks, agents et MCP ont rendu possible ; quiz N3 |

### Labs

#### [Lab 3.1 — Hooks : les garde-fous](module-3-securiser-specialiser-connecter/lab/lab-3.1-hooks-garde-fous/README.md)
`45 min` · échelon 5 · secrets et sécurité

- `.github/hooks/garde-fous.json` et son script `preToolUse`, testé sur des appels d'exemple avant activation :
  - refus d'écrire un secret ;
  - refus de `rm -rf`, `git push --force`, `DROP` / `TRUNCATE` (serveurs MCP compris), `kubectl delete` ;
  - refus de `git commit` tant que la compilation ou les tests rapides sont rouges.
- Hooks `postToolUse` et `postToolUseFailure` qui journalisent chaque action **hors du dépôt**, secrets masqués.
- Refus constatés en session, et limite observée : un commit fait dans le terminal n'est pas vérifié.
- Issue #6 : secrets retirés d'`appsettings.json` au profit des paramètres Aspire et des user-secrets, contrôle par `detect-secrets`.
- Protection des pushs activée, puis vérifiée par une tentative.

**Validation :** chaque action interdite est refusée avec sa raison ; journal d'audit alimenté, hors du dépôt, sans secret en clair ; plus aucun secret dans le dépôt ; push d'un secret bloqué.

#### [Lab 3.2 — Agents personnalisés et Docker](module-3-securiser-specialiser-connecter/lab/lab-3.2-agents-personnalises-docker/README.md)
`1 h` · échelon 6 · Docker

- Quatre agents relecteurs (`security-reviewer`, `db-reviewer`, `test-reviewer`, `a11y-reviewer`) et un `planificateur`, aux outils en **lecture seule** (`["read", "search"]`).
- Enchaînement planifier → implémenter → relire, avec une validation humaine à chaque changement d'agent.
- Issue #7 : les quatre services .NET conteneurisés par le SDK, utilisateur et ports vérifiés par `docker inspect`, images analysées par Trivy, dépendance vulnérable traitée.
- Relecture par `security-reviewer` à partir des sorties collées (utilisateur, ports exposés, image de base et taille, état de santé), corrections, rapport joint à la PR.

**Validation :** images construites ; utilisateur non root vérifié (`docker inspect`) ; aucune vulnérabilité haute ni critique ; rapport de revue joint à la PR.

#### [Lab 3.3 — MCP PostgreSQL : de la donnée en dur à la base](module-3-securiser-specialiser-connecter/lab/lab-3.3-mcp-postgresql/README.md)
`1 h` · échelon 7 · PostgreSQL

- Issue #8 : migration d'Accounts planifiée avec `planificateur`, puis implémentée : PostgreSQL et base `accountsdb` dans l'AppHost, rôle `mcp_readonly` au mot de passe généré, EF Core et migration `InitialCreate`, seed reprenant les données en dur, test de bout en bout sur la base réelle.
- Migration relue par `db-reviewer` : types, contraintes, index, réversibilité.
- Serveur MCP PostgreSQL branché en mode `restricted` avec le rôle `mcp_readonly`, mot de passe hors de `.mcp.json`.
- Soldes interrogés, puis **écriture refusée** : par le serveur, par le hook, puis par les droits du rôle ; trace lue dans le journal.
- MCP Aspire branché (`aspire agent init`) : ce qu'il écrit relu, outils limités, état des ressources et logs d'Accounts lus par Copilot.

**Validation :** Accounts lit PostgreSQL, avec les mêmes données de départ ; tests d'intégration verts ; serveurs MCP limités à leurs outils, sans secret dans le dépôt ; écriture via MCP refusée et tracée.

#### [Lab 3.4 — MCP Playwright : modernisation du frontend](module-3-securiser-specialiser-connecter/lab/lab-3.4-mcp-playwright-frontend/README.md)
`1 h 10` · échelon 7 · modernisation frontend, Docker

- Écran AngularJS inventorié par `planificateur` : routes, appels d'API, textes, règles d'affichage.
- Comportement existant capturé par des tests Playwright de parité, lancés d'abord sur l'ancien frontend ; chaque échec tranché.
- Issue #9 : écrans « Compte » et « Nouveau virement » migrés vers Angular 22 (composants standalone, signals, formulaires typés).
- Parcours vérifié **dans le navigateur** par l'agent via MCP Playwright (profil isolé, origines et outils limités) : états chargement, erreur, vide.
- Revue `a11y-reviewer`, audit axe et test au clavier.
- Dockerfile multi-étapes du frontend (nginx non privilégié), image analysée par Trivy, suite de parité relancée sur l'image.

**Validation :** tests de parité et de sécurité verts sur le nouveau frontend ; aucun bloquant d'accessibilité ; image du frontend construite, non root, sans vulnérabilité haute ni critique.

> **Livrable du module :** garde-fous actifs, équipe de relecteurs, PostgreSQL en lecture seule, navigateur de test pilotable avec une liste d'outils limitée.
>
> **La limite du module :** une revue complète sature la session.

---

## Module 4 — Orchestrer, automatiser, exploiter

> **Jour 4** · échelons 8 à 10 · niveau N4 · [`module-4-orchestrer-automatiser-exploiter/`](module-4-orchestrer-automatiser-exploiter/)

**Objectif.** Paralléliser avec des sous-agents, faire travailler Copilot sans terminal, déployer sur Kubernetes, puis analyser un incident sous charge de bout en bout. Partager l'outillage pour finir.

**Cas d'usage :** GitHub (revue, agent cloud), CI/CD vers Kubernetes, k6, observabilité, analyse d'incidents.

### Déroulé

| Créneau | Séquence | Durée |
|---|---|---|
| Matin | Slides 01, 02 | 20 min |
| Matin | Lab 4.1 Sous-agents : revue parallèle d'une PR | 45 min |
| Matin | Slides 03, 04 | 35 min |
| Matin | Lab 4.2 Agent cloud et CD vers Kubernetes | 1 h 15 |
| Après-midi | Slides 05, 06 | 20 min |
| Après-midi | Lab 4.3 Capstone : incident sous charge | 1 h 45 |
| Après-midi | Slide 07 | 15 min |
| Après-midi | Lab 4.4 Plugin d'équipe | 20 min |
| Après-midi | Slide 08 | 25 min |

### Slides

| # | Support | Durée | Contenu |
|---|---|---|---|
| 01 | [Rappel et limite du module 3](module-4-orchestrer-automatiser-exploiter/slides/01-rappel-et-limite-du-module-3.pdf) | 5 min | Une revue complète sature la session et valide par complaisance |
| 02 | [Sous-agents et orchestration](module-4-orchestrer-automatiser-exploiter/slides/02-sous-agents-et-orchestration.pdf) | 15 min | Contexte isolé, outils restreints, exécution en parallèle ; délégation par l'outil `task` ; `/fleet`, `/tasks`, `/context` ; quand paralléliser, quand rester séquentiel |
| 03 | [Copilot sans terminal](module-4-orchestrer-automatiser-exploiter/slides/03-copilot-sans-terminal.pdf) | 20 min | Agent cloud : issue assignée, `/delegate`, `@copilot`, `copilot-setup-steps.yml`, pare-feu ; revue de code automatique ; `copilot -p` dans Actions ; `/autopilot` derrière hooks et bac à sable |
| 04 | [Kubernetes avec Aspire](module-4-orchestrer-automatiser-exploiter/slides/04-kubernetes-avec-aspire.pdf) | 15 min | `aspire publish` et chart Helm ; kind ; SLO p95 < 300 ms, erreurs < 1 % ; test de fumée k6 ; environnements protégés (R3) |
| 05 | [Charge et observabilité](module-4-orchestrer-automatiser-exploiter/slides/05-charge-et-observabilite.pdf) | 10 min | Test de charge k6 à débit imposé ; OpenTelemetry via `ServiceDefaults` ; tableau de bord Aspire, puis Grafana (Prometheus, Loki, Tempo) |
| 06 | [Analyser un incident avec Copilot](module-4-orchestrer-automatiser-exploiter/slides/06-analyser-un-incident-avec-copilot.pdf) | 10 min | Symptôme → hypothèses → preuves → correctif → vérification → post-mortem sans blâme ; MCP en lecture seule |
| 07 | [Partager et gouverner](module-4-orchestrer-automatiser-exploiter/slides/07-partager-et-gouverner.pdf) | 15 min | Plugins d'agent (Agent Plugins 1.0), marketplace interne ; politiques : modèles, agent cloud, serveurs MCP, exclusions de contenu ; coûts, métriques d'usage, journal d'audit |
| 08 | [Restitution et feuille de route](module-4-orchestrer-automatiser-exploiter/slides/08-restitution-et-feuille-de-route.pdf) | 25 min | Trois cas d'usage prioritaires, indicateurs, plan 30 / 60 / 90 jours ; quiz N4 et évaluation |

### Labs

#### [Lab 4.1 — Sous-agents : revue parallèle d'une PR](module-4-orchestrer-automatiser-exploiter/lab/lab-4.1-sous-agents-revue-parallele/README.md)
`45 min` · échelon 8 · GitHub (revue de code)

- `include-custom-instructions: true` ajouté aux quatre relecteurs, pour qu'ils reçoivent les instructions du dépôt une fois lancés en sous-agents.
- Agent orchestrateur `revue-pr` (outils `read`, `search`, `execute`, `agent`), qui lance les quatre relecteurs en **sous-agents** sur l'état d'une PR.
- Appliqué dans VS Code à la PR de l'issue #8 ; synthèse priorisée publiée après accord en commentaire de PR.
- Même revue refaite dans la CLI avec `/fleet`, suivie par `/tasks`.
- Comparaison avec une revue en une seule session : contexte consommé (`/context`), problèmes trouvés, complaisance face à la pression de l'auteur.

**Validation :** commentaire de PR en quatre sections, plus une synthèse priorisée ; contexte de la session principale nettement plus faible qu'en revue unique.

#### [Lab 4.2 — Agent cloud et CD vers Kubernetes](module-4-orchestrer-automatiser-exploiter/lab/lab-4.2-agent-cloud-cd-kubernetes/README.md)
`1 h 15` · échelon 9 · GitHub (agent cloud), CI/CD, Kubernetes, k6

- `copilot-setup-steps.yml` écrit et fusionné, puis **issue #10 confiée à l'agent cloud**, dans l'environnement Actions.
- En parallèle, issue #11 :
  - AppHost préparé pour Kubernetes et chart Helm généré par `aspire publish` dans `deploy/helm`, jamais modifié à la main ;
  - chart relu par `security-reviewer`, corrigé **dans l'AppHost**, puis régénéré ;
  - déploiement sur un cluster kind local avec la configuration et le script fournis ;
  - test `load/k6/smoke.js` (2 utilisateurs, 30 s, seuils bloquants).
- Environnement `production` avec relecteur requis ; revue Copilot automatique activée dans le ruleset.
- `.github/workflows/cd.yml` livré par `/ship` : images construites par le SDK sur GHCR, cluster kind éphémère, `helm upgrade --install`, k6 smoke bloquant, job « production » derrière l'**environnement protégé**.
- PR de l'agent cloud relue (workflows à approuver, journal de session, `revue-pr`, critères de l'issue), puis fusionnée ou refusée en argumentant ; itérations par `@copilot`.

**Validation :** `copilot-setup-steps` vert et appliqué par la session de l'agent cloud ; chart régénéré à l'identique depuis l'AppHost ; `kubectl rollout status` au vert, seuils k6 respectés ; CD verte jusqu'à l'approbation, puis production approuvée ; PR de l'agent cloud traitée.

#### [Lab 4.3 — Capstone : incident sous charge](module-4-orchestrer-automatiser-exploiter/lab/lab-4.3-capstone-incident-sous-charge/README.md)
`1 h 45` · échelons 7 à 9 · k6, observabilité, analyse d'incident, PostgreSQL, Kubernetes

1. **Recevoir la livraison** d'une autre équipe, appliquée par une PR : les virements passent sur PostgreSQL.
2. **Monter la recette** sur kind, au volume de la production, avec la pile d'observabilité fournie (OpenTelemetry, Prometheus, Loki, Tempo, Grafana) et des accès en lecture seule créés par un humain.
3. **Déclencher** la charge k6 : le SLO p95 est violé ; une issue d'incident décrit le symptôme.
4. **Enquêter en parallèle** : un agent `enqueteur` lance trois analystes en sous-agents, aux serveurs MCP en lecture seule et à liste d'outils limitée (Grafana, Kubernetes, PostgreSQL). La cause doit être prouvée par deux sources indépendantes.
5. **Corriger** : correctif relu par `db-reviewer`, test de non-régression qui échoue sans le correctif, PR revue par `revue-pr` et par la revue Copilot.
6. **Livrer** : CI/CD verte, approbation humaine, redéploiement de la recette.
7. **Vérifier** : k6 relancé, SLO respecté, comparaison avant/après dans Grafana.
8. **Capitaliser** : skill `post-mortem` écrit par le stagiaire, post-mortem relu dans `docs/incidents/`.

*Variante pour les profils support et exploitation, à la place des étapes 5 à 7 :* incident sur le service de change, triage avec `enqueteur`, demande de suppression de pods bloquée par le hook, runbook livré en skill.

**Validation :** cause racine démontrée par des preuves citées, de deux sources indépendantes ; p95 < 300 ms après correctif ; PR fusionnée par la chaîne complète ; post-mortem relu dans `docs/incidents/` ; pour la variante, triage prouvé, refus du hook tracé, runbook livré en skill.

#### [Lab 4.4 — Plugin d'équipe](module-4-orchestrer-automatiser-exploiter/lab/lab-4.4-plugin-equipe/README.md)
`20 min` · échelon 10 · partage et gouvernance

- Instructions, commandes, skills, agents, hooks et configuration MCP empaquetés dans un plugin au format Agent Plugins 1.0 (`plugin.json`, `skills/`, `mcp.json`, `com.github.copilot/`).
- Plugin publié dans un dépôt servant de marketplace interne (`.github/plugin/marketplace.json`).
- Installé sur une copie vierge de MiniBank, dans la CLI (`copilot plugin marketplace add`, puis `copilot plugin install <plugin>@<marketplace>`) et dans VS Code : commandes, agents, règles, serveur MCP et refus du garde-fou vérifiés.
- Test croisé : installer le plugin d'un autre stagiaire.

**Validation :** sur le poste d'un autre stagiaire, le plugin installé reproduit les garde-fous et les commandes.

> **Livrable du module :** chaîne CI/CD avec agent, post-mortem, plugin d'équipe, feuille de route.

---

## Six garde-fous, appliqués techniquement

| Règle | Énoncé | Mise en œuvre | Labs |
|---|---|---|---|
| **R1** | Aucune donnée sensible | Hook anti-secret, protection des pushs, `ExcludeFromMcp()` | 3.1, 3.3 |
| **R2** | Rien de destructif sans validation humaine | Approbations, `--deny-tool`, hook bloquant | 1.2, 3.1 |
| **R3** | Aucun déploiement automatique en production | Environnement protégé avec validation humaine | 4.2 |
| **R4** | Schéma, pipeline, infra relus par un humain | `CODEOWNERS` et rulesets sur `migrations/`, `.github/workflows/`, `deploy/` | 2.4, 3.3, 4.2 |
| **R5** | Actions de l'agent tracées, hors dépôt | Hook d'audit, journal d'audit de l'organisation | 3.1 |
| **R6** | Donnée externe ≠ instruction | MCP en lecture seule ou à liste d'outils limitée, rôles minimaux | 3.3, 3.4, 4.3 |

Le principe : **l'IA propose, l'ingénieur décide et vérifie.** Un hook n'est pas un modèle : il s'exécute toujours.

## Évaluation et livrables

| Évaluation | Livrables |
|---|---|
| Quiz en fin de module (N1 à N4) | Dépôt MiniBank de chaque stagiaire, avec un dossier `.github` complet |
| Labs validés sur critères observables (`validation.md`) et par la revue du formateur | Plugin d'équipe et charte d'usage |
| Capstone démontré ; mesure d'usage à J+30 | Post-mortem du capstone, feuille de route 30 / 60 / 90 jours |

### Adaptation selon les profils

| Profil | Parcours |
|---|---|
| Développeurs full-stack et IA, tech leads | Parcours complet, tous les labs |
| Ingénieurs QA automatisation | Parcours complet ; accent sur les tests (lab 2.3), la charge et l'incident (lab 4.3) |
| Support applicatif, exploitation | Parcours complet, avec la variante exploitation du capstone (lab 4.3) : triage, runbook en skill, commandes destructrices bloquées par hook |

## Prérequis

**Connaissances.** Être à l'aise avec un IDE, Git et le terminal. Aucune connaissance préalable des agents de codage n'est requise.

**Compte et organisation GitHub.**

- Licence GitHub Copilot Business ou Enterprise, modèles autorisés et budgets fixés.
- Organisation d'atelier où chaque stagiaire crée son dépôt, avec l'agent cloud et la revue de code Copilot activés.
- Rulesets sur les dépôts privés et GitHub Actions avec des minutes disponibles (lab 2.4) ; GitHub Secret Protection pour la protection des pushs sur un dépôt privé (lab 3.1).
- GitHub Enterprise Cloud pour l'environnement protégé avec relecteurs requis sur un dépôt privé, et GHCR autorisé (lab 4.2).

**Poste de travail.**

| À partir du | Outils |
|---|---|
| Module 1 | VS Code avec l'extension GitHub Copilot, Copilot CLI, Git, GitHub CLI (`gh`), SDK .NET 10 (10.0.100 ou plus récent) |
| Module 3 | Docker Desktop, Trivy, CLI Aspire 13.6.5, Node.js 24, Google Chrome ou Microsoft Edge, `jq` |
| Module 4 | kind, `kubectl`, Helm, k6 2.x, `uv` (serveur MCP Grafana), Python 3 ; 16 Go de mémoire, dont 8 Go pour Docker |

## Auteur

Formation conçue par **Bassem Ben Hamed** pour **Finlogik**.
