// ===================================================================================
//  EXO 01 — Le constructeur par défaut
//  Exercices · Les constructeurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Voir qu'une classe SANS constructeur écrit peut quand même faire   new .
//     C# donne en cachette un constructeur vide : le constructeur par défaut.
//
//  📖 OÙ REGARDER
//     Démo : Demo10.Constructeur/Models/PersonneSansConstructeur.cs et Steps/01.LeConstructeurParDefaut.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Lampe   avec   Couleur   (string) et   Puissance   (int).
//        N'écris AUCUN constructeur dedans.
//     2. Crée   lampe   avec les accolades : Couleur "Bleue", Puissance 60
//        et affiche   Lampe Bleue de 60 watts
//     3. Crée   lampe2   avec juste   new Lampe()   (sans accolades) et affiche-la de la même façon.
//     4. Question en commentaire : tu as écrit aucun constructeur. Alors pourquoi   new Lampe()   marche ?
//     5. Question en commentaire : pourquoi   lampe2   affiche une couleur vide et 0 watts ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 01 - Le constructeur par défaut
//     │ Lampe Bleue de 60 watts
//     │ Lampe  de 0 watts
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     new Lampe()   c'est un APPEL de méthode : les parenthèses le montrent bien.
//     Cette méthode, c'est le constructeur... que tu as pas écrit.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Constructeur01;

Console.WriteLine("EXO 01 - Le constructeur par défaut");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

