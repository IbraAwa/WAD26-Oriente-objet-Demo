// ===================================================================================
//  EXO 04 — Plusieurs constructeurs
//  Exercices · Les constructeurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une classe peut avoir PLUSIEURS constructeurs : même nom, mais pas les mêmes paramètres.
//     C# choisit lequel appeler en regardant ce que tu donnes au   new .
//
//  📖 OÙ REGARDER
//     Démo : Demo10.Constructeur/Models/Personne.cs et Steps/03.PlusieursConstructeurs.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Pizza   avec   Nom   (string) et   Taille   (string).
//     2. Ajoute un constructeur   Pizza(string nom, string taille)   qui remplit les deux.
//     3. Ajoute un DEUXIÈME constructeur   Pizza(string nom)   qui remplit   Nom
//        et met   "Moyenne"   dans   Taille .
//     4. Ajoute une méthode   Afficher()   qui affiche   Pizza Margherita (Grande)
//     5. Crée   margherita   avec   new Pizza("Margherita", "Grande")
//        et   reine   avec   new Pizza("Reine") . Appelle   Afficher()   sur les deux.
//     6. Question en commentaire : comment C# sait quel constructeur appeler ?
//     7. Provoque une erreur : écris   Pizza vide = new Pizza();
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 04 - Plusieurs constructeurs
//     │ Pizza Margherita (Grande)
//     │ Pizza Reine (Moyenne)
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Deux constructeurs avec le même nombre et les mêmes types de paramètres => C# saurait pas choisir.
//     Ici : un avec 2 string, un avec 1 string => pas de doute possible.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Constructeur04;

Console.WriteLine("EXO 04 - Plusieurs constructeurs");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

