// ===================================================================================
//  EXO 13 — Synthèse : le Program orchestre
//  Exercices · Les exceptions
// ===================================================================================
//
//  🎯 OBJECTIF
//     Tout assembler. L'utilisateur tape des livres au clavier.
//     Program.cs vérifie RIEN lui-même : il demande, il crée, il attrape les exceptions, il affiche.
//     Les règles restent dans Livre et Bibliotheque. Chacun son boulot.
//
//  📖 OÙ REGARDER
//     Démo : Demo09.Exception/Steps/09.LeProgramOrchestre.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Recrée   Livre   (exo 10) et   Bibliotheque   (exo 12)
//     2. Sous la ligne ↓↓↓ : crée une   Bibliotheque   et un   bool continuer = true;
//     3. Fais un   while (continuer)   et DANS le while, un   try   :
//           demande   Titre ?            et lis la réponse
//           demande   Nombre de pages ?  et convertis-la avec   int.Parse
//           crée le livre, ajoute-le dans la bibliothèque, puis appelle   Afficher()
//     4. Trois catch :
//           ArgumentException   =>   Refusé :   suivi de   ex.Message
//           FormatException     =>   Le nombre de pages doit être un nombre
//           Exception           =>   Erreur inconnue :   suivi de   ex.Message
//     5. Après le try catch (toujours dans le while) : demande   Un autre livre ? (o/n)
//        continuer = true seulement si l'utilisateur tape   o
//     6. Question en commentaire : pourquoi le try est DANS le while et pas autour ?
//     7. Question en commentaire : si demain on remplace la console par un site web,
//        quelles classes changent ? lesquelles restent pareil ?
//
//  🖥️ EXEMPLE (ce que l'utilisateur tape est après les ? ) :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 13 - Synthèse : le Program orchestre
//     │ Titre ? Dune
//     │ Nombre de pages ? 412
//     │ Dune (412 pages)
//     │ Un autre livre ? (o/n) o
//     │ Titre ? Fondation
//     │ Nombre de pages ? beaucoup
//     │ Le nombre de pages doit être un nombre
//     │ Un autre livre ? (o/n) o
//     │ Titre ? dune
//     │ Nombre de pages ? 300
//     │ Refusé : le livre Dune est déjà dans la bibliothèque
//     │ Un autre livre ? (o/n) n
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Console.Write   (sans Line) pour que la réponse s'écrive sur la même ligne que la question.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exception13;

Console.WriteLine("EXO 13 - Synthèse : le Program orchestre");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

