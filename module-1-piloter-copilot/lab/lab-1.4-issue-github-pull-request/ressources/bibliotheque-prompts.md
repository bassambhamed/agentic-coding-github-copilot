# Bibliothèque de prompts — MiniBank

Cinq prompts de référence, chacun testé sur MiniBank pendant le module 1. Pour chacun, gardez la version qui a donné le meilleur résultat, et notez ce qui l'a rendue efficace.

Structure commune :

- **Rôle :** qui doit être l'agent ;
- **Tâche :** une seule chose, précise ;
- **Contexte :** les fichiers, l'issue, un exemple à suivre ;
- **Contraintes :** .NET 10, minimal APIs, `decimal` pour les montants ;
- **Critères :** ce qui est vérifiable, et ce qui ne doit pas changer ;
- **Méthode :** un plan d'abord, des sources citées, une question si une information manque.

## 1. Expliquer un code inconnu

Testé au lab 1.1, sur :

```text

```

Ce qui le rend efficace :

## 2. Planifier une modification

Testé au lab 1.3 ou 1.4, sur :

```text

```

Ce qui le rend efficace :

## 3. Écrire un test qui échoue

Testé au lab 1.4, issue 1 :

```text

```

Ce qui le rend efficace :

## 4. Relire un diff

Testé au lab 1.4, issues 1 et 2 :

```text

```

Ce qui le rend efficace :

## 5. Rédiger une description de PR

Testé au lab 1.4, issues 1 et 2 :

```text

```

Ce qui le rend efficace :
