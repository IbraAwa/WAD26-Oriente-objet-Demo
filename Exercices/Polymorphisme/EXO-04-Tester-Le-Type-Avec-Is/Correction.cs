// ===================================================================================
//  CORRECTION — EXO 04 — Tester le type avec is (avant de caster)
// ===================================================================================

namespace Polymorphisme04;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        List<Jouet> coffre = [
            new Peluche { Nom = "Nounours" },
            new Robot { Nom = "R2" },
            new Peluche { Nom = "Doudou" },
            new Robot { Nom = "Wall-E" }
        ];

        // consigne 8
        // un robot volant est un robot => il a aussi Allumer()
        coffre.Add(new RobotVolant { Nom = "Drone" });

        // consigne 5
        foreach (Jouet jouet in coffre)
        {
            Console.WriteLine($" - {jouet.Nom}");

            // consigne 6
            // erreur CS1061 => Jouet ne contient pas de définition pour Allumer
            // la variable est un Jouet, et un Jouet n'a pas Allumer() (une peluche ça s'allume pas)
            //jouet.Allumer();

            // consigne 7
            // is => est-ce que ce jouet est compatible avec Robot ?
            if (jouet is Robot)
            {
                // on sait que c'est un robot => le cast plantera pas
                Robot robot = (Robot)jouet;
                robot.Allumer();
            }

            // consigne 9
            // GetType() == typeof(Robot) => est-ce que le type EXACT de l'objet c'est Robot ?
            // le drone est un RobotVolant, pas exactement un Robot => false => il s'allume pas
            // is Robot => est-ce que c'est un Robot OU un enfant de Robot ? => true pour le drone
            // dans la plupart des cas c'est is qu'on veut
            //if (jouet.GetType() == typeof(Robot))
            //{
            //    Robot robot = (Robot)jouet;
            //    robot.Allumer();
            //}
        }
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Jouet
    {
        public string Nom { get; set; }
    }

    // consigne 2
    internal class Peluche : Jouet
    {
    }

    // consigne 3
    // seul le robot a Allumer()
    internal class Robot : Jouet
    {
        public void Allumer()
        {
            Console.WriteLine($"   -> {Nom} s'allume : bip bip");
        }
    }

    // consigne 8
    internal class RobotVolant : Robot
    {
    }
}
