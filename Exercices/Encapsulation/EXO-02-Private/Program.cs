// ===================================================================================
//  EXO 02 — private : seulement dans la classe
//  Exercices · Encapsulation
// ===================================================================================
//
//  🎯 OBJECTIF
//     Cacher une propriété avec private et passer par une méthode de la classe pour la changer.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Encapsulation »
//     Démo : Demo01.Encapsulation/Steps/02.Private.cs et Models/VoiturePrivate.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Coffre   avec une propriété private   Code   (string).
//     2. Ici dans Program.cs, essaie   Coffre coffreErreur = new Coffre { Code = "1234" };
//        Passe la souris sur le soulignement rouge et note le code de l'erreur en commentaire,
//        puis mets la ligne en commentaire (Ctrl+K puis Ctrl+C).
//     3. Dans Coffre, ajoute une méthode public   ChangerCode(string code)   qui change le Code.
//     4. Dans Coffre, ajoute une méthode public   Ouvrir(string essai)   qui affiche   Coffre ouvert !
//        si l'essai est le bon code, sinon   Mauvais code.
//     5. Crée   coffre   avec   new Coffre(), change son code en   1234   avec ta méthode,
//        puis essaie de l'ouvrir avec   0000   et ensuite avec   1234.
//     6. Essaie   Console.WriteLine(coffre.Code);   : note l'erreur en commentaire et mets la ligne en commentaire.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 02 - private : seulement dans la classe
//     │ Mauvais code
//     │ Coffre ouvert !
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Une méthode de la classe a le droit de toucher au private : elle est DANS la classe.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Encap02;

Console.WriteLine("EXO 02 - private : seulement dans la classe");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

