# Modèle de description de PR

La commande `/ship` ouvre chaque pull request avec ce corps, et rien d'autre. Les parties entre chevrons sont à remplir ; une partie vide s'écrit « Aucun ».

```markdown
## Quoi
<ce qui change, en deux ou trois puces>

## Pourquoi
<le besoin de l'issue, en une phrase>

## Vérifié comment
<commandes lancées et leur résultat, appels d'API ou écrans vérifiés>

## Points d'attention
<ce que le relecteur doit regarder en priorité, ou « Aucun »>

Closes #<numéro de l'issue>
```

Règles :

- **Factuel.** Chaque affirmation de « Vérifié comment » correspond à une commande réellement lancée pendant la session.
- **Court.** La description se lit en moins d'une minute ; le diff donne le détail.
- **Lié.** La dernière ligne ferme l'issue à la fusion.
