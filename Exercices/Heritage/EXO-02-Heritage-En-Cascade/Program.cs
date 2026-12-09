// ===================================================================================
//  EXO 02 — Héritage en cascade (et un seul parent)
//  Exercices · L'héritage
// ===================================================================================
//
//  🎯 OBJECTIF
//     Faire une chaîne grand-parent > parent > enfant, voir que les MÉTHODES aussi
//     sont héritées, et qu'une classe ne peut avoir qu'UN seul parent.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « L'héritage » > « Héritage simple »
//     Démo : Demo05.Heritage/Steps/02.HeritageEnCascade.cs, Models/Chat.cs et Models/FelixCastus.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Animal   avec   Nom   (string)
//        et une méthode   Manger()   qui affiche   Rex mange   (avec le nom).
//     2. Crée une classe   Mammifere   qui hérite d'Animal, avec   NombrePattes   (int)
//        et une méthode   Marcher()   qui affiche   Rex marche sur 4 pattes
//     3. Crée une classe   Chien   qui hérite de Mammifere, avec   Race   (string)
//        et une méthode   Aboyer()   qui affiche   Rex le Berger allemand fait wouf !
//     4. Crée   chien   (Rex, 4 pattes, Berger allemand) et appelle   Manger(),   Marcher()   et   Aboyer().
//     5. Question en commentaire : Manger() est écrite dans Animal, pas dans Chien. Pourquoi ça marche ?
//     6. Crée une classe   Chat   et essaie de la faire hériter de DEUX classes :   internal class Chat : Mammifere, Animal
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 02 - Héritage en cascade (et un seul parent)
//     │ Rex mange
//     │ Rex marche sur 4 pattes
//     │ Rex le Berger allemand fait wouf !
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Chien : Mammifere   et   Mammifere : Animal   => un chien est un mammifère, et un mammifère est un animal.
//     Dans Marcher() et Aboyer() tu peux utiliser   Nom   directement : il vient d'Animal.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Heritage02;

Console.WriteLine("EXO 02 - Héritage en cascade (et un seul parent)");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

