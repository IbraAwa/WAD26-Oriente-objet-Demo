// ===================================================================================
//  EXO 09 — get et set écrits à la main (ancienne méthode)
//  Exercices · Classes et propriétés
// ===================================================================================
//
//  🎯 OBJECTIF
//     Écrire soi-même le get et le set avec une variable private, pour que le set vérifie la valeur.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Propriétés »
//     Démo : Demo02.ClassesEtProprietes/Steps/05.GetSetAncienneMethode.cs
//            et Models/VoiturePrivate.cs (Kilometrage)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Eleve   avec   Prenom   (string) en simple   { get; set; }.
//     2. Ajoute une variable   private int _note;   (le petit underscore devant, c'est la convention C#).
//     3. Ajoute une propriété   Note   (int) avec un get et un set écrits à la main :
//        - get => renvoie _note
//        - set => si la valeur n'est pas entre 0 et 20 => throw new Exception("La note doit être entre 0 et 20")
//                 sinon => on la met dans _note
//     4. Crée   eleve1   (Léa, note 15) avec les accolades et affiche-le.
//     5. Dans un   try / catch, crée   eleve2   (Tom, note 25) : l'erreur doit s'afficher.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 09 - get et set écrits à la main (ancienne méthode)
//     │ Léa a eu 15/20
//     │ Erreur : La note doit être entre 0 et 20
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Dans le set,   value   c'est la valeur qu'on essaie de mettre.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Classe09;

Console.WriteLine("EXO 09 - get et set écrits à la main (ancienne méthode)");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

