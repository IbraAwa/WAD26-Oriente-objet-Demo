// ===================================================================================
//  EXO 02 — Un indexeur avec get ET set
//  Exercices · Indexeur
// ===================================================================================
//
//  🎯 OBJECTIF
//     Lire ET remplacer un objet rangé dans une autre classe avec les crochets [ ].
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Indexeurs »
//     Démo : Demo03.Indexeur/Steps/02.DeclarerUnIndexeur.cs et Models/Garage.cs
//     Exo 01 : l'indexeur en lecture seule
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Livre   avec   Titre   (string) et   Auteur   (string).
//     2. Crée une classe   Etagere   avec une liste private de Livre et une méthode   Ajouter(Livre livre).
//     3. Dans Etagere, ajoute un indexeur   this[int position]   avec un get ET un set.
//     4. Crée   etagere   et ajoute 2 livres :
//           Le Petit Prince   de   Saint-Exupéry
//           Harry Potter   de   J.K. Rowling
//        Affiche les deux livres en utilisant   etagere[0]   et   etagere[1].
//     5. Remplace   etagere[1]   par   Les Misérables   de   Victor Hugo, puis affiche la place 1.
//     6. Essaie d'afficher   etagere[5].Titre   : note le NOM de l'exception en commentaire,
//        puis mets la ligne en commentaire. Pourquoi ça plante ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 02 - Un indexeur avec get ET set
//     │ Place 0 : Le Petit Prince de Saint-Exupéry
//     │ Place 1 : Harry Potter de J.K. Rowling
//     │ Après le remplacement
//     │ Place 1 : Les Misérables de Victor Hugo
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Dans le set,   value   c'est le livre qu'on essaie de mettre.
//     etagere[0]   te renvoie un Livre : tu peux faire directement   etagere[0].Titre
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Indexeur02;

Console.WriteLine("EXO 02 - Un indexeur avec get ET set");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

