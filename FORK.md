# Ce fork — compatible Linux

Fork de [`BlatteCarbo/givre-dofus3`](https://github.com/BlatteCarbo/givre-dofus3)
rendu **compilable et testable sous Linux** (.NET 10), pour servir de base de
développement et de banc d'essai. Le `README.md` d'origine décrit le projet amont.

## Ce qui a été ajouté

- **`linux-support/`** — un GivreCore de remplacement (codec protobuf open source +
  transport **inerte**) et un script `setup-linux.sh` idempotent qui met tout en place,
  compile et teste. Voir `linux-support/README-INFRA.md`.
- **`GivreClone.CoreTests/`** — un projet de test isolé qui exécute 742 tests du cœur
  (protocole, moteur) sous Linux. Voir `GivreClone.CoreTests/README.md`.
- **`.github/workflows/ci.yml`** — intégration continue qui rejoue le tout à chaque push.

## Démarrage rapide

Prérequis : SDK .NET 10 sous Linux.

```bash
bash linux-support/setup-linux.sh
```

Attendu : `Protocol et Engine compilent, PureTests + CoreTests passent`
(372 + 742 tests au vert).

## État

| Composant | État |
| --- | --- |
| `GivreClone.Protocol` | compile, testé |
| `GivreClone.Engine` | compile (transport désactivé) |
| `GivreClone.PureTests` | 372 tests au vert |
| `GivreClone.CoreTests` | 742 tests au vert |
| `GivreClone.App`, grosse suite `GivreClone.Tests` | non compilables ici : dépendent du launcher Ankama absent du dépôt |

## Portée

Ce fork ne se connecte pas au jeu. La couche transport de givre (proxy, connexion
sans client, injection) est absente du dépôt amont et remplacée ici par des shims
inertes. L'exécution de scripts se fait sur le banc d'essai
[`givre-sim`](https://github.com/fydha/givre-sim), un monde simulé.
