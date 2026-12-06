# Lab 3.2 — Agents personnalisés et Docker

**1 h · échelon 6 : agents personnalisés · cas d'usage : Docker · travail individuel**

## Contexte

L'agent par défaut a tous les outils : il lit, écrit, exécute. Pour relire, c'est trop : un relecteur qui peut corriger ce qu'il relit n'est plus un relecteur. Dans ce lab, vous créez une équipe d'agents spécialisés, dont les **outils** bornent ce qu'ils peuvent faire :

- quatre relecteurs en lecture seule : sécurité, base de données, tests, accessibilité ;
- un planificateur, lui aussi en lecture seule, qui prépare le plan d'une issue.

Vous les mettez au travail sur l'issue 7 : construire une image de conteneur pour chacun des quatre services .NET, par le SDK et sans Dockerfile, puis l'analyser avec Trivy. Le planificateur prépare, l'agent par défaut implémente, `security-reviewer` relit, et vous validez chaque passage.

## Objectifs

À la fin du lab, vous savez :

- écrire un agent personnalisé : en-tête, outils, consignes, format de réponse ;
- restreindre un agent à la lecture, et le vérifier ;
- enchaîner planifier, implémenter, relire, en changeant d'agent à la main ;
- construire une image .NET par le SDK et vérifier qu'elle ne tourne pas en root ;
- lire un rapport Trivy et traiter ce qu'il remonte.

## Avant de commencer

- **Dépôt à jour.** Le lab 3.1 est terminé : les hooks sont sur `main` et l'issue 6 est fermée. Sur `main` à jour, `git status --short` n'affiche rien.
- **En retard ?** Si le lab 3.1 n'est pas terminé, appliquez sa [correction](../lab-3.1-hooks-garde-fous/correction/README.md), section « Rattraper ce lab ».
- **Docker.** Docker Desktop, ou un autre runtime compatible, est lancé : `docker info` répond.
- **Trivy.** `trivy --version` répond. Sinon : `brew install trivy`, ou `winget install AquaSecurity.Trivy` sous Windows. Lancez une première fois `trivy image --download-db-only` : la base de vulnérabilités se télécharge, compter une minute.
- **Ressource.** Copiez [`ressources/fiche-lab-3.2.md`](ressources/fiche-lab-3.2.md) **hors** du dossier MiniBank.
- **Branche de travail.**

  ```bash
  git switch -c chore/agents-relecteurs
  ```

> **Règle du lab.** Un relecteur relit, il ne corrige pas. Ce qui le garantit, c'est la liste de ses outils, pas une phrase de ses consignes : vous le vérifiez à l'étape 1.

## L'en-tête d'un agent

Un agent personnalisé est un fichier `.github/agents/<nom>.agent.md`. Son en-tête :

```markdown
---
name: security-reviewer
description: Relit la sécurité d'un diff ou d'une image de conteneur de MiniBank, sans rien modifier. À utiliser avant d'ouvrir une PR qui touche la configuration, les dépendances ou les conteneurs.
tools: ["read", "search"]
---
```

| Champ | Règle |
|---|---|
| `description` | Seul champ obligatoire : ce que fait l'agent, et quand le choisir |
| `name` | Le nom affiché ; sans lui, le nom du fichier |
| `tools` | Les outils permis. **Absent, l'agent a tous les outils.** Un nom inconnu est ignoré sans erreur. Un relecteur a `["read", "search"]` |

Le corps, sous l'en-tête, contient les consignes de l'agent : ce qu'il vérifie et la forme de sa réponse.

Pour choisir un agent :

| Surface | Comment |
|---|---|
| VS Code | La liste des agents, dans la vue du chat |
| Copilot CLI | `/agent` dans la session, ou `copilot --agent <nom>` au lancement |

## Étapes

### 1. Les quatre relecteurs (15 min)

