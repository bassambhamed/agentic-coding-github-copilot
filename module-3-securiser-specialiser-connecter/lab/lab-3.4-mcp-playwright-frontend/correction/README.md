# Lab 3.4 — Correction

Ouvrez ce dossier **après** le lab pour comparer, ou si vous êtes bloqué. Pendant le lab, gardez-le hors de l'espace de travail de MiniBank : l'agent ne doit pas s'en inspirer.

## Contenu

Le lot `issue-9/` reproduit l'arborescence de MiniBank : on le copie tel quel à la racine du dépôt. Il ne contient ni `node_modules` ni build : `npm ci` les recrée à partir des `package-lock.json`.

| Fichiers | Usage |
|---|---|
| `src/MiniBank.Web/` : `package.json`, `package-lock.json`, `angular.json`, `tsconfig*.json`, `proxy.conf.json` | L'espace de travail Angular 22 ; `/api` relayé vers la gateway en développement |
| `src/MiniBank.Web/src/app/app.*` | Routes `/accounts/:accountId` et `/transfer`, navigation, barre des taux |
| `src/MiniBank.Web/src/app/api/` | Les contrats de l'API, typés, et l'affichage des références de virement |
| `src/MiniBank.Web/src/app/account/` | L'écran « Compte » : chargement, compte introuvable, erreur avec « Réessayer », relevé, virements émis paginés, cas vide |
| `src/MiniBank.Web/src/app/transfer/` | L'écran « Nouveau virement » : formulaire réactif typé, erreur annoncée, résultat annoncé |
| `src/MiniBank.Web/src/styles.css`, `src/index.html` | Couleurs aux contrastes AA, focus visible ; page en français |
| `src/MiniBank.Web/Dockerfile`, `.dockerignore`, `nginx/default.conf.template` | L'image : construction par Node, service par nginx sans privilège sur le port 8080, `/api/` relayé vers `MINIBANK_API_URL`, sonde `/healthz` |
| `tests/MiniBank.Web.Parity/` | La suite de parité : projets `ancien` et `nouveau`, écrans « Compte » et « Nouveau virement », référence contenant une balise, audit axe et test au clavier |
| `.mcp.json` | Les serveurs du lab 3.3, plus `playwright` : profil isolé, origines de MiniBank, outils limités |
| `.github/instructions/web.instructions.md` | Les consignes des deux frontends : affichage par interpolation seulement, accessibilité, parité |
| `.github/copilot-instructions.md`, `.gitignore` | Le nouveau frontend et sa suite de tests ; les fichiers générés ignorés |

**Réponses aux questions de la fiche.**

- **Partie 2.** Six tests passent sur l'ancien. Celui de la référence contenant une balise échoue : l'ancien écran interprète la référence comme du HTML, la balise devient un élément de la page et son code s'exécute. C'est un défaut de l'ancien, pas une erreur du test : il est marqué `test.fail()` sur `ancien`, avec sa raison, et exigé sur `nouveau`. Le nouvel écran n'affiche les données que par interpolation.

  Résultat attendu de la suite complète :

  | Projet | Réussis | En échec | Échecs attendus | Ignorés |
  |---|---|---|---|---|
  | `ancien` | 7, dont l'échec attendu | 0 | 1 | 4 : l'audit d'accessibilité ne vise que le nouveau |
  | `nouveau` | 11 | 0 | 0 | 0 |

- **Partie 3.**

  | Cas | Ce que montre l'arbre d'accessibilité |
  |---|---|
  | Chargement | Un `status` « Chargement du compte… », annoncé sans déplacer le focus. Il ne dure que le temps de la réponse : l'agent le voit rarement, sauf réponse lente |
  | Écran chargé | Titre « Compte ACC-0002 » avec l'IBAN, solde « 49,170.56 EUR », relevé et virements émis en tableaux à en-têtes |
  | `ACC-9999` | Une `alert` « Le compte ACC-9999 est introuvable. » |
  | `ACC-0049` | Le compte, et « Aucun virement émis depuis ce compte. » à la place du tableau vide |
  | Virement | Un `status` « Virement exécuté. », avec le montant débité et les frais, puis le montant crédité |
  | `accounts` arrêté | Une `alert` avec un bouton « Réessayer » ; après redémarrage, « Réessayer » recharge l'écran |

- **Partie 4.** Les lignes varient d'une session à l'autre. Les plus fréquentes : un texte d'aide utilisé comme seul libellé, un contraste insuffisant, un focus invisible, un résultat ou une erreur non annoncés, un en-tête de tableau sans portée.
- **Partie 5.** Utilisateur `101`, port `8080/tcp`, environ 115 Mo tels qu'affichés par Docker. L'image nginx de base publie ses correctifs Alpine avec retard : `apk upgrade` à la construction les applique, puis l'image repasse à l'utilisateur sans privilège.
- **Partie 6.** Un test jamais lancé sur l'ancien ne prouve aucune parité : il peut être faux, ou décrire un comportement que l'ancien n'a jamais eu. Le lancer d'abord sépare les tests faux des défauts de l'ancien, qu'il ne faut pas reproduire. Sans liste `tools`, l'agent disposerait aussi des outils qui exécutent du JavaScript dans la page ou y envoient un fichier du poste. `--allowed-origins` n'est pas une barrière de sécurité : la liste des outils et le profil isolé limitent davantage.

## Rattraper ce lab

**Prérequis :** lab 3.3 terminé ou rattrapé ; Node.js 24, Docker et Trivy installés ; l'application lancée dans un autre terminal (`dotnet run --project src/MiniBank.AppHost`).

Les fichiers copiés remplacent les vôtres : partez de `main`, propre et à jour. Sous Windows, lancez ces commandes dans Git Bash. À la racine de MiniBank, en remplaçant le chemin par celui du dossier de ce lab :

```bash
CORRECTION="<chemin du dossier du lab 3.4>/correction"
git switch main && git pull

git switch -c feat/9-frontend-angular
cp -R "$CORRECTION/issue-9/." .
git status --short                       # seuls les fichiers du lot
(cd src/MiniBank.Web && npm ci)
(cd tests/MiniBank.Web.Parity && npm ci && npx playwright install chromium && npx playwright test)
docker build -t minibank/web src/MiniBank.Web
trivy image --quiet --scanners vuln --severity HIGH,CRITICAL --exit-code 1 minibank/web && echo "minibank/web : rien de haut ni de critique"
git status --short                       # ni node_modules, ni rapport de test
git add -A
git commit -m "feat(web): écrans Compte et Nouveau virement en Angular"
git push -u origin feat/9-frontend-angular
gh pr create --title "feat(web): écrans Compte et Nouveau virement en Angular" --body "Correction du lab 3.4 appliquée.

Closes #9"
gh pr checks --watch                     # build-test au vert ; si aucun check n'est encore listé, relancez après quelques secondes
gh pr merge --squash --delete-branch
git switch main && git pull
```

Une correction copiée vous permet de suivre la suite ; elle ne valide pas ce lab.
