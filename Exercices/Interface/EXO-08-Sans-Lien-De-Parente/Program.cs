// ===================================================================================
//  EXO 08 — Sans lien de parenté : l'interface s'en fiche de la famille
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Des classes qui n'ont RIEN à voir entre elles peuvent signer le même contrat.
//     Une avec un parent, d'autres sans parent du tout : l'interface regarde juste ce que tu sais faire.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Models/Avion.cs (   Avion : IVolant   , sans parent)
//            et Steps/05.SansLienDeParente.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   IFlotter   avec la méthode   void Flotter();
//     2. Crée une classe   Animal   avec   Nom   (string).
//     3. Crée une classe   Canard   qui hérite d'Animal ET implémente IFlotter
//           Flotter()   =>   Le canard flotte sur la mare   (avec le Nom)
//     4. Crée une classe   Bateau    qui implémente SEULEMENT IFlotter (pas de parent)
//           Flotter()   =>   Le bateau flotte sur la mer
//     5. Crée une classe   Bouchon   qui implémente SEULEMENT IFlotter (pas de parent)
//           Flotter()   =>   Le bouchon flotte dans la bassine
//     6. Crée un canard (Nom = "Le canard"), un bateau et un bouchon, et fais-les flotter.
//     7. Question en commentaire : on aurait pu faire   Bateau : Animal   pour le regrouper avec le canard ?
//        C# dit quoi ? Et toi, tu en penses quoi ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 08 - Sans lien de parenté
//     │ Le canard flotte sur la mare
//     │ Le bateau flotte sur la mer
//     │ Le bouchon flotte dans la bassine
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     internal class Bateau : IFlotter   => une classe peut implémenter une interface sans avoir de parent.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface08;

Console.WriteLine("EXO 08 - Sans lien de parenté");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

