---
name: parite-ecrans
description: Écrit et lance les tests Playwright de parité entre l'ancien frontend AngularJS de MiniBank et le nouveau frontend Angular - une suite, deux projets, verte sur l'ancien avant la migration - avec l'audit d'accessibilité du nouveau. À utiliser pour migrer un écran, écrire ou corriger un test de parité, ou rendre la matrice de parité ancien et nouveau.
---
# La parité des écrans

> **Règle.** Un test de parité décrit ce que l'écran **doit** faire, pas ce que l'ancien code fait. Il se lance sur l'ancien **avant** la migration : un test qui n'y a jamais tourné ne prouve aucune parité.

## La suite

| Sujet | Choix |
|---|---|
| Dossier | `tests/MiniBank.Web.Parity` |
| Outils | `@playwright/test` 1.65.2 ; `@axe-core/playwright` 4.14.1 pour l'accessibilité |
| Projets | `ancien` (http://localhost:5080) et `nouveau` (http://localhost:4200) : partir du modèle [modeles/playwright.config.ts](modeles/playwright.config.ts) |
| Routes | Une seule écriture par test, traduite pour l'ancien (`/#!/…`) par le modèle [modeles/routes.ts](modeles/routes.ts), à copier dans `tests/` |
| Sélecteurs | Par le rôle, le libellé ou le texte d'aide (`getByRole`, `getByLabel`, `getByText`) ; jamais par une classe CSS ni une structure de balises |
| Attentes | Sur ce que l'utilisateur voit : texte, valeur, état annoncé ; on attend un texte, jamais une durée |
| Git | `node_modules/`, `test-results/`, `playwright-report/` et `.playwright-mcp/` ignorés |

## Démarche

1. **Partir de l'inventaire** de l'écran : un test par comportement à tester, au minimum.
2. **Lancer sur l'ancien seulement**, avant toute ligne du nouveau :

   ```bash
   cd tests/MiniBank.Web.Parity
   npm install
   npx playwright install chromium
   npx playwright test --project=ancien
   ```

3. **Trancher chaque test rouge sur l'ancien** :
   - le test est faux : on corrige le test ;
   - l'ancien écran a un défaut : on ne le reproduit pas. Le test se marque `test.fail(estAncien(testInfo), '<le défaut, en une phrase>')`, et il reste exigé sur le nouveau.
4. **Migrer**, puis lancer toute la suite. Tant qu'un test est rouge sur `nouveau`, on corrige l'écran, jamais le test.
5. **L'accessibilité du nouveau** : un audit axe par écran et par état (avec données, sans données, en erreur), sur le projet `nouveau`, avec les règles `wcag2a`, `wcag2aa`, `wcag21a`, `wcag21aa` et `wcag22aa` ; et un test qui remplit et envoie chaque formulaire au clavier seul.
6. **La matrice.** Lance [scripts/parite.sh](scripts/parite.sh) : il passe la suite sur les deux projets et rend un tableau, un test par ligne, son résultat sur l'ancien et sur le nouveau. Il finit en code 0 s'il n'y a aucun résultat inattendu.

## Lire la matrice

| Résultat | Sens | Que faire |
|---|---|---|
| `vert` | Le test passe | Rien |
| `échec attendu` | Le test échoue, comme le prévoit son `test.fail()` | Seulement sur `ancien`, avec sa raison écrite |
| `ROUGE` | Le test échoue sans que ce soit prévu | Sur `ancien` : trancher (étape 3). Sur `nouveau` : corriger l'écran |
| `PASSE malgré test.fail()` | Le défaut marqué a disparu | Retirer le `test.fail()`, ou revoir le test |
| `instable` | Le test a échoué puis réussi | Chercher l'attente manquante ; un test instable ne prouve rien |
