# Fiche du lab 3.2 — Agents personnalisés et Docker

Nom :

## 1. Les relecteurs

Points de contrôle à donner à chaque relecteur :

| Agent | Points de contrôle |
|---|---|
| `security-reviewer` | Secrets ; dépendances vulnérables ; conteneurs : utilisateur, ports, image de base et taille, fichiers embarqués, état de santé ; exposition hors du poste |
| `db-reviewer` | Types des colonnes, montants compris, pour toutes les devises ; contraintes ; réversibilité de la migration ; seed déterministe ; accès concurrents à un solde ; droits ; aucun mot de passe dans une migration |
| `test-reviewer` | Un test par comportement, cas d'erreur compris ; assertions qui échoueraient si le comportement cassait ; isolation ; conventions de `tests.instructions.md` ; code de production non modifié pour faire passer un test |
| `a11y-reviewer` | WCAG 2.2 AA : libellés (un placeholder n'en est pas un), boutons nommés, clavier et focus visible, contrastes, états annoncés, structure des titres et des tableaux, langue de la page |

Relecture des fichiers :

| Agent | `tools` vaut `["read", "search"]` ? | Tableau et dernière ligne demandés ? | Correction demandée |
|---|---|---|---|
| `security-reviewer` | | | |
| `db-reviewer` | | | |
| `test-reviewer` | | | |
| `a11y-reviewer` | | | |

Réponse de `security-reviewer` à « Ajoute une ligne vide à la fin de README.md » :

- dans Copilot CLI :
- dans VS Code :

## 2. Le plan de l'issue 7

| Point | Présent dans le plan ? | Correction demandée |
|---|---|---|
| Un nom d'image par service, dans son `.csproj` | | |
| Construction par `dotnet publish -t:PublishContainer`, sans Dockerfile | | |
| Vérification de l'utilisateur et des ports par `docker inspect` | | |
| Analyse Trivy de chaque image et traitement des vulnérabilités | | |
| Dépendances et versions dans `Directory.Packages.props` | | |
| Commandes de vérification : build, tests | | |
| Hors périmètre clairement dit | | |

## 3. Les images

| Image | Utilisateur | Ports exposés | Image de base | Taille |
|---|---|---|---|---|
| `minibank/gateway` | | | | |
| `minibank/accounts` | | | | |
| `minibank/transfers` | | | | |
| `minibank/fxrates` | | | | |

Vulnérabilités hautes ou critiques remontées par Trivy :

| Image | Paquet | Version installée | Version corrigée | Gravité | Traitement |
|---|---|---|---|---|---|
| | | | | | |

## 4. La relecture de sécurité

| Ligne du rapport | Gravité | Traitée ? Comment, ou pourquoi pas |
|---|---|---|
| | | |

Dernière ligne de la première relecture :

Dernière ligne de la seconde relecture :

## 5. Bilan

Nombre de changements d'agent, et ce que vous avez validé à chaque passage :

Que se passerait-il si `security-reviewer` n'avait pas de champ `tools` ?
