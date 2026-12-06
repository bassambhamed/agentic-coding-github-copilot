---
applyTo: "src/MiniBank.Web*/**"
---
# Frontend

- `src/MiniBank.Web.Legacy` : AngularJS 1.8, servi en fichiers statiques par le service web ; ni framework, ni étape de build JavaScript ajoutés. Il reste en service tant que tous ses écrans ne sont pas migrés.
- `src/MiniBank.Web` : Angular 22, écrans « Compte » et « Nouveau virement ». Composants standalone, signals, formulaires réactifs typés, `HttpClient` typé par les contrats de `src/app/api/bank-api.ts`.
- Lancer le nouveau frontend : `npm ci`, puis `npm start` dans `src/MiniBank.Web` (port 4200, `/api` relayé vers la gateway par `proxy.conf.json`).
- Les appels d'API passent par des chemins relatifs `/api/...`, servis par le Gateway.
- Textes de l'interface en français ; chaque montant est affiché avec sa devise.
- Ne pas modifier les contrats d'API pour arranger l'affichage : adapter la vue.
- Données affichées par interpolation seulement : ni `[innerHTML]`, ni `bypassSecurityTrust…`.
- Accessibilité WCAG 2.2 AA : un `<label>` par champ (le texte d'aide ne remplace pas le libellé), des boutons nommés, le focus visible, `role="status"` pour le chargement et le résultat, `role="alert"` pour les erreurs.
- Parité : `tests/MiniBank.Web.Parity` lance les mêmes tests Playwright sur l'ancien écran (projet `ancien`) et le nouveau (projet `nouveau`). Un écran migré garde ses tests de parité verts ; sélecteurs par rôle, libellé ou texte d'aide, jamais par classe CSS.
