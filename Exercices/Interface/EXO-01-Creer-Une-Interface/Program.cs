// ===================================================================================
//  EXO 01 — Créer une interface : le mot interface
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Créer ta toute première interface. Une interface c'est un CONTRAT :
//     elle dit ce qu'une classe doit savoir faire, mais pas comment.
//     Dedans : juste des signatures de méthodes, sans code.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Interfaces/IVolant.cs et Steps/02.CreerUneInterface.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   IChanter   :
//        clic droit sur le projet > Ajouter > Nouvel élément > Interface
//        Dedans, écris la méthode   void Chanter();   (pas d'accolades, juste un ; à la fin)
//     2. Question en commentaire : pourquoi le nom commence par un   I   ?
//     3. Écris   IChanter chanteur = new IChanter();
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire (Ctrl+K puis Ctrl+C).
//     4. Dans IChanter, ajoute un champ   private string _nom;
//        Note le code de l'erreur en commentaire, puis enlève le champ.
//     5. Affiche   L'interface IChanter est prête !   (juste pour voir que tout compile)
//     6. Question en commentaire : une interface toute seule, ça sert à quoi ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 01 - Créer une interface
//     │ L'interface IChanter est prête !
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Une interface c'est comme un contrat de travail : « tu DOIS savoir chanter ».
//     Le contrat chante pas lui-même => il faut quelqu'un qui le signe (exo suivant).
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface01;

Console.WriteLine("EXO 01 - Créer une interface");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

