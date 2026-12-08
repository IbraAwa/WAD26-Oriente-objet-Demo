// ===================================================================================
//  EXO 16 — Une propriété de type interface : le robot A UN outil
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Le type d'une propriété peut être une interface :   public IOutil Outil { get; set; }
//     Le robot s'en fiche de QUEL outil il a, tant que l'outil respecte le contrat.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Models/Voiture.cs (   public IMoteur Moteur { get; set; }   )
//            et Steps/10.ProprieteDeTypeInterface.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   IOutil   avec la méthode   void Utiliser();
//     2. Crée deux classes qui implémentent IOutil :
//           Marteau     =>   BANG BANG avec le marteau
//           Tournevis   =>   ça tourne avec le tournevis
//     3. Crée une classe   Robot   avec :
//           Nom     (string)
//           Outil   (de type   IOutil   !)
//           une méthode   Travailler()   qui affiche   Bob travaille :   (sans retour à la ligne)
//           puis appelle   Utiliser()   sur son outil
//     4. Crée   bob   (avec un Marteau) et   max   (avec un Tournevis) :
//           new Robot { Nom = "Bob", Outil = new Marteau() }
//        Fais travailler les deux.
//     5. Ajoute une classe   Perceuse   =>   VRRRR avec la perceuse
//        Crée un 3e robot   zoe   avec une perceuse et fais-le travailler.
//     6. Question en commentaire : pour la perceuse, tu as dû modifier la classe Robot ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 16 - Une propriété de type interface
//     │ Bob travaille : BANG BANG avec le marteau
//     │ Max travaille : ça tourne avec le tournevis
//     │ Zoé travaille : VRRRR avec la perceuse
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Console.Write(...)   écrit SANS aller à la ligne. Comme ça, l'outil écrit la suite sur la même ligne.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface16;

Console.WriteLine("EXO 16 - Une propriété de type interface");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

