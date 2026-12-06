# Bibliothèque de prompts — MiniBank

Cinq prompts de référence, chacun testé sur MiniBank pendant le module 1.

Structure commune :

- **Rôle :** qui doit être l'agent ;
- **Tâche :** une seule chose, précise ;
- **Contexte :** les fichiers, l'issue, un exemple à suivre ;
- **Contraintes :** .NET 10, minimal APIs, `decimal` pour les montants ;
- **Critères :** ce qui est vérifiable, et ce qui ne doit pas changer ;
- **Méthode :** un plan d'abord, des sources citées, une question si une information manque.

## 1. Expliquer un code inconnu

Testé au lab 1.1, agent Ask, en sélectionnant la méthode à expliquer :

```text
Tu m'aides à découvrir MiniBank (.NET 10, Aspire 13, minimal APIs).
Explique #selection : ce que fait le code, les cas particuliers et les valeurs limites.
Pour chaque affirmation, cite le fichier et le membre qui la justifient.
Si le code ne permet pas de répondre, dis-le au lieu de supposer.
Ne modifie aucun fichier.
```

Ce qui le rend efficace :

- le contexte est joint, au lieu d'être cherché ;
- l'exigence de sources rend chaque affirmation vérifiable ;
- l'agent a le droit de dire qu'il ne sait pas.

## 2. Planifier une modification

Testé aux labs 1.3 et 1.4 :

```text
/plan <objectif en une phrase>.
Appuie-toi sur le code ; cite les fichiers que tu comptes lire et modifier,
et les commandes que tu comptes lancer.
Le livrable est <fichier ou comportement attendu>.
Ne modifie rien d'autre que ce qu'exige l'objectif.
Prévois la vérification : build, tests, et ce qu'il faut observer sur l'application lancée.
```

Ce qui le rend efficace :

- le plan se relit et se corrige avant la première modification ;
- le périmètre est écrit, donc tout écart se refuse ;
- la vérification fait partie du plan.

## 3. Écrire un test qui échoue

Testé au lab 1.4, issue 1 :

```text
Reproduis le constat de l'issue jointe par un test xUnit v3 qui échoue,
dans le projet tests/MiniBank.Transfers.Tests.
Couvre aussi les cas voisins de la règle : valeurs limites et demi-centimes.
Montre-moi le test rouge et le message d'échec avant toute correction.
Ne corrige pas encore le code.
```

Ce qui le rend efficace :

- le test doit échouer pour la raison décrite dans l'issue, et pas pour une autre ;
- la correction attend que le constat soit prouvé.

## 4. Relire un diff

Testé au lab 1.4, issues 1 et 2 :

```text
Relis le diff de la branche par rapport à main comme un relecteur exigeant :
respect des critères d'acceptation de l'issue, changements hors périmètre,
cas non testés. Ne modifie rien.
```

Ce qui le rend efficace :

- la grille est donnée ;
- la consigne « Ne modifie rien » sépare la relecture de la correction.

## 5. Rédiger une description de PR

Testé au lab 1.4, issues 1 et 2 :

```text
Committe sur la branche avec un message clair, pousse-la, puis ouvre la pull request
avec gh. Description courte, en quatre parties : Quoi, Pourquoi, Vérifié comment,
Points d'attention. Termine par « Closes #<numéro> ».
```

Ce qui le rend efficace :

- la structure est fixe, donc chaque PR se lit de la même façon ;
- « Vérifié comment » oblige à dire ce qui a été lancé ;
- `Closes` relie la PR à son issue et la ferme à la fusion.
