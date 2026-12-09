// ===================================================================================
//  EXO 02 — Créer son constructeur
//  Exercices · Les constructeurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Écrire son propre constructeur, voir qu'il est appelé PENDANT le   new ,
//     et que le constructeur vide par défaut disparaît dès qu'on écrit le nôtre.
//
//  📖 OÙ REGARDER
//     Démo : Demo10.Constructeur/Models/Personne.cs et Steps/02.CreerSonConstructeur.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Chien   avec une propriété   Nom   (string).
//     2. Ajoute un constructeur   Chien(string nom)   qui remplit   Nom
//        puis affiche   Un chien est né : Rex   (avec le nom).
//     3. Sous la ligne ↓↓↓ :
//           affiche   Avant le new
//           crée   rex   avec   new Chien("Rex")
//           affiche   Après le new
//     4. Crée   medor   avec la version courte :   Chien medor = new("Médor");
//     5. Provoque une erreur : écris   Chien vide = new Chien();
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire.
//     6. Question en commentaire : à l'exo 01,   new Lampe()   marchait. Pourquoi   new Chien()   marche plus ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 02 - Créer son constructeur
//     │ Avant le new
//     │ Un chien est né : Rex
//     │ Après le new
//     │ Un chien est né : Médor
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Le constructeur : même nom que la classe, PAS de type de retour (même pas void).
//     public Chien(string nom) { ... }
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Constructeur02;

Console.WriteLine("EXO 02 - Créer son constructeur");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

