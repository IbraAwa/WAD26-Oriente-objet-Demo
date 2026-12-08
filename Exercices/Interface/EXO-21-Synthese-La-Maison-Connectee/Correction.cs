// ===================================================================================
//  CORRECTION — EXO 21 — Synthèse : la maison connectée
// ===================================================================================

namespace Interface21;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        Maison maison = new Maison();

        maison.AjouterAppareil(new Lampe { Nom = "La lampe du salon" });
        maison.AjouterAppareil(new Chauffage { Nom = "Le chauffage" });
        maison.AjouterAppareil(new Enceinte { Nom = "L'enceinte" });

        // consigne 6
        maison.AjouterAppareil(new Ventilateur { Nom = "Le ventilateur" });

        // consigne 5
        maison.ToutAllumer();
        maison.ToutRegler(5);

        // consigne 7
        // zéro ! Maison connait seulement IAllumable et IReglable
        // le ventilateur signe les contrats => il marche direct
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal interface IAllumable
    {
        string Nom { get; set; }

        void Allumer();
    }

    // consigne 2
    internal interface IReglable
    {
        void Regler(int niveau);
    }

    // consigne 3
    internal class Lampe : IAllumable
    {
        public string Nom { get; set; }

        public void Allumer()
        {
            Console.WriteLine($"{Nom} s'allume");
        }
    }

    internal class Chauffage : IAllumable, IReglable
    {
        public string Nom { get; set; }

        public void Allumer()
        {
            Console.WriteLine($"{Nom} s'allume");
        }

        public void Regler(int niveau)
        {
            Console.WriteLine($"{Nom} : niveau {niveau}");
        }
    }

    internal class Enceinte : IAllumable, IReglable
    {
        public string Nom { get; set; }

        public void Allumer()
        {
            Console.WriteLine($"{Nom} s'allume");
        }

        public void Regler(int niveau)
        {
            Console.WriteLine($"{Nom} : niveau {niveau}");
        }
    }

    // consigne 6
    internal class Ventilateur : IAllumable, IReglable
    {
        public string Nom { get; set; }

        public void Allumer()
        {
            Console.WriteLine($"{Nom} s'allume");
        }

        public void Regler(int niveau)
        {
            Console.WriteLine($"{Nom} : niveau {niveau}");
        }
    }

    // consigne 4
    internal class Maison
    {
        // la maison connait QUE des IAllumable
        private List<IAllumable> _appareils = new List<IAllumable>();

        // interface en paramètre => n'importe quel appareil qui s'allume
        public void AjouterAppareil(IAllumable appareil)
        {
            _appareils.Add(appareil);
        }

        public void ToutAllumer()
        {
            Console.WriteLine("On allume tout :");

            foreach (IAllumable appareil in _appareils)
            {
                appareil.Allumer();
            }
        }

        public void ToutRegler(int niveau)
        {
            Console.WriteLine($"On règle tout sur {niveau} :");

            foreach (IAllumable appareil in _appareils)
            {
                // seulement ceux qui ont signé IReglable
                if (appareil is IReglable reglable)
                {
                    reglable.Regler(niveau);
                }
            }
        }
    }
}
