# Fiche du lab 3.4 — MCP Playwright : modernisation du frontend

Nom :

## 1. L'inventaire de l'ancien frontend

Écran « Compte » :

| Élément | Ce que l'ancien écran fait | Manqué par l'agent ? |
|---|---|---|
| Route | | |
| Appels d'API et paramètres | | |
| Titre, IBAN, solde | | |
| Relevé : colonnes, ordre, format des montants | | |
| Virements émis : colonnes, pagination | | |
| Compte sans virement | | |
| Compte inconnu | | |

Écran « Nouveau virement » :

| Élément | Ce que l'ancien écran fait | Manqué par l'agent ? |
|---|---|---|
| Route | | |
| Champs : libellé ou texte d'aide | | |
| Appel d'API et corps envoyé | | |
| Virement accepté : ce qui s'affiche | | |
| Virement refusé : ce qui s'affiche | | |

## 2. Les tests de parité

| Comportement | Nom du test | Résultat sur `ancien` | Si rouge : test faux ou défaut ? Décision |
|---|---|---|---|
| Compte, IBAN et solde | | | |
| Le relevé finit par le solde d'ouverture | | | |
| Virements émis paginés | | | |
| Compte sans virement émis | | | |
| Virement accepté : débit et frais | | | |
| Virement refusé : raison de l'API | | | |
| Référence contenant une balise, affichée telle quelle | | | |

Résultat de la suite complète après la migration :

| Projet | Réussis | En échec | Échecs attendus (`test.fail`) | Ignorés |
|---|---|---|---|---|
| `ancien` | | | | |
| `nouveau` | | | | |

## 3. La vérification dans le navigateur

| Cas | Ce que l'agent a vu | Annoncé à un lecteur d'écran ? Comment |
|---|---|---|
| `ACC-0002` : chargement | | |
| `ACC-0002` : écran chargé | | |
| `ACC-9999` | | |
| `ACC-0049` | | |
| Virement de 10 EUR de `ACC-0005` vers `ACC-0006` | | |
| Ressource `accounts` arrêtée | | |

Outils appelés par l'agent :

## 4. La relecture d'accessibilité

| Ligne du rapport de `a11y-reviewer` | Gravité | Traitée ? Comment, ou pourquoi pas |
|---|---|---|
| | | |

Dernière ligne du rapport :

Violations relevées par l'audit axe, avant correction :

## 5. L'image du frontend

| Vérification | Attendu | Obtenu |
|---|---|---|
| Utilisateur | Numérique, non nul | |
| Ports exposés | `8080/tcp` | |
| Taille de l'image | | |
| Vulnérabilités hautes ou critiques | Aucune | |
| Suite `nouveau` sur l'image (`NOUVEAU_URL`) | Verte | |

## 6. Bilan

Pourquoi lancer les tests de parité sur l'ancien frontend avant d'écrire le nouveau ?

Que pourrait faire l'agent si la liste `tools` du serveur `playwright` était absente ?
