# Lab 3.4 — Validation

Le lab est validé quand tous les critères ci-dessous sont observables. Les commandes se lancent à la racine du dossier MiniBank, sur la branche `main` à jour (`git pull`), Docker lancé. Pour le critère 3, l'application tourne (`dotnet run --project src/MiniBank.AppHost`).

| # | Critère | Comment le vérifier |
|---|---|---|
| 1 | Le nouveau frontend est en Angular récent | `jq -r '.dependencies["@angular/core"]' src/MiniBank.Web/package.json` renvoie une version 22 ; `grep -rnE "NgModule\|standalone: false" src/MiniBank.Web/src` n'affiche rien |
| 2 | Signals et formulaire typé | `grep -rlE "signal\(\|input\(" src/MiniBank.Web/src/app` liste les composants des deux écrans ; le formulaire de virement est un `FormGroup` aux contrôles typés, sans `UntypedFormGroup` |
| 3 | La parité est vérifiée | Dans `tests/MiniBank.Web.Parity`, `npx playwright test` se termine sans échec ; les seuls tests en échec attendu sur `ancien` sont marqués `test.fail()` avec leur raison ; le test de la référence contenant une balise passe sur `nouveau` |
| 4 | Aucun bloquant d'accessibilité | La suite contient l'audit axe des trois écrans et le test au clavier, et ils passent ; la fiche, partie 4, contient le rapport de `a11y-reviewer`, dont la dernière ligne est « Rien de bloquant » après correction |
| 5 | Les trois états ont été vérifiés dans le navigateur | La fiche, partie 3, contient ce que l'agent a vu par le serveur `playwright` : chargement, compte inconnu, compte sans virement, virement, ressource `accounts` arrêtée |
| 6 | Le serveur `playwright` est limité | `jq -r '.mcpServers.playwright.args \| join(" ")' .mcp.json` contient `--isolated` et `--allowed-origins` ; `jq '.mcpServers.playwright.tools \| index("browser_evaluate"), index("browser_run_code_unsafe")' .mcp.json` renvoie `null` deux fois |
| 7 | L'image ne tourne pas en root | `docker build -t minibank/web src/MiniBank.Web` réussit ; `docker inspect --format '{{.Config.User}} {{.Config.ExposedPorts}}' minibank/web` renvoie un identifiant numérique non nul et `8080/tcp` |
| 8 | Aucune vulnérabilité haute ni critique | `trivy image --quiet --scanners vuln --severity HIGH,CRITICAL --exit-code 1 minibank/web` finit en code 0 |
| 9 | Rien de généré dans le dépôt | `git ls-files \| grep -E "node_modules\|/dist/\|\.angular/\|test-results\|playwright-report\|\.playwright-mcp"` n'affiche rien |
| 10 | L'issue 9 est livrée | `gh pr checks <numéro de la PR de l'issue 9>` montre `build-test` réussi, et l'issue 9 est fermée par cette PR |

## Pour aller plus loin

Ces points sont facultatifs et n'entrent pas dans la validation : la parité en CI, et l'inventaire de l'écran « Clients ».