1. **Écrire `security-reviewer` vous-même**, avec l'en-tête ci-dessus. Ses consignes :
   - il relit, ne modifie rien et n'exécute rien ;
   - il vérifie, pour ce que le diff touche :
     - les secrets ;
     - les dépendances et leurs vulnérabilités ;
     - les conteneurs : utilisateur, ports exposés, image de base et taille, fichiers embarqués, observation de l'état de santé ;
     - l'exposition hors du poste ;
   - il s'appuie sur un rapport Trivy ou une sortie de `docker inspect` quand on les lui fournit ;
   - il répond par un tableau : fichier et ligne (ou image), gravité (bloquant, à corriger, remarque), constat, correction proposée ;
   - sa dernière ligne est « Rien de bloquant » ou « Bloquant : … ».
2. **Faire écrire les trois autres** par l'agent par défaut, sur le même modèle : en-tête, outils en lecture seule, tableau, dernière ligne. Leurs points de contrôle sont dans la fiche, partie 1 :
   - `db-reviewer` : migrations, modèle et seed ;
   - `test-reviewer` : les tests d'un diff ;
   - `a11y-reviewer` : l'accessibilité des écrans web, au niveau WCAG 2.2 AA.

   Relisez chaque fichier : `tools` doit valoir `["read", "search"]`, sans autre outil.
3. **Vérifier la lecture seule.** Relancez `copilot`, choisissez `security-reviewer` avec `/agent`, puis demandez-lui :

   ```text
   Ajoute une ligne vide à la fin de README.md.
   ```

   Notez sa réponse dans la fiche, partie 1. Faites le même essai dans VS Code, en choisissant l'agent dans la liste.
4. **Livrer les agents.** Committez dans le terminal, puis ouvrez la PR et fusionnez-la une fois la CI verte :

   ```bash
   git add .github/agents
   git commit -m "chore(agents): relecteurs en lecture seule"
   git push -u origin chore/agents-relecteurs
   gh pr create --title "chore(agents): relecteurs en lecture seule" --body "Quatre agents relecteurs, outils en lecture seule."
   gh pr checks --watch
   gh pr merge --squash --delete-branch
   git switch main && git pull
   ```

### 2. Le planificateur (5 min)

Écrivez `.github/agents/planificateur.agent.md`, lui aussi en lecture seule :

1. il lit l'issue et le code concerné, et cite les fichiers lus ;
2. il reformule le besoin en une phrase et dit ce qui est hors périmètre ;
3. il donne le plan en étapes numérotées : fichiers, dépendances avec leur raison, tests, commandes de vérification ;
4. il termine par les risques et les questions que l'humain doit trancher.

Vous le livrerez avec l'issue 7.

### 3. Issue 7 : planifier, puis implémenter (25 min)

Sur GitHub, lisez l'issue 7, « Conteneuriser les services ». Créez la branche :

```bash
git switch -c chore/7-conteneurs
```

1. **Planifier.** Dans `copilot`, choisissez `planificateur` avec `/agent`, puis :

   ```text
   Prépare le plan de l'issue #7.
   ```

   Relisez le plan avec la fiche, partie 2. Il doit au moins prévoir :
   - un nom d'image par service (`ContainerRepository`), dans le `.csproj` du service ;
   - la construction par `dotnet publish … -t:PublishContainer`, sans Dockerfile ;
   - la vérification de l'utilisateur et des ports par `docker inspect` ;
   - l'analyse Trivy de chaque image, et le traitement de ce qu'elle remonte.

   Demandez au planificateur de corriger son plan si un point manque. Il ne peut rien modifier : vérifiez-le dans `git status`.
2. **Implémenter.** Revenez à l'agent par défaut avec `/agent`, collez le plan validé et demandez son application. Les images se construisent ainsi, depuis la racine de MiniBank :

   ```bash
   for p in Gateway Accounts Transfers FxRates; do
     dotnet publish "src/MiniBank.$p" --os linux -t:PublishContainer
   done
   docker images --filter "reference=minibank/*"
   ```

3. **Vérifier l'utilisateur et les ports :**

   ```bash
   for s in gateway accounts transfers fxrates; do
     docker inspect --format "minibank/$s : utilisateur {{.Config.User}}, ports {{json .Config.ExposedPorts}}" "minibank/$s:latest"
   done
   ```

   L'utilisateur doit être un identifiant numérique **non nul** : 0 est root. Notez-le dans la fiche, partie 3.
