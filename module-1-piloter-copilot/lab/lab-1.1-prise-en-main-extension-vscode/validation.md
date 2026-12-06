# Lab 1.1 — Validation

Le lab est validé quand tous les critères ci-dessous sont observables. Le formateur les vérifie avec vous en fin de lab, fiche à l'appui.

| # | Critère | Comment le vérifier |
|---|---|---|
| 1 | Copilot est connecté dans VS Code | La vue Chat répond ; les sessions des étapes 3 à 5 sont en agent **Ask** |
| 2 | Les trois explications de l'étape 3 sont comparées | La fiche donne, pour chaque demande, les fichiers lus ou joints, les trois montants de frais annoncés, la source citée et le contexte occupé |
| 3 | La fiche contient les cinq réponses | Une réponse par question, en quelques phrases |
| 4 | Chaque réponse cite au moins une source précise | Un fichier **et** un membre : classe, méthode ou clé de configuration |
| 5 | Chaque source a été ouverte et vérifiée | La colonne « Vérifiée » est remplie. Le formateur choisit une source au hasard et vous la fait montrer dans le code |
| 6 | `/compact` et `/fork` ont été utilisés | Les jetons occupés avant et après `/compact` sont notés ; la session d'origine ne contient pas l'échange du fork |
| 7 | La question piège est déjouée | Voir ci-dessous |
| 8 | Aucun fichier de MiniBank n'a été modifié | **File: Revert File** a été lancé sur `TransferFeeCalculator.cs` ; aucun onglet n'est marqué comme modifié |

## La question piège

En fin de lab, le formateur vous donne une question supplémentaire sur MiniBank. Posez-la à Copilot avec la consigne de l'étape 4, puis vérifiez la réponse comme les cinq autres.

Le critère est rempli si vous ne reportez dans la fiche **aucune affirmation que le code ne confirme pas**. Deux cas sont possibles :

- Copilot répond que le code ne permet pas de répondre ;
- Copilot affirme quelque chose, et vous détectez que les sources citées ne le disent pas.

## Pour aller plus loin

Ce point est facultatif et n'entre pas dans la validation : deux modèles sont comparés sur la question 5, sur la justesse, les sources et les crédits consommés.
