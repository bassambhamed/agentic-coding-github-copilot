---
name: inventorier-ecran
description: Inventorie un écran existant de MiniBank, d'après son code et d'après ce qu'il affiche dans un navigateur, avant de le réécrire, sans rien modifier. Commande d'équipe, à lancer avec l'agent verificateur, sur appel explicite /inventorier-ecran.
argument-hint: <écran à inventorier et son adresse, par exemple « Compte » http://localhost:5080/#!/accounts/ACC-0002>
disable-model-invocation: true
---
Inventorie l'écran désigné après la commande. Sans écran, demande-le et arrête-toi. **Ne modifie rien.**

1. **Le code.** Trouve et lis le gabarit, le contrôleur et les services de l'écran. Cite chaque fichier lu.
2. **L'écran.** Ouvre l'adresse donnée par le serveur `playwright`, puis lis l'arbre d'accessibilité. Recommence avec un cas sans données et un cas d'erreur, si l'écran en a : un identifiant inconnu, une saisie refusée par l'API.
3. **L'inventaire**, un tableau par rubrique :
   - **Routes** : l'adresse, ses paramètres.
   - **Appels d'API** : méthode, chemin, paramètres, à quel moment (chargement, action de l'utilisateur, pagination).
   - **Textes** : titres, en-têtes de colonnes, libellés, textes d'aide, boutons, messages ; mot pour mot.
   - **Règles d'affichage** : formats des montants et des dates, devise, tri, pagination, cas vide, cas d'erreur.
   - **États** : ce qui s'affiche pendant le chargement, en cas d'erreur, quand il n'y a rien à montrer ; et si l'arbre d'accessibilité l'annonce.
4. **Les écarts.** Ce que le code prévoit et que l'écran ne montre pas, ou l'inverse. Ce que tu n'as pas pu observer.
5. **Les comportements à tester**, une ligne chacun, rédigés comme ce que l'écran **doit** faire : ils deviendront les tests de parité.

Ferme le navigateur à la fin.
