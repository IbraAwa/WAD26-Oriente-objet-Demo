// ===================================================================================
//  EXO 08 — Le parent attrape les enfants
//  Exercices · Les exceptions
// ===================================================================================
//
//  🎯 OBJECTIF
//     Les exceptions sont des classes, et elles héritent les unes des autres.
//     Un seul   catch (ArgumentException)   va attraper trois exceptions différentes.
//
//  📖 OÙ REGARDER
//     Démo : Demo09.Exception/Steps/06.LaFamilleDesExceptions.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Tout en bas de Program.cs (comme   Continuer()   dans le Program.cs des démos),
//        écris une méthode   static void Tester(string pseudo, int age)   avec dedans un   try   :
//           ArgumentException.ThrowIfNullOrWhiteSpace(pseudo);
//           ArgumentOutOfRangeException.ThrowIfLessThan(age, 0);
//           puis affiche   Neo 25 ans => ok
//     2. UN SEUL catch :   catch (ArgumentException ex)
//        qui affiche le vrai type de l'exception :   ex.GetType().Name   suivi de   attrapée
//     3. Sous la ligne ↓↓↓, appelle :
//           Tester(null, 25);
//           Tester("", 25);
//           Tester("Neo", -5);
//           Tester("Neo", 25);
//     4. Question en commentaire : trois exceptions différentes, un seul catch... pourquoi ça marche ?
//     5. Question en commentaire : qui est le parent de   ArgumentException   ?
//        Et le parent de toutes les exceptions ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 08 - Le parent attrape les enfants
//     │ ArgumentNullException attrapée
//     │ ArgumentException attrapée
//     │ ArgumentOutOfRangeException attrapée
//     │ Neo 25 ans => ok
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Pense au polymorphisme : un   Teacher   peut être rangé dans une variable   Person .
//     Clic droit sur   ArgumentNullException   > Atteindre la définition (F12) pour voir son parent.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exception08;

Console.WriteLine("EXO 08 - Le parent attrape les enfants");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

