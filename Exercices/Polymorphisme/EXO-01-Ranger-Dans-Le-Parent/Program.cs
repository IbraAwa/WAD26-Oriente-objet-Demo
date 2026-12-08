// ===================================================================================
//  EXO 01 — Ranger un enfant dans une variable du parent (cast implicite)
//  Exercices · Le polymorphisme
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une pomme EST UN fruit => on peut la ranger dans une variable   Fruit.
//     Mais avec une variable Fruit, on ne voit plus que ce qu'a un Fruit.
//     L'objet, lui, reste une pomme.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Le polymorphisme » > « Introduction »
//        et « Casting implicite et explicite »
//     Démo : Demo06.Polymorphisme/Program.cs (le début :   Person p1 = new Teacher();)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Fruit   avec   Nom   (string) et   Couleur   (string).
//     2. Crée une classe   Pomme   qui hérite de Fruit, avec UNE propriété en plus :   Variete   (string).
//     3. Crée   Pomme pomme = new Pomme { ... }   (Pomme, rouge, Jonagold)
//        et affiche ses 3 propriétés.
//     4. Range la MÊME pomme dans une variable Fruit :   Fruit fruit = pomme;
//        Affiche   fruit.Nom   et   fruit.Couleur.
//     5. Essaie d'afficher   fruit.Variete.
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire (Ctrl+K puis Ctrl+C).
//     6. Affiche le vrai type de l'objet qui est dans   fruit   avec   fruit.GetType().Name
//     7. Question en commentaire : la variable est un Fruit... mais l'objet dedans, c'est quoi ?
//        La variété a disparu ou on ne la voit juste plus ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 01 - Ranger un enfant dans une variable du parent
//     │ Dans une variable Pomme : Pomme rouge, variété Jonagold
//     │ Dans une variable Fruit : Pomme rouge
//     │ Le vrai type de l'objet : Pomme
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Pas besoin de parenthèses ni de rien pour   Fruit fruit = pomme;
//     C# le fait tout seul => c'est un cast IMPLICITE.
//     La variable c'est comme des lunettes : avec les lunettes Fruit, tu vois que ce qu'a un fruit.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Polymorphisme01;

Console.WriteLine("EXO 01 - Ranger un enfant dans une variable du parent");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

