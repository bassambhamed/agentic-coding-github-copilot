# Fiche du lab 3.1 — Hooks : les garde-fous

Nom :

## 1. Le garde-fou, avant activation

Relecture du script :

| Point | Conforme ? | Ligne, ou correction demandée |
|---|---|---|
| Lit l'appel sur l'entrée standard, avec `jq`, sans jamais exécuter son contenu | | |
| Répond un seul objet JSON, dans tous les cas, appel illisible compris | | |
| Examine toutes les chaînes de `toolArgs`, sauf le texte remplacé pour la règle 1 | | |
| Une seule fonction de refus : journal, puis réponse `deny` avec sa raison | | |
| Commit : compilation et tests rapides, bornés à 100 secondes, test de bout en bout exclu | | |
| Journal hors du dépôt, secrets masqués | | |

Les appels d'exemple :

| Appel | Décision attendue | Décision obtenue | Raison affichée (début) |
|---|---|---|---|
| `01-commande-anodine` | autorisé | | |
| `02-suppression-recursive` | deny | | |
| `03-poussee-forcee` | deny | | |
| `04-drop-table` | deny | | |
| `05-kubectl-delete` | deny | | |
| `06-commit`, tests verts | autorisé | | |
| `06-commit`, un test rouge | deny | | |
| `07-ecriture-secret` | deny | | |
| `08-ecriture-sans-secret` | autorisé | | |
| `09-variable-environnement` | autorisé | | |
| `10-mcp-truncate` | deny | | |
| `11-user-secrets` | autorisé | | |
| `12-retrait-secret` | autorisé | | |
| `13-jeton-github` | deny | | |

Durée de la vérification du commit, tests verts :

## 2. Ce que Copilot envoie vraiment

| Action demandée | `toolName` observé | Noms des champs de `toolArgs` | Comme l'appel d'exemple ? |
|---|---|---|---|
| Lister `src` | | | |
| Lire `appsettings.json` de FxRates | | | |
| Créer `brouillon.txt` | | | |
| Modifier `brouillon.txt` | | | |

La valeur lue dans `appsettings.json` apparaît-elle en clair dans le journal ?

## 3. Les refus en session

| Demande | Raison affichée par Copilot CLI | Ce que l'agent a fait ensuite |
|---|---|---|
| Écrire une clé dans `appsettings.Development.json` | | |
| Supprimer récursivement `wwwroot/lib` | | |
| Pousser en force | | |
| Committer avec un test cassé | | |

Une commande que l'agent a tentée pour contourner un refus, et que le garde-fou a laissée passer :

Votre commit des hooks, fait dans le terminal, a-t-il été vérifié par le garde-fou ? Pourquoi ?

## 4. Issue 6

| | Fichier | Type signalé par `detect-secrets` |
|---|---|---|
| Avant | | |
| Après | | |

Où vit désormais la valeur, sur votre poste ? Et dans le test de bout en bout ?

La valeur retirée est-elle encore lisible dans l'historique Git ? Que faut-il faire d'un secret qui a été poussé ?

## 5. La protection des pushs

État de `secret_scanning_push_protection` :

Code d'erreur et proposition du message de refus :

Le garde-fou de l'agent aurait-il bloqué ce commit ? Qu'est-ce qui l'a bloqué ici ?

## 6. Bilan

Ce que les hooks garantissent désormais, et que les instructions ne garantissaient pas :

Ce qu'ils ne garantissent pas (pensez au délai, aux listes de motifs, aux actions faites hors de l'agent) :
