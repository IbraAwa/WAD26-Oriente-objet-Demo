// ===================================================================================
//  EXO 06 — Redéfinir ToString()
//  Exercices · L'héritage
// ===================================================================================
//
//  🎯 OBJECTIF
//     ToString() vient de object et elle est virtual... donc on peut la redéfinir avec override
//     pour que notre objet s'affiche joliment.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « L'héritage » > « Classe de base universelle »
//        et « Redéfinition de méthodes »
//     Démo : Demo05.Heritage/Steps/03.ClasseDeBaseUniverselle.cs (la fin) et 04.RedefinirUneMethode.cs
//     Exo 04 et Exo 05
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Livre   avec   Titre   (string),   Auteur   (string) et   NombrePages   (int).
//     2. Crée   livre1   (Le Petit Prince, Saint-Exupéry, 96) et fais   Console.WriteLine(livre1);
//        Qu'est-ce qui s'affiche ? Réponds en commentaire.
//     3. Dans Livre, redéfinis ToString() :   public override string ToString()
//        Elle renvoie   Le Petit Prince de Saint-Exupéry (96 pages)   (avec les propriétés).
//     4. Relance : Console.WriteLine(livre1);   affiche quoi maintenant ?
//     5. Question en commentaire : pourquoi on a le droit de mettre override sur ToString() ?
//        On n'a jamais écrit de virtual nous-mêmes...
//     6. Crée   livre2   (L'Étranger, Camus, 184), mets les deux livres dans une   List<Livre>
//        et affiche-les avec un foreach :   Console.WriteLine(livre);
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 06 - Redéfinir ToString()
//     │ Le Petit Prince de Saint-Exupéry (96 pages)
//     │ L'Étranger de Camus (184 pages)
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Console.WriteLine(livre1)   appelle   livre1.ToString()   tout seul.
//     ToString() renvoie un string => n'oublie pas le   return
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Heritage06;

Console.WriteLine("EXO 06 - Redéfinir ToString()");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

