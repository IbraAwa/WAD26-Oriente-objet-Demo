// ===================================================================================
//  EXO 04 — Le try dans la boucle : une erreur n'arrête pas tout
//  Exercices · Les exceptions
// ===================================================================================
//
//  🎯 OBJECTIF
//     Voir que l'ENDROIT du try compte. Dans la boucle : une erreur => on passe au suivant.
//     Autour de la boucle : une erreur => on sort de la boucle, les suivants sont jamais traités.
//
//  📖 OÙ REGARDER
//     Démo : Demo09.Exception/Steps/09.LeProgramOrchestre.cs (le commentaire « le try est DANS le while »)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée un tableau   string[] saisies = ["12", "douze", "7"];
//     2. Fais un   foreach   sur les saisies. DANS le foreach, un   try   :
//           convertis avec   int.Parse   et affiche   Nombre : 12
//     3. Ajoute un   catch (FormatException ex)   qui affiche   douze n'est pas un nombre
//     4. Après le foreach, affiche   Fin
//     5. Expérience : déplace le try catch AUTOUR du foreach (au lieu de dedans) et relance.
//        Note en commentaire ce qui change. Puis remets le try DANS le foreach.
//     6. Question en commentaire : pourquoi c'est mieux de mettre le try dans la boucle ici ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 04 - Le try dans la boucle
//     │ Nombre : 12
//     │ douze n'est pas un nombre
//     │ Nombre : 7
//     │ Fin
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Quand une exception arrive, on saute au catch... et après le catch, on continue
//     ce qu'il y a APRÈS le try catch. Regarde bien ce qu'il y a après dans les deux cas.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exception04;

Console.WriteLine("EXO 04 - Le try dans la boucle");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

