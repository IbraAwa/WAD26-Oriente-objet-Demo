// ===================================================================================
//  EXO 02 — Retrouver l'enfant : le cast explicite
//  Exercices · Le polymorphisme
// ===================================================================================
//
//  🎯 OBJECTIF
//     Un film rangé dans une variable   Media,   on le récupère avec   (Film)media.
//     C'est un cast EXPLICITE : on promet au compilateur que c'est bien un Film.
//     Et si on ment... le programme plante.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Le polymorphisme » > « Casting implicite et explicite »
//     Démo : Demo06.Polymorphisme/Program.cs (le début :   Teacher t1 = (Teacher)p1;)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Media   avec   Titre   (string).
//     2. Crée une classe   Film   qui hérite de Media avec   Duree   (int, en minutes)
//        et une classe   Livre   qui hérite de Media avec   NombrePages   (int).
//     3. Crée   Media media = new Film { Titre = "Shrek", Duree = 90 };   et affiche son titre.
//     4. Essaie   Film film = media;   (sans parenthèses).
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire (Ctrl+K puis Ctrl+C).
//     5. Maintenant avec le cast :   Film film = (Film)media;
//        Affiche le titre ET la durée.
//     6. Crée   Media autre = new Livre { Titre = "Harry Potter", NombrePages = 300 };
//        Récupère le livre avec un cast   (Livre)   et affiche le titre et le nombre de pages.
//     7. Essaie   Film faux = (Film)autre;
//        Ça compile... lance le programme : il plante ! Note le NOM de l'exception en commentaire,
//        puis mets la ligne en commentaire (Ctrl+K puis Ctrl+C).
//     8. Question en commentaire : pourquoi le compilateur refuse   Film film = media;
//        alors qu'il accepte   Fruit fruit = pomme;   (exo 01) ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 02 - Retrouver l'enfant : le cast explicite
//     │ Titre : Shrek
//     │ Film : Shrek, 90 minutes
//     │ Livre : Harry Potter, 300 pages
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     enfant => parent : toujours sûr (un film EST TOUJOURS un média) => implicite
//     parent => enfant : pas sûr (un média c'est peut-être un livre) => il faut le dire : (Film)
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Polymorphisme02;

Console.WriteLine("EXO 02 - Retrouver l'enfant : le cast explicite");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

