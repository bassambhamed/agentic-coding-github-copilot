# Fiche du lab 2.4 — Skill de CI GitHub Actions

Nom :

## 1. Les SHA relevés avec `gh api`

| Action | Version | SHA relevé | SHA dans `modeles/ci.yml` identique ? | SHA dans `ci.yml` identique ? |
|---|---|---|---|---|
| `actions/checkout` | v7.0.1 | | | |
| `actions/setup-dotnet` | v6.1.0 | | | |
| `actions/cache` | v6.1.0 | | | |
| `actions/upload-artifact` | v7.0.2 | | | |

## 2. Relecture de `.github/workflows/ci.yml`

| Point | Conforme ? | Ligne, ou correction demandée |
|---|---|---|
| Déclencheurs : `pull_request` et `push` sur `main`, et rien d'autre | | |
| `permissions: contents: read` en tête, aucun autre droit | | |
| Job nommé `build-test`, sur `ubuntu-latest` | | |
| Chaque `uses` épinglé par SHA, version en commentaire | | |
| `setup-dotnet` lit `global.json` | | |
| Cache par `actions/cache`, clé sur l'OS, `global.json`, `Directory.Packages.props`, les `.csproj` et `dotnet-tools.json` | | |
| Restauration des paquets et des outils, puis build | | |
| Tests de Transfers avec couverture Cobertura | | |
| Test de bout en bout | | |
| Rapport ReportGenerator et résumé dans `$GITHUB_STEP_SUMMARY` | | |
| Rapport HTML publié en artefact | | |
| Seuil de 70 % en dernière étape | | |
| Aucun `continue-on-error`, aucun `pull_request_target`, aucun secret | | |
| Chaque commande `run` lancée localement avec succès | | |

## 3. Les runs de CI

| Run | Résultat | Durée | Couverture affichée dans le résumé | Étape en échec |
|---|---|---|---|---|
| PR de l'issue 5 | | | | |
| PR de baisse de couverture | | | | |

Le bouton de fusion de la PR de démonstration était-il bloqué ? Quel message affichait-il ?

## 4. Le ruleset

Règles actives d'après `gh ruleset check main` :

Message de refus de la poussée directe sur `main` :

## 5. Bilan du module

Ce que la CI et le ruleset garantissent désormais, et que les instructions et les skills ne garantissaient pas :

Ce qui reste possible : qu'est-ce qui empêche encore l'agent, pendant une session, de lancer une commande dangereuse ou de lire un secret ?
