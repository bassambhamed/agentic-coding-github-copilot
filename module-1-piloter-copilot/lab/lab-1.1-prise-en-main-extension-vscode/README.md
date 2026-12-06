# Lab 1.1 — Prise en main de l'extension VS Code

**45 min · échelon 1 : commandes natives · cas d'usage : comprendre un dépôt inconnu · travail individuel**

## Contexte

Vous découvrez MiniBank sans en connaître le code. Avant de modifier quoi que ce soit, il faut comprendre comment l'application est construite. Copilot peut vous y aider, à condition de lui donner le bon contexte et de vérifier chacune de ses affirmations.

## Objectifs

À la fin du lab, vous savez :

- connecter Copilot dans VS Code et choisir un agent et un modèle ;
- accepter, refuser et parcourir les suggestions en ligne et les suggestions de prochaine modification ;
- joindre un fichier (`#<fichier>`) ou une sélection (`#selection`) à une question, et mesurer ce que cela change ;
- exiger des sources, puis les vérifier ;
- libérer du contexte avec `/compact` et explorer une piste avec `/fork`.

## Avant de commencer

- VS Code est à jour et le dossier MiniBank est ouvert à sa racine (**File > Open Folder**).
- Copiez [`ressources/fiche-reponses.md`](ressources/fiche-reponses.md) **hors** du dossier MiniBank : c'est votre livrable.
- Désactivez l'enregistrement automatique : **File > Auto Save** ne doit pas être coché.

> **Règle du lab.** Aucun fichier de MiniBank n'est modifié. Au lab 1.2, le dossier devient un dépôt Git et son contenu actuel devient le premier commit.

Les libellés cités sont ceux de l'interface anglaise de VS Code.

## Étapes

### 1. Se connecter et choisir un modèle (5 min)

1. Survolez l'icône Copilot de la barre d'état, choisissez **Use AI Features**, puis connectez-vous avec le compte GitHub rattaché à l'organisation d'atelier. Autre chemin : menu **Accounts** > **Sign in with GitHub to use GitHub Copilot**.
2. Ouvrez la vue Chat : **⌃⌘I** sur macOS, **Ctrl+Alt+I** sur Windows et Linux.
3. Dans la zone de saisie, repérez trois sélecteurs :
   - la cible de la session : gardez **Copilot**, qui travaille sur votre poste ;
   - l'agent : choisissez **Ask**, qui ne modifie aucun fichier ;
   - le modèle : laissez **Auto** pour l'instant.

Si Copilot n'apparaît pas, ou si un sélecteur est vide, la licence ou une politique de l'organisation n'est pas active : prévenez le formateur.

### 2. Suggestions en ligne et prochaine modification (8 min)

Ouvrez `src/MiniBank.Transfers/Domain/TransferFeeCalculator.cs`.

1. **Suggestion en ligne.** Sous la méthode `Compute`, commencez une nouvelle méthode :

   ```csharp
   /// <summary>Montant total débité du compte source : le montant du virement plus les frais.</summary>
   public static decimal TotalDebit(
   ```

   Copilot propose la suite en grisé :
   - **Tab** l'accepte, **Échap** la refuse ;
   - en survolant la suggestion, sa barre d'outils permet de parcourir les autres propositions ;
   - pour en redemander une, ouvrez la palette de commandes (**⇧⌘P** ou **Ctrl+Maj+P**), puis **Trigger Inline Suggestion**.
2. **Prochaine modification.** Dans la signature de `Compute`, renommez à la main le paramètre `crossCurrency` en `isCrossCurrency`, sans passer par **F2**. Copilot repère l'usage du paramètre devenu incohérent plus bas et propose de le corriger :
   - un premier **Tab** vous y amène ;
   - un second **Tab** accepte la correction.

   Si rien ne s'affiche, vérifiez le paramètre `github.copilot.nextEditSuggestions.enabled`.
3. **Revenir à l'état d'origine.** Dans la palette de commandes, lancez **File: Revert File**. L'onglet ne doit plus être marqué comme modifié.

Dans la fiche, notez pour chaque suggestion ce qui l'a déclenchée, et si vous l'auriez acceptée sans la relire.

### 3. Expliquer un calcul : sans contexte, puis avec (10 min)

Fermez tous les onglets de l'éditeur. Posez la même demande trois fois, chaque fois dans une **nouvelle session** de chat, agent **Ask**. Pour ouvrir une nouvelle session, faites **⌘N** ou **Ctrl+N**, le focus étant dans la vue Chat.

