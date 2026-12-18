// ============================================================================
// BellmanFord.cs
// Ce fichier contient l'algorithme de Bellman-Ford.
// Il sert à calculer les plus courts chemins entre les différents nœuds.
// Il permet aussi de détecter les cycles de poids négatif.
// ============================================================================

// Cette classe permet de regrouper les différents résultats du calcul.
public class ResultatBellmanFord
{
    // Dictionnaire qui contient la distance minimale entre la source et chaque nœud.
    public Dictionary<string, double> Distances { get; }

    // Pour chaque nœud, on garde le nœud précédent sur le chemin le plus court.
    // Le ? signifie que cette valeur peut être null si aucun prédécesseur n'existe.
    public Dictionary<string, string?> Predecesseurs { get; }

    // Cette liste contient les nœuds du cycle négatif s'il y en a un.
    // Sinon, elle reste à null.
    public List<string>? CycleNegatif { get; }

    // Le constructeur reçoit les trois résultats et les stocke dans la classe.
    public ResultatBellmanFord(
        Dictionary<string, double> distances,
        Dictionary<string, string?> predecesseurs,
        List<string>? cycleNegatif)
    {
        Distances = distances;
        Predecesseurs = predecesseurs;
        CycleNegatif = cycleNegatif;
    }
}


// Cette classe regroupe les méthodes utilisées pour appliquer Bellman-Ford.
public static class BellmanFord
{
    // Méthode principale qui calcule les distances minimales depuis un nœud de départ.
    public static ResultatBellmanFord Calculer(List<string> noeuds, List<Arete> aretes, string source)
    {
        // ---------- ÉTAPE 1 : INITIALISATION ----------

        // On crée un dictionnaire vide pour enregistrer les distances.
        Dictionary<string, double> distances = new Dictionary<string, double>();

        // On crée un autre dictionnaire pour enregistrer les prédécesseurs.
        Dictionary<string, string?> predecesseurs = new Dictionary<string, string?>();

        // On parcourt tous les nœuds du graphe.
        foreach (string noeud in noeuds)
        {
            // Au départ, on considère que tous les nœuds sont inatteignables.
            // On leur donne donc une distance infinie.
            distances[noeud] = double.PositiveInfinity;

            // Aucun prédécesseur n'est encore connu.
            predecesseurs[noeud] = null;
        }

        // La distance entre le nœud de départ et lui-même est toujours égale à 0.
        distances[source] = 0;

        // On récupère le nombre total de nœuds du graphe.
        int nbNoeuds = noeuds.Count;


        // ---------- ÉTAPE 2 : RELAXATION ----------

        // On effectue au maximum V-1 passages.
        // C'est suffisant car un plus court chemin sans cycle peut contenir au maximum V-1 arêtes.
        for (int passe = 0; passe < nbNoeuds - 1; passe++)
        {
            // Cette variable permet de savoir si une distance a été modifiée pendant le passage.
            bool changement = false;

            // On parcourt toutes les arêtes du graphe.
            foreach (Arete arete in aretes)
            {
                // On vérifie deux choses :
                // 1. Le nœud de départ doit être atteignable.
                // 2. Le passage par cette arête doit donner une distance plus courte.
                if (!double.IsPositiveInfinity(distances[arete.Depart])
                    && distances[arete.Depart] + arete.Poids < distances[arete.Arrivee])
                {
                    // On met à jour la distance car on a trouvé un chemin plus court.
                    distances[arete.Arrivee] = distances[arete.Depart] + arete.Poids;

                    // On enregistre le nœud de départ comme prédécesseur.
                    predecesseurs[arete.Arrivee] = arete.Depart;

                    // On indique qu'une modification a été effectuée.
                    changement = true;
                }
            }

            // Si aucune distance n'a changé pendant ce passage, on peut arrêter.
            if (!changement)
            {
                // Inutile de continuer puisque les distances sont déjà stabilisées.
                break;
            }
        }


        // ---------- ÉTAPE 3 : DÉTECTION D'UN CYCLE NÉGATIF ----------

        // On effectue un passage supplémentaire pour vérifier si une distance peut encore diminuer.
        // Si c'est possible, cela signifie qu'un cycle négatif est présent.
        string? sommetModifie = null;

        // On vérifie une nouvelle fois toutes les arêtes.
        foreach (Arete arete in aretes)
        {
            // On reprend la même condition que pendant la relaxation.
            if (!double.IsPositiveInfinity(distances[arete.Depart])
                && distances[arete.Depart] + arete.Poids < distances[arete.Arrivee])
            {
                // On met à jour la distance pour pouvoir retrouver le cycle ensuite.
                distances[arete.Arrivee] = distances[arete.Depart] + arete.Poids;

                // On met également à jour le prédécesseur.
                predecesseurs[arete.Arrivee] = arete.Depart;

                // On garde le nœud qui a subi cette modification.
                sommetModifie = arete.Arrivee;
            }
        }

        // Si aucun nœud n'a été modifié, aucun cycle négatif n'a été détecté.
        if (sommetModifie == null)
        {
            // On renvoie les distances et les prédécesseurs sans cycle négatif.
            return new ResultatBellmanFord(distances, predecesseurs, null);
        }


        // ---------- ÉTAPE 4 : RETROUVER LE CYCLE NÉGATIF ----------

        // On part du dernier nœud dont la distance a été modifiée.
        string sommet = sommetModifie;

        // On remonte plusieurs fois les prédécesseurs pour être sûr d'arriver dans le cycle.
        // On effectue autant de déplacements qu'il y a de nœuds.
        for (int i = 0; i < nbNoeuds; i++)
        {
            // On passe au nœud précédent.
            sommet = predecesseurs[sommet]!;
        }

        // On crée une liste qui contiendra les nœuds du cycle.
        List<string> cycle = new List<string> { sommet };

        // On récupère le prédécesseur du nœud actuel.
        string courant = predecesseurs[sommet]!;

        // On continue à remonter les prédécesseurs jusqu'à revenir au point de départ.
        while (courant != sommet)
        {
            // On ajoute le nœud actuel dans la liste.
            cycle.Add(courant);

            // On passe au prédécesseur suivant.
            courant = predecesseurs[courant]!;
        }

        // On ajoute une dernière fois le premier nœud pour fermer le cycle.
        cycle.Add(sommet);

        // Le cycle a été récupéré dans le sens inverse, on remet donc les nœuds dans le bon ordre.
        cycle.Reverse();

        // On renvoie les résultats avec le cycle négatif détecté.
        return new ResultatBellmanFord(distances, predecesseurs, cycle);
    }


