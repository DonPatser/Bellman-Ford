// ============================================================================
// Program.cs
// Ce fichier contient le programme principal.
// Il permet de lire le fichier du graphe, de lancer Bellman-Ford
// et d'afficher les résultats dans la console.
//
// Pour lancer le programme :
// dotnet run -- graphes/graphe_simple.txt
// dotnet run -- graphes/graphe_simple.txt -s B
// ============================================================================

using System.Globalization; // Permet de gérer correctement l'affichage des nombres.
using System.Text;          // Permet de gérer les caractères spéciaux.

// On utilise UTF8 pour que les accents et les symboles s'affichent correctement.
Console.OutputEncoding = Encoding.UTF8;


// ----- RÉCUPÉRATION DES INFORMATIONS ENTRÉES PAR L'UTILISATEUR -----

// Au départ, aucun fichier n'a encore été choisi.
string? fichier = null;

// Cette variable contiendra le nœud de départ si l'utilisateur en indique un.
string? sourceDemandee = null;

// On parcourt les arguments donnés au lancement du programme.
for (int i = 0; i < args.Length; i++)
{
    // On vérifie si l'utilisateur a utilisé l'option -s ou --source.
    if (args[i] == "-s" || args[i] == "--source")
    {
        // Il faut vérifier qu'un nom de nœud est bien indiqué après cette option.
        if (i + 1 >= args.Length)
        {
            Console.WriteLine("Erreur : l'option -s demande un nom de nœud.");
            return 1;
        }

        // On récupère le nom du nœud choisi.
        sourceDemandee = args[i + 1];

        // On passe à l'argument suivant pour ne pas le prendre pour un nom de fichier.
        i++;
    }
    // Si aucun fichier n'a encore été donné, on considère cet argument comme son chemin.
    else if (fichier == null)
    {
        fichier = args[i];
    }
    // Si on arrive ici, cela signifie qu'un argument supplémentaire a été ajouté.
    else
    {
        Console.WriteLine($"Erreur : argument inattendu '{args[i]}'.");
        return 1;
    }
}

// On vérifie qu'un fichier a bien été donné au lancement.
if (fichier == null)
{
    Console.WriteLine("Usage : dotnet run -- <fichier> [-s <noeud_source>]");
    return 1;
}


// ----- LECTURE DU GRAPHE -----

// Cette variable va contenir le graphe une fois qu'il aura été lu.
Graphe graphe;

// On essaie de lire le fichier. Si une erreur se produit, elle sera récupérée dans le catch.
try
{
    // On appelle la méthode Lire qui se trouve dans Graphe.cs.
    graphe = Graphe.Lire(fichier);
}
// On récupère les erreurs liées au fichier ou à sa structure.
catch (ErreurGraphe erreur)
{
    // On affiche directement le message qui explique le problème.
    Console.WriteLine($"Erreur : {erreur.Message}");
    return 1;
}


// ----- CHOIX DU NŒUD DE DÉPART -----

// Si l'utilisateur a choisi un nœud avec -s, on utilise celui-ci.
// Sinon, on prend automatiquement le premier nœud du graphe.
string source = sourceDemandee ?? graphe.Noeuds[0];

// On vérifie que le nœud choisi existe bien dans le graphe.
if (!graphe.Noeuds.Contains(source))
{
    Console.WriteLine($"Erreur : le nœud source '{source}' n'existe pas dans le graphe.");

    // On affiche les nœuds disponibles pour aider l'utilisateur à faire son choix.
    Console.WriteLine($"Nœuds disponibles : {string.Join(", ", graphe.Noeuds)}");

    return 1;
}


// ----- EXÉCUTION DE L'ALGORITHME -----

// On lance Bellman-Ford avec les nœuds, les arêtes et le nœud de départ.
// Les résultats du calcul sont enregistrés dans la variable resultat.
ResultatBellmanFord resultat = BellmanFord.Calculer(graphe.Noeuds, graphe.Aretes, source);

// On vérifie si l'algorithme a détecté un cycle de poids négatif.
if (resultat.CycleNegatif != null)
{
    // Un cycle négatif permet de diminuer le coût du chemin sans limite.
    Console.WriteLine("⚠ ALERTE : cycle de poids négatif détecté !");

    // On affiche les nœuds qui forment ce cycle.
    Console.WriteLine($"Cycle : {string.Join(" → ", resultat.CycleNegatif)}");

    Console.WriteLine("Les plus courts chemins ne sont pas définis (on peut diminuer la distance à l'infini).");

    return 2;
}


// ----- AFFICHAGE DES RÉSULTATS -----

// On indique depuis quel nœud les distances ont été calculées.
Console.WriteLine($"Plus courts chemins depuis le nœud {source} :");

// On parcourt tous les nœuds du graphe pour afficher les résultats.
foreach (string noeud in graphe.Noeuds)
{
    // On ne doit pas afficher le chemin vers le nœud de départ lui-même.
    if (noeud == source)
    {
        // On passe directement au nœud suivant.
        continue;
    }

    // On vérifie si le nœud peut être atteint depuis le point de départ.
    if (double.IsPositiveInfinity(resultat.Distances[noeud]))
    {
        // Si sa distance est infinie, aucun chemin n'a été trouvé.
        Console.WriteLine($"Vers {noeud} : non atteignable depuis {source}");
    }
    else
    {
        // On récupère le chemin en remontant les prédécesseurs trouvés par Bellman-Ford.
        List<string>? chemin = BellmanFord.ReconstruireChemin(resultat.Predecesseurs, source, noeud);

        // On affiche la distance calculée ainsi que les différents nœuds du chemin.
        Console.WriteLine(
            $"Vers {noeud} : distance = {FormaterNombre(resultat.Distances[noeud])}, " +
            $"chemin : {string.Join(" → ", chemin!)}");
    }
}


// Si on arrive jusqu'ici, le programme s'est exécuté correctement.
return 0;


// ----- FORMATAGE DES DISTANCES -----

// Cette méthode sert à afficher les distances de manière plus propre.
// Par exemple, elle affiche 4 au lieu de 4.0.
static string FormaterNombre(double valeur)
{
    // On regarde si le nombre est entier.
    if (valeur == Math.Floor(valeur))
    {
        // Si c'est le cas, on enlève les décimales inutiles.
        return ((long)valeur).ToString(CultureInfo.InvariantCulture);
    }

    // Sinon, on garde les décimales avec un maximum de 6 chiffres après la virgule.
    return valeur.ToString("0.######", CultureInfo.InvariantCulture);
}