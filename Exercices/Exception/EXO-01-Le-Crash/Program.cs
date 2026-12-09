// ===================================================================================
//  EXO 01 — Le crash : c'est quoi une exception ?
//  Exercices · Les exceptions
// ===================================================================================
//
//  🎯 OBJECTIF
//     Faire planter ton programme exprès, une fois, pour voir ce qu'est une exception :
//     une erreur qui arrive PENDANT que le programme tourne, et qui l'arrête net.
//
//  📖 OÙ REGARDER
//     Démo : Demo09.Exception/Steps/01.LeCrash.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée un tableau   string[] fruits = ["pomme", "poire", "kiwi"];
//     2. Affiche   fruits[0]   puis   fruits[3]
//     3. Lance avec F5 : le programme plante. Visual Studio s'arrête sur la ligne
//        et t'affiche le NOM de l'exception. Note ce nom en commentaire,
//        puis arrête le programme (Maj+F5).
//     4. Question en commentaire : pourquoi la case 3 existe pas ?
//     5. Question en commentaire : avant de lancer, tout était vert, aucune erreur.
//        Pourquoi le compilateur a rien vu ?
//     6. Mets la ligne   fruits[3]   en commentaire (Ctrl+K puis Ctrl+C)
//        et ajoute à la fin :   Le programme continue
//
//  🖥️ QUAND TU LANCES (après la consigne 6), TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 01 - Le crash
//     │ pomme
//     │ Le programme continue
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Le compilateur relit ton code AVANT de le lancer (comme un prof qui relit une copie).
//     Une exception, elle, arrive pendant que ça tourne (comme une panne sur l'autoroute).
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exception01;

Console.WriteLine("EXO 01 - Le crash");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

