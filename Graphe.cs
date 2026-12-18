// ============================================================================
// Graphe.cs
// Ce fichier sert à lire le fichier texte et à créer le graphe.
// Il prépare les données, mais le calcul des chemins se fait dans un autre fichier.
// Un graphe est composé de nœuds reliés entre eux par des arêtes.
// Exemple : A vers B avec un poids de 4 signifie que le trajet coûte 4.
// ============================================================================

using System.Globalization; // Sert à lire les nombres avec un point comme séparateur décimal.

// Une arête contient le nœud de départ, le nœud d'arrivée et le poids du trajet.
// record permet de regrouper facilement ces trois informations dans un seul type.
public record Arete(string Depart, string Arrivee, double Poids);

// Cette classe sert à gérer les erreurs qui peuvent arriver pendant la lecture du graphe.
// Elle hérite de Exception pour être utilisée comme une erreur classique en C#.
public class ErreurGraphe : Exception
{
    // Le constructeur reçoit le message qui explique l'erreur.
    // base(message) transmet ce message à la classe Exception.
    public ErreurGraphe(string message) : base(message) { }
}

// Cette classe contient les nœuds, les arêtes et la méthode qui lit le fichier.
public class Graphe
{
    // Liste des nœuds. List permet de conserver l'ordre dans lequel ils apparaissent dans le fichier.
    // La liste est accessible depuis les autres classes, mais on ne peut pas remplacer la propriété.
    public List<string> Noeuds { get; } = new List<string>();

    // Contient toutes les arêtes du graphe.
    public List<Arete> Aretes { get; } = new List<Arete>();

    // HashSet évite les doublons et permet de vérifier rapidement si un nœud a déjà été ajouté.
    // Cette collection est utilisée uniquement ici et sa référence ne peut pas être remplacée.
    private readonly HashSet<string> dejaVus = new HashSet<string>();

    // Ajoute un nœud seulement s'il n'est pas déjà présent.
    // La méthode ne renvoie rien et reçoit le nom du nœud à ajouter.
    private void AjouterNoeud(string nom)
    {
        // Add renvoie true si le nom vient d'être ajouté, et false s'il était déjà présent.
        if (dejaVus.Add(nom))
        {
            // Si le nœud est nouveau, on l'ajoute aussi à la liste principale.
            Noeuds.Add(nom);
        }
    }

    // Convertit le poids écrit dans le fichier en nombre utilisable par le programme.
    // static permet d'appeler cette méthode sans créer un objet Graphe.
    // Elle reçoit le texte à convertir et le numéro de ligne pour préciser les erreurs.
    private static double ConvertirPoids(string texte, int numeroLigne)
    {
        // TryParse tente la conversion et indique si elle a réussi.
        // InvariantCulture impose le point comme séparateur décimal.
        // out permet de récupérer le nombre converti dans la variable poids.
        bool ok = double.TryParse(texte, NumberStyles.Float, CultureInfo.InvariantCulture, out double poids);

        // Si ok vaut false, le texte n'a pas pu être converti en nombre.
        if (!ok)
        {
            // throw déclenche une erreur avec un message qui précise la ligne concernée.
            throw new ErreurGraphe($"Ligne {numeroLigne} : le poids '{texte}' n'est pas un nombre.");
        }

        // On refuse aussi NaN et Infinity, car ce ne sont pas des poids utilisables pour notre calcul.
        // || signifie OU : il suffit qu'une des deux conditions soit vraie.
        if (double.IsNaN(poids) || double.IsInfinity(poids))
        {
            // On signale que le poids fourni n'est pas valide.
            throw new ErreurGraphe($"Ligne {numeroLigne} : le poids '{texte}' n'est pas un nombre valide.");
        }

        // Si tout est correct, on renvoie le poids converti.
        return poids;
    }