    // Cette méthode permet de retrouver le chemin entre le nœud de départ et une destination.
    // Elle utilise les prédécesseurs enregistrés pendant le calcul.
    public static List<string>? ReconstruireChemin(
        Dictionary<string, string?> predecesseurs, string source, string destination)
    {
        // On commence par la destination et on va remonter vers la source.
        List<string> chemin = new List<string> { destination };

        // Cette variable représente le nœud sur lequel on se trouve actuellement.
        string courant = destination;

        // On continue jusqu'à retrouver le nœud de départ.
        while (courant != source)
        {
            // On récupère le nœud qui précède le nœud actuel.
            string? precedent = predecesseurs[courant];

            // Si aucun prédécesseur n'existe, cela signifie qu'on ne peut pas atteindre la source.
            if (precedent == null)
            {
                // On renvoie null pour indiquer qu'aucun chemin n'a été trouvé.
                return null;
            }

            // On remonte d'un nœud dans le chemin.
            courant = precedent;

            // On ajoute ce nœud à la liste.
            chemin.Add(courant);
        }

        // Comme on a construit le chemin à l'envers, on inverse la liste.
        // On obtient ainsi le chemin dans le bon sens : source vers destination.
        chemin.Reverse();

        // On renvoie le chemin complet.
        return chemin;
    }
}