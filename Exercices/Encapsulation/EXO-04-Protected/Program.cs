// ===================================================================================
//  EXO 04 — protected : la classe et ses enfants
//  Exercices · Encapsulation
// ===================================================================================
//
//  🎯 OBJECTIF
//     Voir que protected bloque l'extérieur, mais laisse passer les enfants de la classe.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Encapsulation »
//     Démo : Demo01.Encapsulation/Steps/04.Protected.cs, Models/VoitureProtected.cs et Models/Taxi.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Animal   avec une propriété protected   Nom   (string)
//        et une méthode public   Presenter()   qui affiche   Je m'appelle Rex   (avec le nom).
//     2. Ici dans Program.cs, essaie   Animal animalErreur = new Animal { Nom = "Rex" };
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire.
//     3. Crée une classe   Chien   qui hérite d'Animal :   public class Chien : Animal
//        (comme Taxi dans la démo).
//     4. Dans Chien, ajoute une méthode public   Baptiser(string nom)   qui change le Nom.
//        Est-ce que ça marche ? Pourquoi ? Réponds en commentaire.
//     5. Dans Chien, ajoute une méthode public   Aboyer()   qui affiche   Rex fait wouf !
//     6. Crée   chien, baptise-le   Rex, puis appelle   Presenter()   et   Aboyer().
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 04 - protected : la classe et ses enfants
//     │ Je m'appelle Rex
//     │ Rex fait wouf !
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Chien récupère tout ce qu'a Animal, même la méthode Presenter().
//     On verra l'héritage plus en détail plus tard.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Encap04;

Console.WriteLine("EXO 04 - protected : la classe et ses enfants");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

