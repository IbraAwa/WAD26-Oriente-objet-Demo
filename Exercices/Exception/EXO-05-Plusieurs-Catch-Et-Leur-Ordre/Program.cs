// ===================================================================================
//  EXO 05 — Plusieurs catch et leur ordre
//  Exercices · Les exceptions
// ===================================================================================
//
//  🎯 OBJECTIF
//     Mettre plusieurs   catch   pour réagir différemment selon l'exception,
//     et comprendre pourquoi   catch (Exception)   doit toujours être le DERNIER.
//
//  📖 OÙ REGARDER
//     Démo : Demo09.Exception/Steps/03.PlusieursCatch.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée un tableau   string[] notes = ["15", "douze", "8"];
//     2. Fais un   for (int i = 0; i <= 3; i++)
//        (oui   <= 3   c'est fait exprès : la case 3 existe pas)
//     3. Dans le for, un   try   : convertis   notes[i]   avec   int.Parse   et affiche   Note : 15
//     4. Ajoute trois catch, DANS CET ORDRE :
//           catch (FormatException)            =>   Case 1 : pas un nombre
//           catch (IndexOutOfRangeException)   =>   Case 3 : n'existe pas
//           catch (Exception)                  =>   Erreur inconnue
//        (le numéro de case avec la variable i)
//     5. Provoque une erreur : remonte   catch (Exception)   tout en HAUT.
//        Note le code de l'erreur en commentaire, puis remets-le en bas.
//     6. Question en commentaire : pourquoi   catch (Exception)   doit toujours être le dernier ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 05 - Plusieurs catch et leur ordre
//     │ Note : 15
//     │ Case 1 : pas un nombre
//     │ Note : 8
//     │ Case 3 : n'existe pas
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     C# lit les catch de haut en bas et prend le PREMIER qui correspond.
//     Si tu te sers pas de   ex , tu peux écrire juste   catch (FormatException)   sans nom.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exception05;

Console.WriteLine("EXO 05 - Plusieurs catch et leur ordre");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

