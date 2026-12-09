// ===================================================================================
//  EXO 02 — Implémenter une interface : signer le contrat
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Faire signer le contrat à une classe :   internal class Reveil : ISonner
//     Une fois signé, la classe est OBLIGÉE d'écrire tout ce qu'il y a dans l'interface.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Models/Pigeon.cs et Steps/03.ImplementerUneInterface.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   ISonner   avec la méthode   void Sonner();
//     2. Crée une classe   Reveil   qui implémente ISonner :   internal class Reveil : ISonner
//        N'écris RIEN dans la classe. Note le code de l'erreur en commentaire.
//     3. Clique sur   ISonner   souligné en rouge, fais   Ctrl + .   puis « Implémenter l'interface ».
//        Question en commentaire : qu'est-ce que Visual Studio a écrit pour toi ?
//     4. Remplace le   throw new NotImplementedException();   par un affichage :
//        Le réveil sonne : DRIIIING !
//     5. Dans Program.cs, crée un   reveil   et appelle   Sonner()
//     6. Question en commentaire : avec une classe parent on dit « hériter ».
//        Avec une interface, on dit quoi ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 02 - Implémenter une interface
//     │ Le réveil sonne : DRIIIING !
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Dans la classe, la méthode doit être   public   :   public void Sonner() { ... }
//     Le   :   c'est le même que pour l'héritage, mais pour une interface ça se lit « sait faire ».
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface02;

Console.WriteLine("EXO 02 - Implémenter une interface");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

