# Infra du fork givre — build, test, intégration continue

Cette infra rend le fork **compilable, testable et versionnable sous Linux**, de façon
reproductible. Elle couvre le cœur du projet : `GivreClone.Protocol` et
`GivreClone.Engine`, plus la suite `GivreClone.PureTests`.

Elle ne contient, n'ajoute et ne permet **aucune connexion au jeu**. La couche
transport de givre (proxy MITM, connexion sans client, injection) est absente du
dépôt d'origine ; elle est remplacée ici par des shims inertes qui refusent toute
connexion. Cette infra s'arrête là : elle sert à développer et tester le fork, pas à
faire tourner un bot.

## Contenu

```
linux-support/
  GivreCore.csproj.txt   projet du GivreCore de remplacement
  Protobuf.cs            codec protobuf générique (open source)
  Transport.cs           transport INERTE : toute connexion lève une exception
  setup-linux.sh         installe les shims, patche les csproj, build + test
  README-INFRA.md        ce fichier
.github/workflows/ci.yml  CI : rejoue setup-linux.sh à chaque push
```

## Mise en place locale

Dans un clone du fork, sous Linux avec le SDK .NET 10 :

```bash
bash linux-support/setup-linux.sh
```

Le script est idempotent. Il doit finir par :

```
>> OK : Protocol et Engine compilent, PureTests passent.
```

## Versionner sur ton dépôt

Depuis le clone, une fois les fichiers `linux-support/` et `.github/` ajoutés :

```bash
git add linux-support .github
git commit -m "infra Linux : shims GivreCore inertes, setup reproductible, CI"
git remote set-url origin https://github.com/TON_COMPTE/givre-dofus3.git
git push origin HEAD
```

Les fichiers générés par le script (`shims/`, `bin/`, `obj/`) n'ont pas à être
versionnés : la CI les régénère. Ajoute-les à `.gitignore` si besoin.

## Intégration continue

`.github/workflows/ci.yml` installe .NET 10, lance `setup-linux.sh`, et échoue si la
compilation ou un test échoue. Elle se déclenche à chaque push et pull request. Tu
vois l'état dans l'onglet « Actions » de ton dépôt GitHub.

## Déploiement en service

Le seul exécutable de ce projet qui fonctionne sans transport est le banc d'essai
GivreSim (livré à part), qui exécute des scripts sur un monde simulé. Son paquet
contient un service systemd et un Dockerfile. Le moteur `GivreClone.Engine`, lui, ne
produit rien d'utile sans la couche transport absente — déployer son binaire seul n'a
pas d'intérêt.

## Ce qui n'est pas ici, et ne le sera pas

- `GivreCore.Mitm` réel (proxy entre le client et le serveur).
- `GivreCore.Injection` réel (injection de DLL dans le jeu).
- La connexion sans client au serveur officiel.

Ces pièces font tourner des comptes sur les serveurs d'Ankama, en infraction avec
leurs conditions d'utilisation. Elles ne font pas partie de ce fork.
