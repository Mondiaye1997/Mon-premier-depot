using System;
using System.Collections.Generic;

public class Program
{
    // Retourne < 0 si a doit être placé AVANT b (ordre inversé si croissant = false)
    public static int Cmp<T>(T a, T b, bool croissant) where T : IComparable<T>
    {
        return croissant ? a.CompareTo(b) : b.CompareTo(a);
    }

    public static void Echanger<T>(T[] t, int i, int j)
    {
        T temp = t[i];
        t[i] = t[j];
        t[j] = temp;
    }

    // ==================================================
    // TRI n°1 : À BULLES : O(n²), stable
    // ==================================================
    public static void Bulles<T>(T[] t, bool croissant) where T : IComparable<T>
    {
        int n = t.Length;
        for (int i = 0; i < n - 1; i++)
        {
            bool echange = false;
            // Les i dernières cases sont déjà à leur place
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (Cmp(t[j + 1], t[j], croissant) < 0)
                {
                    Echanger(t, j, j + 1);
                    echange = true;
                }
            }
            if (!echange) break; // déjà trié : arrêt anticipé
        }
    }

    // ==================================================
    // TRI n°2 : PAR INSERTION : O(n²), stable
    // ==================================================
    public static void Insertion<T>(T[] t, bool croissant) where T : IComparable<T>
    {
        for (int i = 1; i < t.Length; i++)
        {
            T cle = t[i]; // élément à insérer dans la partie gauche déjà triée
            int j = i - 1;
            // On décale vers la droite les éléments qui doivent venir après la clé
            while (j >= 0 && Cmp(cle, t[j], croissant) < 0)
            {
                t[j + 1] = t[j];
                j--;
            }
            t[j + 1] = cle;
        }
    }

    // ==================================================
    // TRI n°3 : RAPIDE (QUICKSORT, récursif) : O(n log n) en moyenne, non stable
    // ==================================================
    public static void Rapide<T>(T[] t, bool croissant) where T : IComparable<T>
    {
        RapideRec(t, 0, t.Length - 1, croissant);
    }

    // Récursivité : après la partition, le même tri est appliqué à la zone gauche puis à la zone droite.
    // Chaque appel travaille sur une zone plus petite, jusqu'à arriver au cas de base.
    public static void RapideRec<T>(T[] t, int bas, int haut, bool croissant) where T : IComparable<T>
    {
        if (bas < haut) // cas de base : 0 ou 1 élément
        {
            int p = Partitionner(t, bas, haut, croissant); // le pivot est placé à son indice final
            RapideRec(t, bas, p - 1, croissant);
            RapideRec(t, p + 1, haut, croissant);
        }
    }

    public static int Partitionner<T>(T[] t, int bas, int haut, bool croissant) where T : IComparable<T>
    {
        T pivot = t[haut]; // le dernier élément sert de pivot
        int i = bas - 1;   // fin de la zone des éléments placés avant le pivot
        for (int j = bas; j < haut; j++)
        {
            if (Cmp(t[j], pivot, croissant) <= 0)
            {
                i++;
                Echanger(t, i, j);
            }
        }
        Echanger(t, i + 1, haut); // le pivot prend sa place définitive
        return i + 1;
    }

    // ==================================================
    // TRI n°4 : FUSION (MERGE SORT, récursif) : O(n log n), stable
    // ==================================================
    public static void Fusion<T>(T[] t, bool croissant) where T : IComparable<T>
    {
        FusionRec(t, 0, t.Length - 1, croissant);
    }

    // Récursivité : on coupe la zone en deux, on trie chaque moitié par un appel récursif,
    // puis on fusionne. On s'arrête quand une zone n'a plus qu'un élément (déjà trié).
    public static void FusionRec<T>(T[] t, int bas, int haut, bool croissant) where T : IComparable<T>
    {
        if (bas >= haut) return; // cas de base
        int milieu = (bas + haut) / 2;
        FusionRec(t, bas, milieu, croissant);
        FusionRec(t, milieu + 1, haut, croissant);
        Fusionner(t, bas, milieu, haut, croissant);
    }

    public static void Fusionner<T>(T[] t, int bas, int milieu, int haut, bool croissant) where T : IComparable<T>
    {
        // Copie des deux moitiés pour pouvoir réécrire dans t
        T[] gauche = new T[milieu - bas + 1];
        T[] droite = new T[haut - milieu];
        Array.Copy(t, bas, gauche, 0, gauche.Length);
        Array.Copy(t, milieu + 1, droite, 0, droite.Length);

        int i = 0, j = 0, k = bas;
        while (i < gauche.Length && j < droite.Length)
        {
            // En cas d'égalité, on prend à gauche (garantit la stabilité)
            if (Cmp(gauche[i], droite[j], croissant) <= 0) t[k++] = gauche[i++];
            else t[k++] = droite[j++];
        }
        // Recopie de ce qui reste dans l'une des deux moitiés
        while (i < gauche.Length) t[k++] = gauche[i++];
        while (j < droite.Length) t[k++] = droite[j++];
    }

    // ==================================================
    // TRI n°5 : SHELL : amélioration du tri par insertion
    // ==================================================
    public static void Shell<T>(T[] t, bool croissant) where T : IComparable<T>
    {
        // On trie d'abord des éléments éloignés, puis on réduit l'écart jusqu'à 1
        for (int ecart = t.Length / 2; ecart > 0; ecart /= 2)
        {
            for (int i = ecart; i < t.Length; i++)
            {
                T temp = t[i];
                int j = i;
                while (j >= ecart && Cmp(temp, t[j - ecart], croissant) < 0)
                {
                    t[j] = t[j - ecart];
                    j -= ecart;
                }
                t[j] = temp;
            }
        }
    }

    // ==================================================
    // TRI n°6 : PAR SÉLECTION : O(n²), non stable
    // ==================================================
    public static void Selection<T>(T[] t, bool croissant) where T : IComparable<T>
    {
        for (int i = 0; i < t.Length - 1; i++)
        {
            int m = i; // indice du meilleur candidat pour la case i
            for (int j = i + 1; j < t.Length; j++)
                if (Cmp(t[j], t[m], croissant) < 0) m = j;
            if (m != i) Echanger(t, i, m);
        }
    }

    // ==================================================
    // TRI n°7 : PAR TAS (HEAP SORT) : O(n log n), non stable
    // ==================================================
    public static void Tas<T>(T[] t, bool croissant) where T : IComparable<T>
    {
        int n = t.Length;
        // Construction du tas, en partant du dernier parent
        for (int i = n / 2 - 1; i >= 0; i--) Tamiser(t, n, i, croissant);
        for (int fin = n - 1; fin > 0; fin--)
        {
            Echanger(t, 0, fin);           // la racine va à sa place définitive
            Tamiser(t, fin, 0, croissant); // on répare le tas restant
        }
    }

    // Fait descendre l'élément i dans le tas (enfants de i : 2i+1 et 2i+2)
    public static void Tamiser<T>(T[] t, int n, int i, bool croissant) where T : IComparable<T>
    {
        while (true)
        {
            int plusGrand = i, g = 2 * i + 1, d = 2 * i + 2;
            if (g < n && Cmp(t[g], t[plusGrand], croissant) > 0) plusGrand = g;
            if (d < n && Cmp(t[d], t[plusGrand], croissant) > 0) plusGrand = d;
            if (plusGrand == i) return; // le parent est bien placé
            Echanger(t, i, plusGrand);
            i = plusGrand;
        }
    }

    // Recherche dichotomique (tableau trié en ordre croissant) : retourne l'indice, ou -1 si absent
    public static int Dichotomique(int[] t, int valeur)
    {
        int bas = 0, haut = t.Length - 1; // zone où la valeur peut encore se trouver
        while (bas <= haut)
        {
            int milieu = bas + (haut - bas) / 2;
            if (t[milieu] == valeur) return milieu;
            if (t[milieu] < valeur) bas = milieu + 1; // on garde la moitié droite
            else haut = milieu - 1;                   // on garde la moitié gauche
        }
        return -1;
    }

    // Version récursive : chaque appel garde une seule moitié de la zone ; cas de base : zone vide
    public static int DichotomiqueRec(int[] t, int valeur, int bas, int haut)
    {
        if (bas > haut) return -1; // zone vide : valeur absente
        int milieu = bas + (haut - bas) / 2;
        if (t[milieu] == valeur) return milieu;
        if (t[milieu] < valeur) return DichotomiqueRec(t, valeur, milieu + 1, haut);
        return DichotomiqueRec(t, valeur, bas, milieu - 1);
    }

    // Affiche un tableau sous la forme [ a b c ]
    public static void AfficherTableau<T>(T[] t)
    {
        Console.Write(" [ ");
        foreach (var valeur in t)
        {
            Console.Write(valeur + " ");
        }
        Console.WriteLine("] ");
    }

    // Vérifie qu'un tableau est bien trié dans l'ordre demandé
    public static bool EstTrie<T>(T[] t, bool croissant) where T : IComparable<T>
    {
        int i;
        for (i = 1; i < t.Length; i++)
        {
            // Une seule paire de voisins dans le mauvais ordre suffit à invalider le tri
            if (Cmp(t[i], t[i - 1], croissant) < 0) return false;
        }
        return true;
    }

    // Lance le tri portant le numéro indiqué (1 à 7, voir NOMS)
    public static void Trier<T>(T[] t, int numero, bool croissant) where T : IComparable<T>
    {
        switch (numero)
        {
            case 1: Bulles(t, croissant); break;
            case 2: Insertion(t, croissant); break;
            case 3: Rapide(t, croissant); break;
            case 4: Fusion(t, croissant); break;
            case 5: Shell(t, croissant); break;
            case 6: Selection(t, croissant); break;
            case 7: Tas(t, croissant); break;
        }
    }

    // Noms des 7 tris, dans l'ordre de leur numéro
    public static string[] NOMS = { "Tri à bulles", "Tri par insertion", "Tri rapide", "Tri fusion",
                                    "Tri Shell", "Tri par sélection", "Tri par tas" };

    // Applique les 7 tris sur TAB, dans les deux ordres, et vérifie les résultats
    public static void TesterTris<T>(T[] TAB) where T : IComparable<T>
    {
        int i;
        Console.Write("Tableau :");
        AfficherTableau(TAB);

        for (i = 0; i < 7; i++)
        {
            // Copies : le tableau d'origine reste intact
            T[] Croissant = (T[])TAB.Clone();
            T[] Decroissant = (T[])TAB.Clone();
            Trier(Croissant, i + 1, true);
            Trier(Decroissant, i + 1, false);

            // OK seulement si les deux copies respectent l'ordre demandé
            bool ok = EstTrie(Croissant, true) && EstTrie(Decroissant, false);

            Console.WriteLine("--- n°" + (i + 1) + " : " + NOMS[i] + " ---   [" + (ok ? "OK" : "ERREUR") + "]");
            Console.Write(" Croissant   :");
            AfficherTableau(Croissant);
            Console.Write(" Décroissant :");
            AfficherTableau(Decroissant);
        }
    }

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Plusieurs jeux d'essai d'entiers, dont les cas limites
        int[][] JEUX_ENTIERS =
        {
            new[] { 64, 25, 12, 22, 11, 90, 3 },
            new[] { 5, 4, 3, 2, 1 },            // inversé
            new[] { 1, 2, 3, 4, 5 },            // déjà trié
            new[] { 7, 7, 2, 9, 2, 7, 1 },      // doublons
            new[] { -5, 10, 0, -20, 15, 3 },    // négatifs
            new[] { 42 },                       // un seul élément
            new int[0],                         // vide
        };

        // Plusieurs jeux d'essai de chaînes de caractères
        string[][] JEUX_CHAINES =
        {
            new[] { "banane", "pomme", "cerise", "abricot", "kiwi" },
            new[] { "Amoa", "amy", "Modou", "babacar", "Ramatoulaye" },
            new[] { "Structures des données", "Mathématiques", "Programmation Web",
                    "Multimédia et infographie", "Réseaux et télématiques", "Gestion des bases de données" },
        };

        int n;

        Console.WriteLine("=========== TESTS : TABLEAUX D'ENTIERS ===========");
        for (n = 0; n < JEUX_ENTIERS.Length; n++)
        {
            Console.WriteLine("\n##### Jeu d'essai " + (n + 1) + " #####");
            TesterTris(JEUX_ENTIERS[n]);
        }

        Console.WriteLine("\n=========== TESTS : TABLEAUX DE CHAÎNES ===========");
        for (n = 0; n < JEUX_CHAINES.Length; n++)
        {
            Console.WriteLine("\n##### Jeu d'essai " + (n + 1) + " #####");
            TesterTris(JEUX_CHAINES[n]);
        }

        Console.WriteLine("\n=========== RECHERCHE DICHOTOMIQUE ===========");
        int[] tableau = { 64, 25, 12, 22, 11, 90, 3, 47, 58 };
        Fusion(tableau, true); // la recherche exige un tableau trié
        Console.Write("Tableau trié :");
        AfficherTableau(tableau);

        // Valeurs présentes (47, 3, 90) et valeur absente (50)
        foreach (int v in new[] { 47, 3, 90, 50 })
        {
            int pos = Dichotomique(tableau, v);
            int posRec = DichotomiqueRec(tableau, v, 0, tableau.Length - 1);
            if (pos >= 0)
                Console.WriteLine("Valeur " + v + " trouvée à l'indice " + pos + " (récursif : " + posRec + ")");
            else
                Console.WriteLine("Valeur " + v + " absente du tableau (récursif : " + posRec + ")");
        }
    }
}