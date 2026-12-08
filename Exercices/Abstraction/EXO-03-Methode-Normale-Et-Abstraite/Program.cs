// ===================================================================================
//  EXO 03 — Une méthode normale qui appelle une méthode abstraite
//  Exercices · Les classes abstraites
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une classe abstraite peut AUSSI avoir du code normal.
//     Ici, une méthode normale   Servir()   (écrite une seule fois dans le parent)
//     appelle la méthode abstraite   Preparer()   (écrite par chaque enfant).
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les classes abstraites » > « Le mot-clé abstract »
//        (le ToString() de Forme qui utilise Aire())
//     Démo : Demo07.Abstraction/Models/Form.cs (   Color   est une propriété normale) et Program.cs (la liste + foreach)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe abstraite   Plat   avec   Nom   (string)
//        et une méthode abstraite   Preparer()   (rien dedans, juste le ;)
//     2. Dans Plat, ajoute une méthode NORMALE (ni abstract, ni virtual)   Servir()   qui :
//           affiche   Commande : Margherita   (le nom du plat)
//           appelle   Preparer();
//           affiche   Bon appétit !
//     3. Crée trois enfants de Plat avec leur override de Preparer() :
//           Pizza    =>   On met la pizza au four
//           Soupe    =>   On fait chauffer la soupe
//           Salade   =>   On mélange la salade
//     4. Crée une   List<Plat> menu   avec une Pizza (Margherita), une Soupe (Soupe aux tomates)
//        et une Salade (Salade César).
//     5. Fais un foreach : appelle   Servir()   sur chaque plat, puis saute une ligne.
//     6. Question en commentaire : Servir() est écrite UNE seule fois, dans Plat.
//        Comment elle sait quelle préparation faire ?
//     7. Question en commentaire : alors, une classe abstraite c'est QUE des méthodes abstraites ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 03 - Une méthode normale qui appelle une méthode abstraite
//     │ Commande : Margherita
//     │ On met la pizza au four
//     │ Bon appétit !
//     │
//     │ Commande : Soupe aux tomates
//     │ On fait chauffer la soupe
//     │ Bon appétit !
//     │
//     │ Commande : Salade César
//     │ On mélange la salade
//     │ Bon appétit !
//     │
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Dans Servir(), tu as le droit d'appeler Preparer() même si elle n'a pas de code dans Plat :
//     au moment où Servir() tourne, l'objet c'est forcément une Pizza, une Soupe ou une Salade
//     (on peut pas faire new Plat(), souviens-toi de l'exo 01).
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Abstraction03;

Console.WriteLine("EXO 03 - Une méthode normale qui appelle une méthode abstraite");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