    // Lit le fichier indiqué et renvoie le graphe construit à partir de son contenu.
    public static Graphe Lire(string chemin)
    {
        // On commence par créer un graphe vide.
        Graphe graphe = new Graphe();

        // Ce tableau contiendra les différentes lignes du fichier.
        string[] lignes;

        // On essaie de lire le fichier et on prévoit de récupérer les erreurs possibles avec catch.
        try
        {
            // Vérifie si le chemin donné correspond à un dossier.
            if (Directory.Exists(chemin))
            {
                // Si c'est un dossier, on arrête la lecture et on signale le problème.
                throw new ErreurGraphe($"'{chemin}' est un dossier, pas un fichier.");
            }

            // ReadAllLines lit le fichier et place chaque ligne dans le tableau.
            lignes = File.ReadAllLines(chemin);
        }
        // On gère le cas où le fichier n'existe pas.
        catch (FileNotFoundException)
        {
            // On remplace le message technique par un message plus clair.
            throw new ErreurGraphe($"Le fichier '{chemin}' n'existe pas.");
        }
        // On gère aussi le cas où un dossier du chemin est introuvable.
        catch (DirectoryNotFoundException)
        {
            // On affiche le même message car le fichier ne peut pas être trouvé.
            throw new ErreurGraphe($"Le fichier '{chemin}' n'existe pas.");
        }
        // On gère le cas où l'accès au fichier est refusé.
        catch (UnauthorizedAccessException)
        {
            // On indique que le problème vient des autorisations.
            throw new ErreurGraphe($"Impossible de lire '{chemin}' (permission refusée).");
        }
        // On récupère les autres erreurs possibles pendant la lecture.
        catch (IOException)
        {
            // On affiche un message général de lecture impossible.
            throw new ErreurGraphe($"Impossible de lire '{chemin}'.");
        }

        // On parcourt le fichier ligne par ligne.
        // i commence à 0 et augmente de 1 jusqu'à ce que toutes les lignes aient été parcourues.
        for (int i = 0; i < lignes.Length; i++)
        {
            // On ajoute 1 pour afficher le numéro de ligne habituel dans les messages d'erreur.
            int numeroLigne = i + 1;

            // Trim enlève les espaces inutiles au début et à la fin de la ligne.
            string ligne = lignes[i].Trim();

            // On ignore les lignes vides et celles qui commencent par #.
            if (ligne == "" || ligne.StartsWith("#"))
            {
                // continue permet de passer directement à la ligne suivante.
                continue;
            }

            // On sépare la ligne en plusieurs éléments en utilisant les espaces et les tabulations.
            // RemoveEmptyEntries évite de garder des éléments vides quand il y a plusieurs espaces.
            string[] morceaux = ligne.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

            // Premier cas : la ligne contient un seul élément.
            if (morceaux.Length == 1)
            {
                // Cela correspond à un nœud isolé, sans arête. On l'ajoute donc aux nœuds.
                graphe.AjouterNoeud(morceaux[0]);
            }
            // Deuxième cas : trois éléments indiquent une arête avec son départ, son arrivée et son poids.
            else if (morceaux.Length == 3)
            {
                // Le troisième élément correspond au poids de l'arête, qu'on convertit en nombre.
                double poids = ConvertirPoids(morceaux[2], numeroLigne);

                // On ajoute le nœud de départ s'il n'est pas déjà dans le graphe.
                graphe.AjouterNoeud(morceaux[0]);

                // On fait la même chose pour le nœud d'arrivée.
                graphe.AjouterNoeud(morceaux[1]);

                // On crée l'arête avec ses trois informations et on l'ajoute au graphe.
                graphe.Aretes.Add(new Arete(morceaux[0], morceaux[1], poids));
            }
            // Si la ligne ne contient ni un ni trois éléments, son format est incorrect.
            else
            {
                // On signale l'erreur en rappelant le format qui doit être respecté.
                throw new ErreurGraphe(
                    $"Ligne {numeroLigne} : format incorrect ('{ligne}'). " +
                    "Format attendu : noeud_depart noeud_arrivee poids");
            }
        }

        // Une fois le fichier parcouru, on vérifie qu'au moins un nœud a été trouvé.
        if (graphe.Noeuds.Count == 0)
        {
            // Si aucun nœud n'a été trouvé, on signale que le graphe est vide.
            throw new ErreurGraphe("Le graphe est vide (aucune arête dans le fichier).");
        }

        // Si la lecture s'est bien passée, on renvoie le graphe construit.
        return graphe;
    }
}