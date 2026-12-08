// ===================================================================================
//  EXO 01 — Une classe abstraite : abstract class
//  Exercices · Les classes abstraites
// ===================================================================================
//
//  🎯 OBJECTIF
//     Mettre   abstract   devant une classe => on ne peut plus faire   new   dessus.
//     Elle ne sert plus qu'à être héritée. Mais ses enfants, eux, on peut les créer.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les classes abstraites » > « Définition »
//     Démo : Demo07.Abstraction/Models/Form.cs et Program.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Meuble   avec   Nom   (string). Une classe normale, pour l'instant.
//     2. Crée une classe   Chaise   qui hérite de Meuble avec   NombrePieds   (int).
//     3. Écris   Meuble meuble = new Meuble { Nom = "Un meuble" };   Ça marche ?
//        Question en commentaire : « un meuble » tout court, tu saurais le dessiner ?
//     4. Ajoute   abstract   devant   class Meuble   :   internal abstract class Meuble
//        Regarde la ligne de la consigne 3 : note le code de l'erreur en commentaire,
//        puis mets la ligne en commentaire (Ctrl+K puis Ctrl+C).
//     5. Crée   chaise   (Chaise de cuisine, 4 pieds) et affiche son nom et son nombre de pieds.
//        Ça marche encore ? Pourquoi ?
//     6. Range la chaise dans une variable Meuble :   Meuble meuble2 = chaise;   et affiche son nom.
//     7. Question en commentaire : on n'a plus le droit de faire   new Meuble(),
//        mais on a encore le droit d'avoir une VARIABLE de type Meuble. Pourquoi ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 01 - Une classe abstraite : abstract class
//     │ Chaise de cuisine avec 4 pieds
//     │ Dans une variable Meuble : Chaise de cuisine
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     abstract => « trop vague pour exister tout seul ». On va jamais acheter « un meuble »,
//     on achète une chaise, une table, une armoire... Meuble c'est juste le tronc commun.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Abstraction01;

Console.WriteLine("EXO 01 - Une classe abstraite : abstract class");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

