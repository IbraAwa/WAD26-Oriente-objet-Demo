// ===================================================================================
//  EXO 05 — L'effet escalier avec deux classes
//  Exercices · Les constructeurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Un enfant donne à son parent ce dont il a besoin avec   : base(...) .
//     Et voir l'ordre : au   new   de l'enfant, C# construit d'abord le PARENT, ensuite l'ENFANT.
//
//  📖 OÙ REGARDER
//     Démo : Demo10.Constructeur/Models/Teacher.cs et Steps/04.EffetEscalierDeuxClasses.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Vehicule   avec   Marque   (string)
//        et un constructeur   Vehicule(string marque)   qui remplit   Marque
//        puis affiche   constructeur de Vehicule : Peugeot   (avec la marque).
//     2. Crée une classe   Voiture   qui hérite de Vehicule, avec   NombrePortes   (int)
//        et un constructeur   Voiture(string marque, int nombrePortes) : base(marque)
//        qui remplit   NombrePortes   puis affiche   constructeur de Voiture : 5 portes
//     3. Sous la ligne ↓↓↓ : crée   voiture   avec   new Voiture("Peugeot", 5)
//        puis affiche   Peugeot avec 5 portes   (avec les propriétés de voiture).
//     4. Question en commentaire : quel message s'affiche en PREMIER ? Pourquoi ?
//     5. Question en commentaire : dans le constructeur de Voiture, tu remplis pas   Marque . Qui le fait ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 05 - L'effet escalier avec deux classes
//     │ constructeur de Vehicule : Peugeot
//     │ constructeur de Voiture : 5 portes
//     │ Peugeot avec 5 portes
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     base   => le parent.   : base(marque)   => « Vehicule, construis ta partie avec cette marque ».
//     On LIT Voiture(...) en premier, mais c'est le base(...) qui s'EXÉCUTE en premier.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Constructeur05;

Console.WriteLine("EXO 05 - L'effet escalier avec deux classes");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

