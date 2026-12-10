#!/usr/bin/env bash
# Lance la suite de parité (tests/MiniBank.Web.Parity) et rend la matrice : un test par ligne,
# son résultat sur l'ancien et sur le nouveau frontend. L'application (AppHost) doit tourner.
# Le rapport complet est gardé dans .revue/parite.json, les messages de Playwright dans .revue/parite.log.
# Usage : bash .github/skills/parite-ecrans/scripts/parite.sh [projet ...]   (ancien, nouveau ; les deux par défaut)
# Code de sortie : 0 sans résultat inattendu, 1 sinon, 2 si la suite, ses dépendances ou l'application manquent.
set -uo pipefail

racine=$(git rev-parse --show-toplevel 2>/dev/null) || { echo "À lancer dans le dépôt MiniBank." >&2; exit 2; }
suite="$racine/tests/MiniBank.Web.Parity"
rapport="$racine/.revue/parite.json"
messages="$racine/.revue/parite.log"

[[ -f "$suite/playwright.config.ts" ]] || { echo "Suite absente : $suite/playwright.config.ts" >&2; exit 2; }
[[ -d "$suite/node_modules" ]] || { echo "Dépendances absentes : lancez « npm ci » dans tests/MiniBank.Web.Parity." >&2; exit 2; }
if ! curl -fsS -o /dev/null --max-time 5 http://localhost:5080/; then
  echo "MiniBank ne répond pas sur http://localhost:5080 : lancez l'AppHost." >&2
  exit 2
fi

projets=()
for projet in "$@"; do projets+=("--project=$projet"); done

mkdir -p "$racine/.revue"
rm -f "$rapport"
( cd "$suite" && PLAYWRIGHT_JSON_OUTPUT_FILE="$rapport" npx playwright test --reporter=json ${projets[@]+"${projets[@]}"} ) \
  >"$messages" 2>&1
if [[ ! -s "$rapport" ]]; then
  echo "Playwright n'a pas produit de rapport : lisez $messages." >&2
  exit 2
fi

jq -r '
  def verdict:
    if .status == "expected" then (if .expectedStatus == "failed" then "échec attendu" else "vert" end)
    elif .status == "skipped" then "ignoré"
    elif .status == "flaky" then "instable"
    elif .expectedStatus == "failed" then "PASSE malgré test.fail()"
    else "ROUGE" end;
  [.. | objects | select(has("specs")) | .specs[]
   | {test: "\(.file):\(.line) \(.title)",
      r: (reduce .tests[] as $t ({}; .[$t.projectName] = ($t | verdict)))}]
  | (["Test", "ancien", "nouveau"] | @tsv),
    (.[] | [.test, (.r.ancien // "-"), (.r.nouveau // "-")] | @tsv)
' "$rapport" | awk -F'\t' '{ printf "%-72s  %-26s  %s\n", $1, $2, $3 }'

inattendus=$(jq '(.stats.unexpected // 0) + (.errors | length)' "$rapport")
echo
jq -r '"Résultats : \(.stats.expected // 0) attendus, \(.stats.unexpected // 0) inattendus, \(.stats.flaky // 0) instables, \(.stats.skipped // 0) ignorés."' "$rapport"
if (( inattendus > 0 )); then
  echo "Parité non atteinte : voir les lignes ROUGE ou PASSE, et $messages."
  exit 1
fi
echo "Parité atteinte : aucun résultat inattendu."
