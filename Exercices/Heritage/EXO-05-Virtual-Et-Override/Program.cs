// ===================================================================================
//  EXO 05 — Redéfinir une méthode : virtual et override
//  Exercices · L'héritage
// ===================================================================================
//
//  🎯 OBJECTIF
//     Le parent autorise avec   virtual,   l'enfant redéfinit avec   override.
//     Et un enfant qui ne redéfinit pas garde la version du parent.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « L'héritage » > « Redéfinition de méthodes »
//     Démo : Demo05.Heritage/Steps/04.RedefinirUneMethode.cs, Models/Animal.cs et Models/Chat.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Instrument   avec   Nom   (string)
//        et une méthode   Jouer()   (SANS virtual pour l'instant) qui affiche   La flûte fait un son
//     2. Crée une classe   Guitare   qui hérite d'Instrument
//        avec   public override void Jouer()   qui affiche   La guitare fait gling gling
//        Note le code de l'erreur en commentaire. Pourquoi ?
//     3. Dans Instrument, ajoute   virtual   devant Jouer(). L'erreur a disparu ?
//     4. Crée une classe   Batterie   qui hérite d'Instrument et redéfinit Jouer() :   La batterie fait boum boum
//     5. Crée une classe   Flute   qui hérite d'Instrument, mais SANS redéfinir Jouer().
//     6. Crée une guitare, une batterie et une flûte (avec leur Nom) et appelle   Jouer()   sur les trois.
//     7. Question en commentaire : virtual c'est obligatoire dans un parent ? La Flute devait-elle redéfinir Jouer() ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 05 - Redéfinir une méthode : virtual et override
//     │ La guitare fait gling gling
//     │ La batterie fait boum boum
//     │ La flûte fait un son
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     virtual  (dans le parent) => « j'autorise mes enfants à changer cette méthode »
//     override (dans l'enfant)  => « je la change »
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Heritage05;

Console.WriteLine("EXO 05 - Redéfinir une méthode : virtual et override");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

