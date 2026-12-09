// ===================================================================================
//  EXO 09 — Pourquoi pas dans le parent ? Un comportement que seuls certains enfants ont
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Comprendre POURQUOI on a besoin d'une interface.
//     Si on met une méthode dans le parent, TOUS les enfants l'ont... même ceux qui devraient pas.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Steps/01.LeProbleme.cs (le pingouin qui vole)
//            puis Models/Oiseau.cs et Models/Pigeon.cs (la solution)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Personnage   avec   Nom   (string) et une méthode   SePresenter()
//           SePresenter()   =>   Je suis Merlin   (avec le Nom)
//     2. Ajoute AUSSI dans Personnage une méthode   LancerSort()
//           LancerSort()    =>   Merlin lance une boule de feu   (avec le Nom)
//     3. Crée   Magicien   et   Guerrier   qui héritent de Personnage (vides).
//        Crée   merlin   (Magicien) et   arthur   (Guerrier) et appelle   LancerSort()   sur les deux.
//        Question en commentaire : C# dit rien... mais qu'est-ce qui cloche ?
//     4. Corrige : enlève   LancerSort()   de Personnage.
//        Crée une interface   ILancerSort   avec   void LancerSort();
//        Fais signer le contrat au Magicien seulement :   Magicien : Personnage, ILancerSort
//     5. Maintenant   arthur.LancerSort();   ne compile plus. Note le code de l'erreur, mets la ligne en commentaire.
//        Question en commentaire : cette erreur, c'est une bonne ou une mauvaise nouvelle ?
//     6. Pour finir : présente merlin, fais-lui lancer un sort, puis présente arthur.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR (à la fin) :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 09 - Pourquoi pas dans le parent ?
//     │ Je suis Merlin
//     │ Merlin lance une boule de feu
//     │ Je suis Arthur
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Dans le parent => ce que TOUS les enfants ont.
//     Ce que SEULEMENT certains enfants savent faire => une interface.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface09;

Console.WriteLine("EXO 09 - Pourquoi pas dans le parent ?");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

