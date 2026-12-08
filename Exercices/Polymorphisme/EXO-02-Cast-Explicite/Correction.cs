// ===================================================================================
//  CORRECTION — EXO 02 — Retrouver l'enfant : le cast explicite
// ===================================================================================

namespace Polymorphisme02;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        // un film rangé dans une variable Media => cast implicite (exo 01)
        Media media = new Film { Titre = "Shrek", Duree = 90 };

        Console.WriteLine($"Titre : {media.Titre}");

        // consigne 4
        // erreur CS0266 => impossible de convertir implicitement Media en Film
        // le compilateur dit même qu'une conversion explicite existe => il attend le (Film)
        //Film film = media;

        // consigne 5
        // (Film) => cast explicite
        // je dis au compilateur : t'inquiète, je sais que c'est un Film
        Film film = (Film)media;

        Console.WriteLine($"Film : {film.Titre}, {film.Duree} minutes");

        // consigne 6
        Media autre = new Livre { Titre = "Harry Potter", NombrePages = 300 };

        Livre livre = (Livre)autre;

        Console.WriteLine($"Livre : {livre.Titre}, {livre.NombrePages} pages");

        // consigne 7
        // ça compile car autre est un Media, et un Media ça POURRAIT être un Film
        // mais au lancement, l'objet dedans c'est un Livre => InvalidCastException
        // le programme plante
        //Film faux = (Film)autre;

        // consigne 8
        // Fruit fruit = pomme => une pomme est TOUJOURS un fruit => aucun risque
        // Film film = media => un média c'est PAS toujours un film (ça peut être un livre)
        // donc le compilateur veut qu'on le dise clairement avec (Film)
        // et si on se trompe, c'est au lancement qu'on le voit (le crash)
        // => dans l'exo 04 on verra comment tester le type AVANT de caster (is)
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Media
    {
        public string Titre { get; set; }
    }

    // consigne 2
    internal class Film : Media
    {
        public int Duree { get; set; }
    }

    internal class Livre : Media
    {
        public int NombrePages { get; set; }
    }
}
