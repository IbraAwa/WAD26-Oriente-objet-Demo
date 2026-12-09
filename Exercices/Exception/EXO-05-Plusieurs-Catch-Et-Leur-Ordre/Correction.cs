// ===================================================================================
//  CORRECTION — EXO 05 — Plusieurs catch et leur ordre
// ===================================================================================

namespace Exception05;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 1
        string[] notes = ["15", "douze", "8"];

        // consigne 2
        for (int i = 0; i <= 3; i++)
        {
            // consigne 3
            try
            {
                // i = 1 => "douze" => FormatException
                // i = 3 => la case existe pas => IndexOutOfRangeException
                int note = int.Parse(notes[i]);
                Console.WriteLine($"Note : {note}");
            }
            // consigne 4
            // on se sert pas de ex => pas besoin de lui donner un nom
            catch (FormatException)
            {
                Console.WriteLine($"Case {i} : pas un nombre");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine($"Case {i} : n'existe pas");
            }
            // le filet de sécurité => tout ce qu'on a pas prévu
            catch (Exception)
            {
                Console.WriteLine("Erreur inconnue");
            }
        }

        // consigne 5
        // erreur CS0160 => un catch précédent intercepte déjà toutes les exceptions de ce type

        // consigne 6
        // C# prend le PREMIER catch qui correspond
        // Exception c'est le parent de toutes les exceptions => elle correspond à tout
        // si elle est en haut => elle attrape tout et les catch en dessous servent plus à rien
        // donc le plus précis en haut, le plus général en bas
    }
}