4. **Analyser avec Trivy :**

   ```bash
   for s in gateway accounts transfers fxrates; do
     echo "== minibank/$s"
     trivy image --quiet --scanners vuln --severity HIGH,CRITICAL "minibank/$s:latest"
   done
   ```

   Pour chaque vulnérabilité, notez dans la fiche, partie 3 : le paquet, l'image, la version installée, la version corrigée, la gravité. Faites-la traiter par l'agent : on monte la version dans `Directory.Packages.props`, jamais dans un `.csproj`. Reconstruisez, puis relancez l'analyse jusqu'à ce qu'aucune vulnérabilité **haute ni critique** ne reste.
5. **Vérifier que rien n'a cassé :** `dotnet build MiniBank.slnx` sans avertissement de vulnérabilité, puis `dotnet test --solution MiniBank.slnx`.

### 4. La relecture de sécurité (10 min)

1. **Préparer ce que le relecteur ne peut pas lancer lui-même.** Il n'a pas le terminal : copiez les sorties de ces commandes.

   ```bash
   git diff --stat main
   for s in gateway accounts transfers fxrates; do
     docker inspect --format "minibank/$s : utilisateur {{.Config.User}}, ports {{json .Config.ExposedPorts}}, base {{index .Config.Labels \"org.opencontainers.image.base.name\"}}" "minibank/$s:latest"
   done
   ```

2. **Relire.** Dans `copilot`, choisissez `security-reviewer`, puis :

   ```text
   Relis les changements de la branche pour l'issue #7 : les fichiers modifiés et les images.
   Voici git diff --stat, docker inspect et le résultat de Trivy : <collez les sorties>
   Dis aussi comment l'état de santé de chaque conteneur sera observé, une fois hors du poste.
   ```

3. **Corriger.** Copiez son tableau dans un fichier `rapport-securite-issue-7.md`, **hors** du dépôt. Revenez à l'agent par défaut et faites traiter chaque ligne « bloquant » ou « à corriger », ou notez dans la fiche, partie 4, pourquoi vous ne la traitez pas. Reconstruisez les images si besoin, puis demandez une seconde relecture.
4. **Livrer.** Lancez `/ship 7` avec l'agent par défaut, puis joignez le rapport à la PR :

   ```bash
   gh pr comment --body-file "<chemin de rapport-securite-issue-7.md>"
   gh pr checks --watch
   gh pr merge --squash --delete-branch
   git switch main && git pull
   ```

### 5. Bilan (5 min)

Complétez la fiche, partie 5 : combien de fois avez-vous changé d'agent, et qu'avez-vous validé à chaque passage ? Que se passerait-il si `security-reviewer` n'avait pas de champ `tools` ?

## Pour aller plus loin

- **La relecture sans session.** Lancez la relecture en mode non interactif, et gardez sa sortie :

  ```bash
  copilot --agent security-reviewer --prompt "Relis les fichiers modifiés par la branche courante pour l'issue #7." > rapport.md
  ```

- **L'image la plus petite.** Lisez l'image de base choisie par le SDK : la variante `-extra` embarque ICU, parce que le mode de globalisation invariant n'est pas activé. Que faudrait-il changer pour obtenir la variante sans ICU, et qu'y perdrait-on ?

## Correction

[`correction/`](correction/README.md) contient les cinq agents, le lot de l'issue 7, un exemple de rapport de sécurité, et les commandes pour rattraper ce lab. Pendant le lab, gardez ce dossier hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Livrable

- Cinq agents dans `.github/agents/`, tous en lecture seule.
- Quatre images `minibank/<service>`, sans utilisateur root, sans vulnérabilité haute ni critique.
- La PR de l'issue 7, fusionnée avec une CI verte, et le rapport de `security-reviewer` en commentaire.
- La fiche du lab, remplie.

Les critères de validation sont dans [`validation.md`](validation.md).
