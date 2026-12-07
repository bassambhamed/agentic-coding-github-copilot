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

Cette étape se passe dans l'éditeur, sans la vue Chat. Copilot y fait deux sortes de propositions, sans que vous lui demandiez rien :

- la **suggestion en ligne** complète ce que vous êtes en train de taper, à l'endroit du curseur. Elle s'affiche en grisé ;
- la **suggestion de prochaine modification** anticipe la modification qui découle de celle que vous venez de faire, éventuellement ailleurs dans le fichier. Une flèche dans la marge indique où elle se trouve.

Vous allez provoquer l'une puis l'autre, apprendre à les accepter, les refuser ou les parcourir, puis annuler toutes vos modifications.

Ouvrez `src/MiniBank.Transfers/Domain/TransferFeeCalculator.cs`. Le fichier contient une seule méthode, `Compute`, qui calcule les frais d'un virement. Vérifiez dans la barre d'état que l'icône Copilot n'indique pas de suggestions désactivées ou en pause.

#### 2.1 Suggestion en ligne : écrire une méthode à partir d'un commentaire

Vous allez ajouter une méthode `TotalDebit`, qui renvoie le montant débité du compte source : le montant du virement plus les frais. Vous n'en écrivez que le commentaire et le début de la signature, et Copilot propose le reste.

1. Placez le curseur juste après l'accolade fermante de `Compute`, avant celle de la classe, et appuyez deux fois sur **Entrée**.
2. Tapez au clavier ces deux lignes :

   ```csharp
   /// <summary>Montant total débité du compte source : le montant du virement plus les frais.</summary>
   public static decimal TotalDebit(
   ```

   Pendant la frappe, Copilot propose déjà de compléter le commentaire : continuez à taper sans en tenir compte. N'utilisez pas **Tab** pour indenter, car il accepterait la suggestion affichée.
3. Arrêtez-vous après la parenthèse ouvrante et attendez une ou deux secondes. Copilot affiche la suite en grisé : les paramètres, puis souvent le corps de la méthode. **Ne l'acceptez pas tout de suite : lisez-la.**
4. Survolez le texte grisé. Une barre d'outils apparaît, avec des flèches et un compteur (par exemple `1/3`) : parcourez les propositions et comparez-les. S'il n'y en a qu'une, c'est normal.
5. Appuyez sur **Échap** : la suggestion disparaît. Pour en redemander une sans retaper, ouvrez la palette de commandes (**⇧⌘P** ou **Ctrl+Maj+P**) et lancez **Trigger Inline Suggestion**.
6. Acceptez la suggestion en deux temps :
   - **⌘→** (ou **Ctrl+→**) n'accepte que le mot suivant : appuyez deux ou trois fois et regardez le texte passer du gris au normal ;
   - **Tab** accepte tout le reste.

   Si la suggestion s'arrête à la signature, passez à la ligne : Copilot propose alors le corps, que vous acceptez de la même façon.
7. Relisez ce que vous avez accepté, comme le code d'un collègue :
   - la méthode réutilise-t-elle `Compute`, ou recalcule-t-elle les frais elle-même ?
   - ses paramètres suffisent-ils pour calculer les frais ?
   - le code compile-t-il ? Aucun soulignement rouge ne doit apparaître.

#### 2.2 Prochaine modification : laisser Copilot terminer un renommage

Vous allez renommer un paramètre à moitié, à la main, et observer Copilot proposer la suite.

1. Dans la signature de `Compute`, double-cliquez sur `crossCurrency` pour le sélectionner, puis tapez `isCrossCurrency`.

   N'utilisez pas **F2** (**Rename Symbol**) : cette commande renomme toutes les occurrences d'un coup, et il ne resterait rien à proposer à Copilot.
2. Le paramètre porte désormais un nouveau nom, mais le corps de la méthode utilise encore l'ancien : `crossCurrency` est souligné en rouge dans `if (!crossCurrency)`. Une flèche apparaît dans la marge de gauche : Copilot a une modification à proposer.
3. Appuyez une première fois sur **Tab** : le curseur saute à la modification proposée, qui s'affiche dans l'éditeur. Lisez-la.
4. Appuyez une seconde fois sur **Tab** pour l'accepter, ou sur **Échap** pour la refuser. Après acceptation, le soulignement rouge disparaît.
5. Si une autre flèche apparaît, examinez la proposition suivante de la même façon. Par exemple, Copilot peut proposer de renommer aussi le paramètre de `TotalDebit`. Est-ce nécessaire au code, ou seulement une question de cohérence ? Acceptez ou refusez en connaissance de cause.

Si aucune flèche n'apparaît, ouvrez les paramètres (**⌘,** ou **Ctrl+,**), cherchez `github.copilot.nextEditSuggestions.enabled`, cochez-le, puis recommencez le renommage.

> **À retenir.** Pour un simple renommage, **F2** reste le bon outil, car il est exact et exhaustif. La suggestion de prochaine modification sert surtout quand la suite d'une modification ne se déduit pas mécaniquement, comme ajouter un champ puis l'utiliser.

#### 2.3 Revenir à l'état d'origine

Le fichier n'a jamais été enregistré : il suffit d'abandonner les modifications.

1. Dans la palette de commandes, lancez **File: Revert File**.
2. Vérifiez que l'onglet n'est plus marqué comme modifié (pas de point à côté du nom), et que `TotalDebit` et `isCrossCurrency` ont disparu.

Si vous avez enregistré le fichier entre-temps, **Revert File** ne suffit plus : prévenez le formateur avant de passer au lab 1.2.

#### À reporter dans la fiche

Remplissez le tableau « Étape 2 » de la fiche, une ligne par suggestion :

- **Ce qui l'a déclenchée :** pour la suggestion en ligne, le commentaire et le début de signature que vous avez tapés ; pour la prochaine modification, votre renommage à la main. Précisez ce que vous avez observé ;
- **Acceptée ?** : oui, non ou en partie, et pourquoi ;
- **L'auriez-vous acceptée sans la relire ?** : justifiez d'une phrase, d'après ce que votre relecture a montré.

Cochez enfin la case « `File: Revert File` lancé ».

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
