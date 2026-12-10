---
name: verifier
description: Vérifie MiniBank lancé par les serveurs MCP de l'équipe et rend un rapport de preuves, sans rien modifier. Commande d'équipe, à lancer avec l'agent verificateur, sur appel explicite /verifier.
argument-hint: <ce qu'il faut vérifier - une issue, un critère, un écran, une donnée>
disable-model-invocation: true
---
Vérifie ce qui suit la commande, sur MiniBank en cours d'exécution. Sans objet, demande-le et arrête-toi. **Ne modifie rien.**

1. **Les serveurs.** Dis lesquels des serveurs `postgres`, `aspire` et `playwright` la vérification demande. S'il en manque un, arrête-toi et dis à l'humain lequel brancher.
2. **La liste.** Écris la liste numérotée des vérifications, chacune avec son attendu et la source de cet attendu (issue, plan, code, valeurs de référence du skill `verification-minibank`). Pour une issue, une vérification au moins par critère d'acceptation.
3. **Les observations.** Fais chaque vérification avec le serveur et l'outil qui conviennent. Note la requête, la ressource ou l'URL employée.
4. **Le rapport.** Le tableau du skill `verification-minibank`, une ligne par vérification, puis sa dernière ligne.
5. **Ce qui reste à l'humain.** Ce que tu n'as pas pu vérifier, et pourquoi : outil absent, appel refusé, action réservée à l'humain (arrêter une ressource, par exemple).

Ferme le navigateur s'il a été ouvert.
