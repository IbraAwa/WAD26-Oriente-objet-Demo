// ===================================================================================
//  CORRECTION — EXO 05 — Tester et caster en une fois : is avec une variable
// ===================================================================================

namespace Polymorphisme05;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        List<Message> boite = [
            new Sms { Auteur = "Alice", Numero = "0470 12 34 56" },
            new Email { Auteur = "Bob", Adresse = "bob@mail.be" },
            new Sms { Auteur = "Chloé", Numero = "0499 11 22 33" }
        ];

        // consigne 7
        // une liste qui accepte QUE des Sms
        List<Sms> lesSms = [];

        // consigne 4
        foreach (Message message in boite)
        {
            Console.WriteLine($"Message de {message.Auteur}");

            // consigne 5
            // is Sms sms => si c'est un Sms, on crée direct la variable sms (déjà castée)
            if (message is Sms sms)
            {
                Console.WriteLine($"   -> SMS du {sms.Numero}");

                // consigne 7
                // sms est de type Sms => on peut l'ajouter dans lesSms
                // avec message (de type Message) ça marcherait pas
                lesSms.Add(sms);
            }

            // consigne 6
            if (message is Email email)
            {
                Console.WriteLine($"   -> Email à {email.Adresse}");
            }
        }

        // consigne 7
        Console.WriteLine($"Nombre de SMS : {lesSms.Count}");

        // consigne 8
        // dans l'exo 04 on faisait 2 étapes :
        //    if (jouet is Robot)            => je teste
        //    Robot robot = (Robot)jouet;    => je caste
        // ici is Sms sms fait les deux en une fois
        // => plus court, et impossible d'oublier le test avant le cast
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Message
    {
        public string Auteur { get; set; }
    }

    // consigne 2
    internal class Sms : Message
    {
        public string Numero { get; set; }
    }

    internal class Email : Message
    {
        public string Adresse { get; set; }
    }
}
