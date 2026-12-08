// ===================================================================================
//  CORRECTION — EXO 02 — Implémenter une interface : signer le contrat
// ===================================================================================

namespace Interface02;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        Reveil reveil = new Reveil();

        reveil.Sonner();

        // consigne 6
        // classe parent => on HÉRITE
        // interface => on IMPLÉMENTE (on signe le contrat)
        // un réveil SAIT sonner
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal interface ISonner
    {
        void Sonner();
    }

    // consigne 2
    // classe vide => erreur CS0535 : Reveil n'implémente pas ISonner.Sonner()
    // on a signé le contrat => obligé d'écrire Sonner()
    internal class Reveil : ISonner
    {
        // consigne 3
        // Visual Studio écrit la méthode avec   throw new NotImplementedException();
        // il fait juste le squelette => à nous d'écrire le vrai code

        // consigne 4
        public void Sonner()
        {
            Console.WriteLine("Le réveil sonne : DRIIIING !");
        }
    }
}
