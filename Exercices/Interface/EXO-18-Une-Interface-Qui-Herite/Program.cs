// ===================================================================================
//  EXO 18 — Une interface qui hérite d'une autre : un contrat qui en reprend un autre
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une interface peut hériter d'une autre :   internal interface IAppareilConnecte : IAppareil
//     Celui qui signe IAppareilConnecte doit écrire TOUT : ce qu'il y a dans IAppareilConnecte ET dans IAppareil.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Interfaces/IRapace.cs (   IRapace : IVolant   ), Models/Aigle.cs
//            et Steps/11.InterfaceQuiHerite.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   IAppareil   avec la méthode   void Allumer();
//     2. Crée une interface   IAppareilConnecte   qui hérite de IAppareil, avec la méthode   void SeConnecter();
//     3. Crée une classe   GrillePain   qui implémente IAppareil
//           Allumer()   =>   Le grille-pain s'allume
//     4. Crée une classe   TeleConnectee   qui implémente IAppareilConnecte.
//        Écris SEULEMENT   SeConnecter()   =>   La télé connectée se connecte au wifi
//        Note le code de l'erreur en commentaire. Il manque quoi ?
//        Ajoute ce qui manque   =>   Allumer()   =>   La télé connectée s'allume
//     5. Crée une   List<IAppareil> appareils   avec un grille-pain et une télé connectée.
//        Question en commentaire : la télé a signé IAppareilConnecte, pas IAppareil... pourquoi elle rentre dans la liste ?
//     6. Fais un foreach : allume chaque appareil. Et si l'appareil   is IAppareilConnecte connecte   ,
//        affiche   "   -> "   puis appelle   SeConnecter()
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 18 - Une interface qui hérite d'une autre
//     │ Le grille-pain s'allume
//     │ La télé connectée s'allume
//     │    -> La télé connectée se connecte au wifi
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     IAppareilConnecte = tout le contrat de IAppareil + SeConnecter().
//     Un appareil connecté EST un appareil.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface18;

Console.WriteLine("EXO 18 - Une interface qui hérite d'une autre");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

