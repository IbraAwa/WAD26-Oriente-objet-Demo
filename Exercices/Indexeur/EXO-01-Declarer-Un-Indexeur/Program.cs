// ===================================================================================
//  EXO 01 — Déclarer un indexeur (lecture seule)
//  Exercices · Indexeur
// ===================================================================================
//
//  🎯 OBJECTIF
//     Utiliser un objet comme un tableau :   playlist[0]   alors que la liste est private.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Indexeurs »
//     Démo : Demo03.Indexeur/Steps/01.LesCrochets.cs et Models/Garage.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Playlist   avec une liste private de chansons :
//           private List<string> _chansons = new List<string>();
//     2. Ajoute une méthode public   Ajouter(string chanson)   qui ajoute la chanson dans la liste.
//     3. Crée   playlist   et ajoute   Bohemian Rhapsody,   Imagine   et   Thriller.
//     4. Essaie   Console.WriteLine(playlist._chansons[0]);
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire.
//     5. Dans Playlist, ajoute un indexeur   this[int position]   avec SEULEMENT un get.
//     6. Affiche   playlist[0]   et   playlist[2].
//     7. Essaie   playlist[0] = "Billie Jean";   : note le code de l'erreur en commentaire,
//        puis mets la ligne en commentaire. Pourquoi ça ne marche pas ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 01 - Déclarer un indexeur (lecture seule)
//     │ Chanson 0 : Bohemian Rhapsody
//     │ Chanson 2 : Thriller
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Un indexeur c'est une propriété qui reçoit un paramètre.
//     Pas de nom : à la place le mot-clé   this, et le paramètre entre crochets :
//        public string this[int position]
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Indexeur01;

Console.WriteLine("EXO 01 - Déclarer un indexeur (lecture seule)");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

