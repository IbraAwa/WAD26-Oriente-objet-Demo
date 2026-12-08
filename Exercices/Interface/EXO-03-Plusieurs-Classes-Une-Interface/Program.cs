// ===================================================================================
//  EXO 03 — Plusieurs classes, une interface : chacun à sa façon
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Le même contrat signé par plusieurs classes.
//     L'interface dit QUOI faire (saluer), chaque classe décide COMMENT.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Models/Pigeon.cs et Models/Canard.cs (les deux ont   Voler()   à leur façon)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   ISaluer   avec la méthode   void Saluer();
//     2. Crée une classe   Francais   qui implémente ISaluer   =>   Bonjour !
//     3. Crée une classe   Anglais    qui implémente ISaluer   =>   Hello !
//     4. Crée une classe   Japonais   qui implémente ISaluer   =>   Konnichiwa !
//     5. Dans Program.cs, crée un objet de chaque classe et appelle   Saluer()   sur les trois.
//     6. Question en commentaire : c'est la même méthode   Saluer()   partout.
//        Pourquoi ça n'affiche pas la même chose ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 03 - Plusieurs classes, une interface
//     │ Bonjour !
//     │ Hello !
//     │ Konnichiwa !
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Les trois classes ont signé le même contrat, mais chacune écrit SON code dans   Saluer()
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface03;

Console.WriteLine("EXO 03 - Plusieurs classes, une interface");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

