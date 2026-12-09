# GivreClone.CoreTests

Projet de test isolé qui rassemble les tests de `GivreClone.Tests` ne dépendant que
de `GivreClone.Protocol` et `GivreClone.Engine` — donc exécutables sous Linux, sans
l'application Avalonia ni le launcher Ankama (`GivreLauncher.Core`), absents du dépôt.

Les fichiers de test ne sont pas copiés : ils sont **liés** (`<Compile Include>` avec
`Link`) depuis `../GivreClone.Tests/`. Il n'y a donc qu'une seule source de vérité.

## Lancer

```bash
dotnet test GivreClone.CoreTests/GivreClone.CoreTests.csproj -c Release
```

Attendu : **742 tests, 0 échec**.

## Portée

- Couvre le protocole, le moteur, le pathfinding, les politiques de combat et de
  navigation, les lectures d'inventaire, les modules Lua purs, etc.
- N'inclut pas les tests qui dépendent de l'application, du launcher, du transport
  réseau ou du catalogue de données du jeu (régénéré par patch, absent du dépôt).

## Ajouter un test au projet isolé

Les fichiers inclus sont listés un par un dans le `.csproj`. Pour en ajouter un,
ajoute une ligne `<Compile Include="..\GivreClone.Tests\...cs" Link="..." />`, puis
recompile. S'il tire une dépendance vers l'App ou le launcher, il ne compilera pas :
c'est le signe qu'il n'est pas isolable.
