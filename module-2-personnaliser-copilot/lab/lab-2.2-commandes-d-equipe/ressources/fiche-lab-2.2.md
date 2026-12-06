# Fiche du lab 2.2 — Commandes d'équipe

Nom :

## 1. Les commandes sur chaque surface

| Commande | VS Code : visible dans le menu `/` | VS Code : aide de l'argument affichée | Copilot CLI : listée par `/skills list` |
|---|---|---|---|
| `/review-diff` | | | |
| `/ship` | | | |
| `/nouvel-endpoint` | | | |

## 2. Une demande sans barre oblique

Demande envoyée : « Relis le diff de ma branche par rapport à main, sans rien modifier. »

| Surface | Le skill `review-diff` a-t-il été chargé ? | Où l'avez-vous vu dans la trace ? |
|---|---|---|
| VS Code | | |
| Copilot CLI | | |

Conclusion : sur quelle surface `disable-model-invocation: true` empêche-t-il le chargement automatique ?

## 3. Ce que les commandes n'apportent pas

| Question | Votre constat |
|---|---|
| D'où vient la structure des tests d'intégration créés par `/nouvel-endpoint` ? La retrouverait-on à l'identique sur une autre issue ? | |
| Quel modèle de fichier, quel script auriez-vous voulu joindre à une commande ? | |
| Qu'avez-vous dû penser à lancer vous-même ? | |

## 4. L'issue 3

| Vérification | Résultat |
|---|---|
| `GET /api/transfers/limits/ACC-0002` avant le virement | |
| Le même appel après un virement de 300 | |
| `GET /api/transfers/limits/ACC-9999` | |
| Numéro de la PR, et parties du modèle présentes | |
