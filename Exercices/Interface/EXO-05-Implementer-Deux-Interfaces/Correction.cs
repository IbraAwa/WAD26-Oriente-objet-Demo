// ===================================================================================
//  CORRECTION — EXO 05 — Implémenter deux interfaces : la virgule
// ===================================================================================

namespace Interface05;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        Smartphone smartphone = new Smartphone();
        TelephoneFixe telephoneFixe = new TelephoneFixe();

        smartphone.Appeler();
        smartphone.PrendrePhoto();

        telephoneFixe.Appeler();

        // erreur CS1061 => TelephoneFixe ne contient pas de définition pour PrendrePhoto
        // normal, il a pas signé IPhotographier
        //telephoneFixe.PrendrePhoto();

        // consigne 6
        // avec une grosse interface ITelephone
        // le téléphone fixe serait OBLIGÉ d'écrire PrendrePhoto()... alors qu'il a pas d'appareil photo
        // petites interfaces => chacun signe seulement ce qu'il sait faire
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal interface IAppeler
    {
        void Appeler();
    }

    // consigne 2
    internal interface IPhotographier
    {
        void PrendrePhoto();
    }

    // consigne 3
    // 2 contrats => séparés par une virgule
    internal class Smartphone : IAppeler, IPhotographier
    {
        // contrat IAppeler
        public void Appeler()
        {
            Console.WriteLine("Le smartphone appelle maman");
        }

        // contrat IPhotographier
        public void PrendrePhoto()
        {
            Console.WriteLine("Clic ! Le smartphone prend une photo");
        }
    }

    // consigne 4
    internal class TelephoneFixe : IAppeler
    {
        public void Appeler()
        {
            Console.WriteLine("Le téléphone fixe appelle mamie");
        }
    }
}
