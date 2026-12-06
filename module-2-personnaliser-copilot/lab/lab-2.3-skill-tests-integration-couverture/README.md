# Lab 2.3 — Skill de tests d'intégration et couverture

**1 h 15 · échelon 4 : skills outillés · cas d'usage : tests d'intégration et couverture · travail individuel**

## Contexte

Au lab 2.2, `/nouvel-endpoint` a écrit des tests d'intégration, mais leur structure venait de l'agent : elle changerait à la prochaine issue. Et il a fallu penser à appeler la commande.

Dans ce lab, vous écrivez un **skill outillé**, `integration-tests`, qui apporte :

- des gabarits de tests : la fabrique `WebApplicationFactory` et les doublures d'Accounts et de FxRates ;
- un script qui mesure la couverture de lignes et la compare au seuil de l'équipe.

Il se déclenche **seul**, quand la demande y correspond. Vous l'utilisez sur l'issue 4, puis vous ajoutez un test de bout en bout, et vous constatez ce qu'il change à la couverture.

## Objectifs

À la fin du lab, vous savez :

- mesurer la couverture de lignes d'un service et lire le rapport ;
- écrire un skill avec des gabarits et un script, et une description qui le déclenche ;
- vérifier qu'un skill a été chargé sans être nommé ;
- distinguer ce que mesurent un test d'intégration et un test de bout en bout.

## Avant de commencer

- **Dépôt à jour.** Le lab 2.2 est terminé : l'issue 3 est fusionnée, avec ses tests d'intégration. Sur `main` à jour, `git status --short` n'affiche rien.
- **En retard ?** Si le lab 2.2 n'est pas terminé, appliquez sa [correction](../lab-2.2-commandes-d-equipe/correction/README.md), section « Rattraper ce lab ».
- **Shell bash.** Le script du skill est en bash. Sous Windows, lancez-le depuis Git Bash.
- **Ressource.** Copiez [`ressources/fiche-lab-2.3.md`](ressources/fiche-lab-2.3.md) **hors** du dossier MiniBank.
- **Branche de travail.**

  ```bash
  git switch -c test/4-refus-virements
  ```

> **Règle du lab.** Un test ne modifie jamais le code de production pour passer. Si un test révèle un comportement inattendu, arrêtez-vous et notez-le dans la fiche.

## Étapes

### 1. Mesurer le point de départ (10 min)

1. **Ajouter la couverture.** Ajoutez le paquet `Microsoft.Testing.Extensions.CodeCoverage` au projet `tests/MiniBank.Transfers.Tests`. Sa version va dans `Directory.Packages.props` : prenez la dernière version stable.
2. **Installer ReportGenerator** comme outil local du dépôt :

   ```bash
   dotnet new tool-manifest
   dotnet tool install dotnet-reportgenerator-globaltool
   ```

3. **Mesurer**, à la racine de MiniBank :

   ```bash
   dotnet test --project tests/MiniBank.Transfers.Tests \
     --coverage --coverage-output-format cobertura --coverage-output transfers.cobertura.xml
   dotnet reportgenerator -reports:TestResults/transfers.cobertura.xml -targetdir:coverage-report \
     "-reporttypes:Html;MarkdownSummaryGithub" -assemblyfilters:+MiniBank.Transfers
   ```

4. **Lire le rapport.** Ouvrez `coverage-report/SummaryGithub.md`, ou `coverage-report/index.html` dans un navigateur. Notez dans la fiche, partie 1 :
   - la couverture de lignes de `MiniBank.Transfers` ;
   - les trois classes les moins couvertes.
5. **Ignorer les fichiers produits.** Ajoutez `TestResults/` et `coverage-report/` au `.gitignore` : ce sont des fichiers produits, pas des sources.

### 2. Écrire le skill `integration-tests` (25 min)

Structure attendue :

