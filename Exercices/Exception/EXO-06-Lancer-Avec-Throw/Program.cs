// ===================================================================================
//  EXO 06 — Lancer une exception avec throw
//  Exercices · Les exceptions
// ===================================================================================
//
//  🎯 OBJECTIF
//     Jusqu'ici c'est C# qui lançait les exceptions. Mais C# connait pas TES règles.
//     Un pseudo vide, pour lui, c'est un string comme un autre.
//     Tu vas lancer toi-même une exception avec   throw   quand une règle est pas respectée.
//
//  📖 OÙ REGARDER
//     Démo : Demo09.Exception/Steps/04.LancerUneException.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée un tableau   string[] pseudos = ["Neo", "", "Trinity", "MorpheusLeGrand"];
//     2. Fais un   foreach   sur les pseudos. Dedans, un   try   :
//           si le pseudo est vide (string.IsNullOrWhiteSpace)
//              =>   throw new ArgumentException("le pseudo est vide");
//           si le pseudo fait plus de 10 lettres (pseudo.Length > 10)
//              =>   throw new ArgumentException("le pseudo est trop long (10 max)");
//           sinon affiche   Bienvenue Neo
//     3. Ajoute un   catch (ArgumentException ex)   qui affiche   Refusé :   suivi de   ex.Message
//     4. Question en commentaire : pourquoi   Bienvenue   ne s'affiche pas pour les pseudos refusés ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 06 - Lancer avec throw
//     │ Bienvenue Neo
//     │ Refusé : le pseudo est vide
//     │ Bienvenue Trinity
//     │ Refusé : le pseudo est trop long (10 max)
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Pas besoin de   else   : quand on   throw , le reste du try est sauté de toute façon.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exception06;

Console.WriteLine("EXO 06 - Lancer avec throw");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

