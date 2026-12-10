#!/usr/bin/env bash
# Écrit dans .revue/migration.sql le script SQL idempotent de toutes les migrations EF Core d'un service,
# pour db-reviewer, qui lit mais n'exécute rien. Ne touche pas à la base.
# Usage : bash .github/skills/postgres-aspire/scripts/script-migration.sh [projet, src/MiniBank.Accounts par défaut]
set -uo pipefail

racine=$(git rev-parse --show-toplevel 2>/dev/null) || { echo "À lancer dans le dépôt MiniBank." >&2; exit 1; }
cd "$racine" || exit 1

projet="${1:-src/MiniBank.Accounts}"
if [[ ! -d "$projet/Data/Migrations" ]]; then
  echo "Aucune migration dans $projet/Data/Migrations : créez-la d'abord (dotnet ef migrations add)." >&2
  exit 1
fi

mkdir -p .revue
if ! git check-ignore -q .revue/migration.sql; then
  echo "Attention : .revue/ n'est pas ignoré par Git. Ajoutez la ligne « .revue/ » au .gitignore." >&2
fi

if ! dotnet tool restore >/dev/null; then
  echo "dotnet tool restore a échoué : dotnet-ef est-il déclaré dans dotnet-tools.json ?" >&2
  exit 1
fi

# dotnet ef ne restaure pas les paquets d'un projet jamais compilé : on compile d'abord.
if ! dotnet build "$projet" --nologo -v q >/dev/null; then
  echo "La compilation de $projet a échoué : corrigez-la d'abord (dotnet build $projet)." >&2
  exit 1
fi

if ! dotnet ef migrations script --idempotent --no-build --project "$projet" --output .revue/migration.sql >/dev/null; then
  echo "dotnet ef migrations script a échoué : relancez-le sans ce script pour lire l'erreur." >&2
  exit 1
fi

echo "Script SQL des migrations de $projet : .revue/migration.sql ($(wc -l < .revue/migration.sql | tr -d ' ') lignes)."
echo "Migrations :"
dotnet ef migrations list --project "$projet" --no-build --no-connect 2>/dev/null | sed -n 's/^\([0-9]\{14\}_.*\)$/  \1/p'