```text
.github/skills/integration-tests/
|-- SKILL.md
|-- modeles/
|   |-- TransfersApiFactory.cs
|   |-- FakeAccountsClient.cs
|   |-- FakeFxRatesClient.cs
|   `-- ExempleDeTest.cs
`-- scripts/
    `-- coverage.sh
```

#### Les gabarits

Partez des tests d'intégration écrits au lab 2.2, et faites généraliser leur fabrique et leurs doublures par l'agent :

- **`TransfersApiFactory`** démarre Transfers sans historique de démonstration (`Seed:TransferCount` à 0) et branche les doublures. Elle accepte un nombre de virements de démonstration, pour les tests d'historique.
- **`FakeAccountsClient`** connaît les comptes que le test déclare (identifiant, devise, solde). Elle débite, crédite, et refuse un débit au-delà du solde.
- **`FakeFxRatesClient`** ne connaît que les paires de devises déclarées par le test, et peut simuler un fournisseur indisponible.
- **`ExempleDeTest.cs`** montre la forme attendue : une fabrique par test, une requête HTTP, puis le code HTTP **et** le titre du ProblemDetails.

Le magasin de virements est en mémoire, et le plafond journalier en dépend : une fabrique **par test** isole les tests entre eux.

Les gabarits sont des fichiers de référence : ils ne sont dans aucun projet et ne sont pas compilés. Le skill les fait copier dans `tests/MiniBank.Transfers.Tests/Support/` quand ils n'y sont pas encore.

#### Le script

`scripts/coverage.sh` enchaîne les deux commandes de l'étape 1 et ajoute le seuil :

1. il se place à la racine du dépôt, quel que soit le dossier d'où on le lance ;
2. il lance les tests avec la couverture, puis ReportGenerator ;
3. il lit, dans le rapport Cobertura, le `line-rate` du paquet `MiniBank.Transfers` ;
4. il affiche la couverture et sort en code 1 si elle est sous le seuil (0,70 par défaut, ou le premier argument).

Testez-le avant de continuer :

```bash
bash .github/skills/integration-tests/scripts/coverage.sh
echo $?
```

Au point de départ, le code de retour doit être 1. Relisez le script ligne à ligne : l'agent l'exécutera sur la foi de votre relecture.

#### `SKILL.md`

L'en-tête n'a ni `disable-model-invocation`, ni `argument-hint` : ce skill doit pouvoir se charger seul.

```markdown
---
name: integration-tests
description: <ce que fait le skill, puis quand l'utiliser, avec les mots des demandes réelles>
---
```

La description est le seul déclencheur. Elle doit contenir les mots qu'on emploie en demandant un tel travail : tests d'intégration, endpoint, cas d'erreur, refus, couverture, issue de tests.

Le corps donne la démarche :

1. lister les branches de l'endpoint et du service visés ;
2. copier les gabarits s'ils sont absents ;
3. écrire un test par branche, sur le modèle d'`ExempleDeTest.cs` ;
4. lancer `scripts/coverage.sh` et compléter jusqu'au seuil ;
5. présenter le résultat.

Il donne aussi les règles :

- jamais d'appel au vrai Accounts ou au vrai FxRates ;
- jamais de modification du code de production pour faire passer un test ;
- les tests de bout en bout vont dans `tests/MiniBank.EndToEnd.Tests`.

Les chemins vers les gabarits et le script sont relatifs au dossier du skill, par exemple `[modeles/](modeles/)`.

Vérifiez que le skill est vu :

- **dans Copilot CLI**, avec `/skills list`, après `/skills reload` si la session était ouverte ;
- **dans VS Code**, avec **Chat: Open Customizations** > **Skills**.

### 3. Issue 4, sans nommer le skill (20 min)

Sur GitHub, lisez l'issue 4, « Couvrir les cas d'erreur des virements par des tests ».

1. Dans VS Code, ouvrez une session neuve, agent **Agent**, joignez l'issue 4 par **+** > **Issue**, et envoyez un prompt qui **ne nomme pas** le skill. Par exemple :

   ```text
   Traite l'issue jointe. Propose d'abord un plan.
   ```

2. **Vérifiez le déclenchement.** Dans la trace de la session, l'agent doit lire `.github/skills/integration-tests/SKILL.md` avant d'écrire les tests. Notez dans la fiche, partie 2, le prompt envoyé et où vous avez vu le chargement.

   Si le skill n'est pas chargé, n'insistez pas dans la même session :
   1. améliorez la description ;
   2. ouvrez une session neuve et renvoyez le même prompt ;
   3. notez le nombre d'essais.
3. **Relisez le plan, puis les tests.** Pour le plafond journalier, la devise non supportée et le solde insuffisant, chaque test doit vérifier :
   - le code HTTP **et** le titre du ProblemDetails ;
   - avec une fabrique par test ;
   - sans modification du code de production.
4. **Atteindre le seuil.** Les trois cas de l'issue ne suffisent pas pour atteindre 70 %. Laissez le skill lire le rapport et compléter les branches non couvertes : virements réussis, consultation, historique, autres refus. Le script doit finir en code 0.
5. Notez dans la fiche, partie 1, la couverture après l'issue 4.

### 4. Un test de bout en bout (12 min)

Dans Copilot CLI, faites créer le projet `tests/MiniBank.EndToEnd.Tests` :

```text
Crée le projet de tests tests/MiniBank.EndToEnd.Tests, avec Aspire.Hosting.Testing, qui référence
l'AppHost, et ajoute-le à MiniBank.slnx. Écris un seul test : un virement de 425 EUR de ACC-0001
vers ACC-0016 (compte en USD) envoyé au Gateway, qui doit répondre 201 avec une cotation de change.
Attends que le Gateway soit sain avant la requête.
```

- **Relisez le plan.** Le test démarre toute l'application, alors qu'il ne faut aucune doublure : Gateway, Transfers et FxRates tournent pour de vrai.
- **Durée.** Le test dure une vingtaine de secondes : c'est le prix d'un démarrage complet.
- **Lancer tous les tests.** `dotnet test --solution MiniBank.slnx` doit réussir.

### 5. Constater, puis expliquer (5 min)

1. Relancez le script. La couverture de Transfers n'a pas bougé.
2. Mesurez la couverture du seul projet de bout en bout. Ajoutez-lui d'abord le paquet `Microsoft.Testing.Extensions.CodeCoverage`, puis lancez :

   ```bash
   dotnet test --project tests/MiniBank.EndToEnd.Tests \
     --coverage --coverage-output-format cobertura --coverage-output e2e.cobertura.xml
   grep -o 'name="MiniBank[^"]*"' TestResults/e2e.cobertura.xml | sort -u | head
   ```

   Quels assemblys le rapport contient-il ?
3. Expliquez l'écart dans la fiche, partie 3, en une phrase.

### 6. Livrer (3 min)

1. Lancez `/review-diff`.
2. Lancez `/ship 4`.
3. Relisez la PR sur GitHub, puis fusionnez-la.

## Pour aller plus loin

`AccountsClient` et `FxRatesClient` restent à 0 %, car les doublures les remplacent. Faites écrire par le skill des tests unitaires de ces deux clients, avec un `HttpMessageHandler` de test qui renvoie 404, 409 ou une erreur réseau. Faut-il enrichir les gabarits du skill en conséquence ?

## Correction

[`correction/`](correction/README.md) contient le skill `integration-tests`, une suite de tests qui atteint le seuil, et les commandes pour rattraper ce lab si vous êtes bloqué. Pendant le lab, gardez ce dossier hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Livrable

- Le skill `.github/skills/integration-tests/` : `SKILL.md`, gabarits et script.
- Les tests de l'issue 4, et une couverture de lignes de Transfers d'au moins 70 %.
- Le projet `tests/MiniBank.EndToEnd.Tests` et son test de virement.
- La PR de l'issue 4, fusionnée.
- La fiche du lab, remplie.

Les critères de validation sont dans [`validation.md`](validation.md).
