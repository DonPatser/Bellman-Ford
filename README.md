# Livrable 3 : Bellman-Ford

Un programme en C# qui trouve les plus courts chemins depuis un nœud de départ
vers tous les autres nœuds d'un graphe (avec des flèches à sens unique et des
poids). Ça marche aussi avec des poids négatifs, et le programme prévient s'il
trouve un cycle négatif.

L'algorithme est implémenté sans bibliothèque externe, uniquement avec la
bibliothèque standard de .NET.

## Installation (pour pouvoir compiler et lancer le projet)

### 1. Installer le SDK .NET

C'est lui qui permet de compiler et d'exécuter du C#.

1. Va sur https://dotnet.microsoft.com/download
2. Télécharge le **SDK .NET 8.0** (ou plus récent) pour ton système, puis installe-le.
3. Ouvre un terminal et vérifie avec :
   ```bash
   dotnet --version
   ```
   Si un numéro de version s'affiche (8.0 ou plus), c'est bon.

Si tu as une version plus ancienne, ouvre `BellmanFord.csproj` et remplace
`net8.0` par ta version (par exemple `net6.0`).

### 2. Installer l'extension C# dans Visual Studio Code

Cette étape sert si tu utilises VS Code, pour avoir la coloration du code et
les messages d'erreur. Elle n'est pas obligatoire pour lancer le programme dans
un terminal.

1. Ouvre Visual Studio Code.
2. Clique sur l'icône **Extensions** à gauche (quatre carrés), ou fais
   `Ctrl + Shift + X`.
3. Dans la barre de recherche, tape **C# Dev Kit**.
4. Clique sur l'extension publiée par **Microsoft**, puis sur **Installer**.
   Elle installe aussi l'extension "C#" qui va avec.
5. Redémarre VS Code si on te le demande.

### 3. Ouvrir le projet

1. Dans VS Code : **Fichier**, puis **Ouvrir un dossier**, et choisis le dossier du projet
   (celui qui contient `BellmanFord.csproj`).
2. Ouvre un terminal intégré avec **Terminal**, puis **Nouveau terminal**.

## Comment lancer le programme

Dans le terminal, à la racine du projet :

```bash
dotnet run -- chemin/vers/graphe.txt
```

`dotnet run` compile le projet, puis l'exécute. Par défaut, le départ est le
**premier nœud** du fichier. Pour choisir un autre départ, ajoute `-s` suivi du
nom du nœud :

```bash
dotnet run -- chemin/vers/graphe.txt -s B
```

## Comment écrire un fichier de graphe

Une ligne par flèche, avec `noeud_depart noeud_arrivee poids` :

```
A B 4
A C 2
B C -3
B D 2
C D 3
D B 1
```

- On sépare avec des espaces ou des tabulations.
- Les nœuds peuvent être des nombres ou du texte (A, B, Paris...).
- Les poids peuvent être entiers ou décimaux, positifs ou négatifs.

## Exemples

### Un graphe normal

```
$ dotnet run -- graphes/graphe_simple.txt
```

Avec le fichier de l'énoncé, ça donne :

```
Plus courts chemins depuis le nœud A :
Vers B : distance = 4, chemin : A → B
Vers C : distance = 1, chemin : A → B → C
Vers D : distance = 4, chemin : A → B → C → D
```

### Choisir le départ

```
$ dotnet run -- graphe.txt -s B
Plus courts chemins depuis le nœud B :
Vers A : non atteignable depuis B
Vers C : distance = -3, chemin : B → C
Vers D : distance = 0, chemin : B → C → D
```

### Quand il y a un cycle négatif

Un cycle négatif, c'est une boucle où le coût diminue à chaque tour. Du coup il
n'y a pas de "plus court" chemin, et le programme le dit :

```
$ dotnet run -- graphes/graphe_cycle_negatif.txt
⚠ ALERTE : cycle de poids négatif détecté !
Cycle : C → A → B → C
Les plus courts chemins ne sont pas définis (on peut diminuer la distance à l'infini).
```

### Quand on ne peut pas atteindre certains nœuds

```
$ dotnet run -- graphes/graphe_non_atteignable.txt
Plus courts chemins depuis le nœud A :
Vers B : distance = 2, chemin : A → B
Vers C : distance = 5, chemin : A → B → C
Vers D : non atteignable depuis A
Vers E : non atteignable depuis A
Vers F : non atteignable depuis A
```

### Les erreurs que le programme gère

```
Erreur : Le fichier 'nope.txt' n'existe pas.
Erreur : Le graphe est vide (aucune arête dans le fichier).
Erreur : Ligne 1 : format incorrect ('A B'). Format attendu : noeud_depart noeud_arrivee poids
Erreur : Ligne 1 : le poids 'x' n'est pas un nombre.
Erreur : le nœud source 'Z' n'existe pas dans le graphe.
```

## Les fichiers du projet

```
bellman-ford-csharp/
├── Program.cs           # le programme principal : arguments et affichage
├── Graphe.cs            # lit le fichier et construit le graphe
├── BellmanFord.cs       # l'algorithme (calcul des distances, cycle négatif, chemins)
├── BellmanFord.csproj
└── graphes/             # 5 fichiers de graphes pour tester
    ├── graphe_simple.txt
    ├── graphe_entiers.txt
    ├── graphe_villes.txt
    ├── graphe_non_atteignable.txt
    └── graphe_cycle_negatif.txt
```

## Comment marche l'algorithme

1. **On prépare** : la distance du nœud de départ vaut 0, et tous les autres
   sont à l'infini (on ne les a pas encore atteints).
2. **On améliore les distances** : on fait V − 1 tours (V = nombre de nœuds).
   À chaque tour, on regarde chaque flèche (u, v, poids). Si
   `distance[u] + poids < distance[v]`, on a trouvé un meilleur chemin : on met
   à jour `distance[v]` et on retient que v vient de u.
3. **On cherche un cycle négatif** : on fait un tour de plus. Si on peut encore
   améliorer une distance, c'est qu'il y a un cycle négatif accessible depuis le
   départ. On retrouve le cycle en remontant les nœuds d'où on vient.
4. **On reconstruit les chemins** : pour chaque nœud, on remonte jusqu'au
   départ en suivant d'où on vient, puis on remet le chemin dans le bon sens.

## Complexité

- **Temps : O(V × E)**, parce qu'on fait V − 1 tours (plus un de vérification)
  et qu'à chaque tour on regarde les E arêtes.
- **Mémoire : O(V + E)**, pour stocker le graphe, les distances et les
  nœuds d'où on vient.

## Tester

Les fichiers du dossier `graphes/` servent de tests, avec et sans cycle négatif :

```bash
dotnet run -- graphes/graphe_simple.txt
dotnet run -- graphes/graphe_cycle_negatif.txt
dotnet run -- graphes/graphe_non_atteignable.txt
dotnet run -- graphes/graphe_entiers.txt
dotnet run -- graphes/graphe_villes.txt
```