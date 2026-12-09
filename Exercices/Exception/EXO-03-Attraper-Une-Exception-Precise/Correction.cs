// ===================================================================================
//  CORRECTION — EXO 03 — Attraper une exception précise : FormatException
// ===================================================================================

namespace Exception03;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 1
        string saisie = "douze";

        // consigne 2
        try
        {
            // "douze" => int.Parse sait pas le convertir => FormatException
            int nombre = int.Parse(saisie);
            Console.WriteLine($"Tu as tapé le nombre {nombre}");
        }
        // consigne 3
        // ce catch attrape SEULEMENT les FormatException
        // ex est souligné en vert ? normal, on s'en sert pas ici => c'est juste un avertissement
        catch (FormatException ex)
        {
            Console.WriteLine($"{saisie} n'est pas un nombre");
        }

        // consigne 4
        // avec "12" => pas d'exception => on passe jamais dans le catch

        // consigne 5
        // on sait exactement ce qui s'est passé => on peut afficher un message clair
        // avec catch (Exception) on attrape tout => on sait pas si c'est ça ou une autre erreur
    }
}
