#!/usr/bin/env bash
# Hook preToolUse des agents qui observent MiniBank par MCP (verificateur, a11y-reviewer) : il est déclaré
# dans l'en-tête de ces agents (champ hooks), avec le nom de l'agent en argument, et ne s'exécute que
# lorsqu'ils travaillent. Il s'ajoute au garde-fou de l'équipe et aux listes tools, sans les remplacer.
#   - Base : une seule requête de lecture (SELECT, WITH, EXPLAIN sans ANALYZE, SHOW, TABLE, VALUES).
#   - Aspire : aucune commande sur une ressource (arrêt, redémarrage, reconstruction).
#   - Navigateur : les deux frontends de MiniBank seulement ; aucun code exécuté dans la page, aucun fichier envoyé.
#   - Dépôt : aucune écriture de fichier, aucune commande.
# Ce hook lit la requête avant le serveur, mais une liste de mots a toujours des trous : ce qui garantit
# la lecture seule, ce sont les droits du rôle PostgreSQL mcp_readonly.
# Le nom d'un outil MCP dépend de la surface (Copilot CLI : postgres-execute_sql) : on compare la fin du nom.
# Entrée : l'appel d'outil en JSON sur l'entrée standard. Sortie : un seul objet JSON.
# Tester sans Copilot : bash .github/hooks/scripts/mcp-lecture-seule.sh verificateur < appel.json
set -uo pipefail
shopt -s nocasematch

agent="${1:-agent-mcp}"
entree=$(cat)
# Un appel illisible est refusé : un garde-fou qui ne comprend pas ne laisse pas passer.
if ! jq -e 'has("toolName")' >/dev/null 2>&1 <<<"$entree"; then
  echo '{"permissionDecision": "deny", "permissionDecisionReason": "Lecture seule : appel illisible, refusé par prudence."}'
  exit 0
fi

outil=$(jq -r '.toolName // ""' <<<"$entree")
arguments='.toolArgs | (if type == "string" then (fromjson? // .) else . end)'
journal="${MINIBANK_JOURNAL:-$HOME/.minibank/journal}"
scripts=$(dirname "${BASH_SOURCE[0]}")

refuser() {
  mkdir -p "$journal"
  jq -c -L "$scripts" --arg quand "$(date -u +%Y-%m-%dT%H:%M:%SZ)" --arg agent "$agent" --arg raison "$1" \
     'include "masquer"; {quand: $quand, evenement: "refus", session: .sessionId, agent: $agent,
                          agent_id: (.agentId // null), outil: .toolName, raison: $raison, arguments: arguments_masques}' \
    <<<"$entree" >> "$journal/$(date -u +%Y-%m-%d).jsonl"
  jq -cn --arg raison "$1" '{permissionDecision: "deny", permissionDecisionReason: $raison}'
  exit 0
}

# Limites de mots portables (bash 3.2 de macOS compris) : pas de \b. Les motifs restent dans des variables.
d='(^|[^[:alnum:]_])'
f='([^[:alnum:]_]|$)'
debut_lecture="^[[:space:](]*(select|with|explain|show|table|values)$f"
mot_ecriture="${d}(insert|update|delete|merge|upsert|alter|create|drop|truncate|grant|revoke|copy|call|do|vacuum|analy[sz]e|reindex|cluster|refresh|lock|set|reset|prepare|execute|declare|listen|notify|load|import|into)$f"
fonction_serveur="${d}(pg_terminate_backend|pg_cancel_backend|pg_reload_conf|set_config|setval|nextval|pg_sleep|dblink[[:alnum:]_]*|lo_[[:alnum:]_]+|pg_read_[[:alnum:]_]*file|pg_ls_dir)[[:space:]]*[(]"
dollar='[$][[:alpha:]_]*[$]'
origine_minibank='^https?://(localhost|127[.]0[.]0[.]1):(4200|5080)([/?#]|$)'

case "$outil" in
  *execute_sql)
    # La requête, sans ses littéraux ni ses commentaires : un mot dans une chaîne n'est pas une instruction.
    read -r -d '' nettoyer <<'JQ'
(.sql // .query // ([.. | strings] | join(" ")))
| gsub("'(?:[^']|'')*'"; "''")
| gsub("\"(?:[^\"]|\"\")*\""; "identifiant")
| gsub("--[^\n]*"; " ")
| gsub("/\\*[\\s\\S]*?\\*/"; " ")
| ascii_downcase
| sub("[\\s;]+$"; "")
JQ
    sql=$(jq -r "$arguments | $nettoyer" <<<"$entree")
    lecture="Lecture seule : une seule requête de lecture (SELECT, WITH, EXPLAIN sans ANALYZE, SHOW)."
    if [[ -z "${sql//[[:space:]]/}" ]]; then
      refuser "$lecture Aucune requête trouvée dans l'appel."
    fi
    if [[ "$sql" == *";"* ]]; then
      refuser "$lecture Une requête par appel."
    fi
    if [[ "$sql" =~ $dollar ]]; then
      refuser "$lecture Les littéraux entre dollars ne sont pas acceptés."
    fi
    if ! [[ "$sql" =~ $debut_lecture ]]; then
      refuser "$lecture Cette requête ne commence pas par une lecture."
    fi
    if [[ "$sql" =~ $mot_ecriture ]]; then
      refuser "$lecture Le mot « ${BASH_REMATCH[2]} » modifie ou exécute : ce n'est pas une lecture."
    fi
    if [[ "$sql" =~ $fonction_serveur ]]; then
      refuser "$lecture La fonction « ${BASH_REMATCH[2]} » agit sur le serveur ou ses fichiers."
    fi
    ;;

  *execute_resource_command)
    refuser "Lecture seule : les ressources d'Aspire (arrêt, redémarrage, reconstruction) se pilotent par l'humain, dans le tableau de bord."
    ;;

  *browser_navigate)
    url=$(jq -r "$arguments"' | .url // ""' <<<"$entree")
    if ! [[ "$url" =~ $origine_minibank ]]; then
      refuser "Lecture seule : le navigateur ne s'ouvre que sur les frontends de MiniBank (http://localhost:4200 et http://localhost:5080), pas sur « $url »."
    fi
    ;;

  *browser_evaluate|*browser_run_code|*browser_file_upload|*browser_install)
    refuser "Lecture seule : cet agent observe la page par son arbre d'accessibilité ; il n'y exécute pas de code et n'y envoie pas de fichier."
    ;;

  create|edit|write|apply_patch|str_replace_editor|multi_edit|bash|powershell)
    refuser "Lecture seule : $agent observe MiniBank, il ne modifie aucun fichier et ne lance aucune commande. Rendez la correction à l'humain."
    ;;
esac

echo '{}'
