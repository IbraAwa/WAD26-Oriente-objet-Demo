// ===================================================================================
//  EXO 02 — Try catch : rattraper l'exception
//  Exercices · Les exceptions
// ===================================================================================
//
//  🎯 OBJECTIF
//     Mettre le code qui peut planter dans un   try   et rattraper l'exception dans un   catch .
//     Cette fois le programme plante plus : il affiche un message et il continue.
//
//  📖 OÙ REGARDER
//     Démo : Demo09.Exception/Steps/02.TryCatch.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Recrée le même tableau   string[] fruits = ["pomme", "poire", "kiwi"];
//     2. Dans un   try   :
//           affiche   fruits[0]
//           affiche   fruits[3]
//           affiche   Fin du try
//     3. Ajoute un   catch (Exception ex)   qui affiche   Oups :   suivi de   ex.Message
//     4. APRÈS le try catch, affiche   Le programme continue
//     5. Question en commentaire : pourquoi   Fin du try   ne s'affiche jamais ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 02 - Try catch
//     │ pomme
//     │ Oups : Index was outside the bounds of the array.
//     │ Le programme continue
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     ex   c'est l'exception rattrapée. ex.Message c'est son message (C# l'écrit en anglais).
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exception02;

Console.WriteLine("EXO 02 - Try catch");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

