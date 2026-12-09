// ===================================================================================
//  EXO 03 — Surcharger un indexeur : chercher par le titre
//  Exercices · Indexeur
// ===================================================================================
//
//  🎯 OBJECTIF
//     Avoir deux indexeurs dans la même classe : un par la place (int), un par le titre (string).
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Indexeurs »
//     Démo : Demo03.Indexeur/Steps/03.SurchargeIndexeur.cs et Models/Garage.cs
//     Exo 02 : tes classes Livre et Etagere
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Reprends tes classes   Livre   et   Etagere   de l'exo 02 (avec l'indexeur this[int position]).
//     2. Dans Etagere, ajoute un DEUXIÈME indexeur   this[string titre]   avec SEULEMENT un get :
//        il parcourt la liste avec un foreach et renvoie le livre qui a ce titre.
//        S'il ne le trouve pas, il renvoie   null.
//     3. Crée   etagere   et ajoute 3 livres :
//           Le Petit Prince   de   Saint-Exupéry
//           Harry Potter   de   J.K. Rowling
//           Les Misérables   de   Victor Hugo
//     4. Affiche le titre du livre à la place 0 avec   etagere[0].
//     5. Affiche l'auteur de Harry Potter avec   etagere["Harry Potter"].
//     6. Cherche   etagere["Astérix"]   : si le livre est   null, affiche   Livre introuvable : Astérix
//     7. Question en commentaire : comment C# sait quel indexeur appeler ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 03 - Surcharger un indexeur : chercher par le titre
//     │ Par la place : Le Petit Prince
//     │ Par le titre : Harry Potter a été écrit par J.K. Rowling
//     │ Livre introuvable : Astérix
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Deux indexeurs dans la même classe, c'est possible si le type entre crochets est différent.
//     Pour tester si on a rien trouvé :   if (livre is null)
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Indexeur03;

Console.WriteLine("EXO 03 - Surcharger un indexeur : chercher par le titre");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

