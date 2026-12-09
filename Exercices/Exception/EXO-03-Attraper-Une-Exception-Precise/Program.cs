// ===================================================================================
//  EXO 03 — Attraper une exception précise : FormatException
//  Exercices · Les exceptions
// ===================================================================================
//
//  🎯 OBJECTIF
//     Au lieu d'attraper   Exception   (tout), attraper UNE exception précise.
//     Ici : celle que   int.Parse   lance quand le texte est pas un nombre.
//
//  📖 OÙ REGARDER
//     Démo : Demo09.Exception/Steps/03.PlusieursCatch.cs (le 2ème cas avec "douze")
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une variable   string saisie = "douze";
//     2. Dans un   try   : convertis la saisie avec   int.Parse(saisie)   dans un   int nombre
//        puis affiche   Tu as tapé le nombre 12   (avec la variable nombre)
//     3. Ajoute un   catch (FormatException ex)   qui affiche   douze n'est pas un nombre
//        (avec la variable saisie, pas écrit en dur)
//     4. Lance. Puis change la saisie en   "12"   et relance. Puis remets   "douze" .
//     5. Question en commentaire : pourquoi   catch (FormatException)   plutôt que   catch (Exception)   ?
//
//  🖥️ QUAND TU LANCES (avec "douze"), TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 03 - Attraper une exception précise
//     │ douze n'est pas un nombre
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Pour trouver le nom de l'exception : enlève le try catch, lance, et lis ce que
//     Visual Studio t'affiche (comme à l'exo 01).
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exception03;

Console.WriteLine("EXO 03 - Attraper une exception précise");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

