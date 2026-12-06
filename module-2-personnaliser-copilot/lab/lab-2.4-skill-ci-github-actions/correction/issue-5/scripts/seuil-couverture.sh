#!/usr/bin/env bash
# Échoue si la couverture de lignes de MiniBank.Transfers est sous le seuil.
# Usage : bash scripts/seuil-couverture.sh <rapport Cobertura> [seuil]   (0.70 par défaut)
set -euo pipefail

rapport=$1
seuil=${2:-0.70}

taux=$(grep -o '<package line-rate="[0-9.]*"[^>]*name="MiniBank.Transfers"' "$rapport" \
  | sed -E 's/.*line-rate="([0-9.]*)".*/\1/')

if [ -z "$taux" ]; then
  echo "MiniBank.Transfers absent du rapport $rapport." >&2
  exit 1
fi

echo "Couverture de lignes de MiniBank.Transfers : $taux (seuil $seuil)"
awk -v t="$taux" -v s="$seuil" 'BEGIN { exit !(t >= s) }' || { echo "Couverture sous le seuil." >&2; exit 1; }