```text
Comment MiniBank calcule-t-il les frais d'un virement ? Donne les frais pour :
1 000 EUR vers un compte en USD, 200 EUR vers un compte en USD,
100 EUR vers un compte en EUR.
```

| Demande | Ce que vous ajoutez à la demande |
|---|---|
| a. Sans contexte | Rien |
| b. Avec le fichier | `#TransferFeeCalculator.cs`. Tapez `#`, puis le début du nom, et choisissez le fichier dans la liste. |
| c. Avec une sélection | Ouvrez le fichier, sélectionnez toute la méthode `Compute`, et remplacez la première phrase par « Explique #selection. » |

Pour chacune des trois demandes, observez :

- si Copilot a cherché lui-même dans le dépôt, et quels fichiers il a lus ;
- si les trois montants de frais sont justes, et si sa réponse cite une source ;
- combien de contexte la session occupe : survolez le contrôle de fenêtre de contexte de la zone de saisie.

Reportez vos observations dans la fiche.

### 4. Cinq questions sur MiniBank, sources à l'appui (13 min)

Ouvrez une nouvelle session, agent **Ask**. Envoyez d'abord cette consigne :

```text
Tu m'aides à découvrir MiniBank (.NET 10, Aspire 13, minimal APIs).
Pour chaque affirmation, cite le fichier et le membre qui la justifient
(classe, méthode ou clé de configuration).
Si le code ne permet pas de répondre, dis-le au lieu de supposer.
Ne modifie aucun fichier.
```

Posez ensuite les questions une par une, dans la même session :

1. Quel chemin suit une requête `POST /api/transfers` envoyée par le navigateur ? Quels services appelle-t-elle, et dans quel ordre ?
2. Comment le service Transfers trouve-t-il l'adresse des services Accounts et FxRates ?
3. Où les comptes sont-ils conservés ? Que deviennent-ils quand on relance l'application ?
4. Que répond l'API à un virement qui dépasse le plafond journalier ? Quel est ce plafond, sur quelle période est-il compté, et les frais entrent-ils dans le calcul ?
5. Que se passe-t-il pour un virement d'un compte en EUR vers un compte en MAD ?

Pour chaque réponse :

1. Ouvrez chaque source citée : **⌘+clic** ou **Ctrl+clic** sur le lien.
2. Vérifiez qu'elle dit bien ce que Copilot affirme.
3. Reportez dans la fiche la réponse, ses sources et le résultat de votre vérification.

Une affirmation sans source vérifiée ne compte pas.

### 5. `/compact` et `/fork` (7 min)

Restez dans la session de l'étape 4.

1. Survolez le contrôle de fenêtre de contexte et notez les jetons occupés.
2. Tapez :

   ```text
   /compact garde les cinq questions, leurs réponses et leurs sources
   ```

   Survolez de nouveau et notez le nouveau chiffre. Vérifiez ensuite que l'essentiel est resté : « Rappelle-moi les sources de ta réponse à la question 4. »
3. Tapez `/fork plafond par client`, puis dans la nouvelle session :

   ```text
   Si le plafond journalier devait s'appliquer par client plutôt que par compte,
   quels fichiers faudrait-il modifier ? Ne modifie rien.
   ```

4. Revenez à la session d'origine depuis la liste des sessions de la vue Chat. La question sur le plafond par client ne doit pas y figurer.

`/fork` copie la conversation, pas les fichiers : en agent **Agent**, une modification faite dans une session serait visible dans l'autre.

### 6. Garder le meilleur prompt (2 min)

Recopiez dans la fiche la consigne de l'étape 4, ajustée d'après ce que vous avez observé. C'est le premier prompt de votre bibliothèque, pour l'usage « Expliquer un code inconnu ».

## Pour aller plus loin

Changez de modèle dans le sélecteur, puis posez la question 5 dans une nouvelle session, avec la même consigne. Comparez :

- la justesse de la réponse ;
- les sources citées ;
- les crédits consommés : survolez la réponse.

## Correction

[`correction/`](correction/README.md) contient le corrigé des étapes 3 et 4. Consultez-le après avoir rempli votre fiche.

## Livrable

La fiche `fiche-reponses.md` remplie. Les critères de validation sont dans [`validation.md`](validation.md).
