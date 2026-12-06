# Lab 3.2 — Validation

Le lab est validé quand tous les critères ci-dessous sont observables. Les commandes se lancent à la racine du dossier MiniBank, sur la branche `main` à jour (`git pull`), Docker lancé.

| # | Critère | Comment le vérifier |
|---|---|---|
| 1 | Les agents sont versionnés | `git ls-files .github/agents` liste `security-reviewer`, `db-reviewer`, `test-reviewer`, `a11y-reviewer` et `planificateur`, chacun en `.agent.md` |
| 2 | Chaque agent est en lecture seule | Chaque fichier porte `tools: ["read", "search"]` ; la fiche, partie 1, contient la réponse de `security-reviewer` à la demande de modification, et `README.md` n'a pas changé |
| 3 | Chaque relecteur rend un verdict | Chaque relecteur demande un tableau et finit par « Rien de bloquant » ou « Bloquant : … » |
| 4 | Le plan a été validé avant l'implémentation | La fiche, partie 2, contient la grille de relecture du plan |
| 5 | Les images sont construites par le SDK | `docker images --filter "reference=minibank/*"` liste `gateway`, `accounts`, `transfers` et `fxrates` ; aucun `Dockerfile` dans `src/` pour ces services |
| 6 | Les conteneurs ne tournent pas en root | Pour chaque image, `docker inspect --format '{{.Config.User}}' minibank/<service>:latest` renvoie un identifiant numérique non nul |
| 7 | Aucune vulnérabilité haute ni critique | `trivy image --quiet --scanners vuln --severity HIGH,CRITICAL --exit-code 1 minibank/<service>:latest` finit en code 0 pour les quatre images |
| 8 | Le build est propre | `dotnet build MiniBank.slnx` n'affiche aucun avertissement de vulnérabilité ; `dotnet test --solution MiniBank.slnx` est vert |
| 9 | Le rapport de revue est joint à la PR | `gh pr view <numéro de la PR de l'issue 7> --comments` montre le tableau de `security-reviewer` et sa dernière ligne |
| 10 | L'issue 7 est livrée | `gh pr checks <ce numéro>` montre `build-test` réussi, et l'issue 7 est fermée par cette PR |

## Pour aller plus loin

Ces points sont facultatifs et n'entrent pas dans la validation : la relecture en mode non interactif, et l'image sans ICU.
