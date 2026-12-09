// ===================================================================================
//  EXO 12 — Une règle qui dépend des autres
//  Exercices · Les exceptions
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une bibliothèque ne peut pas avoir deux fois le même titre.
//     Cette règle, le Livre peut PAS la vérifier : il connait pas les autres livres.
//     C'est la Bibliotheque (qui connait tous les livres) qui vérifie.
//
//  📖 OÙ REGARDER
//     Démo : Demo09.Exception/Models/Agence.cs et Steps/08.UneRegleQuiDependDesAutres.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Recrée la classe   Livre   de l'exo 10 (Titre, Pages, InsertTitre, InsertPages, constructeur)
//     2. Crée une classe   Bibliotheque   avec une liste   private List<Livre> Livres
//        (crée la liste directement :   = new List<Livre>(); )
//     3. Ajoute une méthode   public void Ajouter(Livre livre)   :
//           foreach sur les livres : si un livre a le même titre (compare avec   ToLower()   )
//              =>   throw new ArgumentException($"le livre {l.Titre} est déjà dans la bibliothèque");
//           sinon, après le foreach, ajoute le livre dans la liste
//     4. Ajoute une méthode   public void Afficher()   qui affiche chaque livre :   Dune (412 pages)
//     5. Sous la ligne ↓↓↓ : crée une   Bibliotheque . Dans un   try   ajoute :
//           Dune (412 pages), Fondation (255 pages), puis DUNE (500 pages)
//        catch (ArgumentException ex)   =>   Refusé :   suivi de   ex.Message
//        Après le try catch, appelle   Afficher()
//     6. Provoque une erreur : écris   biblio.Livres.Add(new Livre("Dune", 412));
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire.
//     7. Question en commentaire : pourquoi cette vérif est dans Bibliotheque et pas dans Livre ?
//     8. Question en commentaire : pourquoi la liste est   private   ?
//     9. Question en commentaire : pourquoi   ToLower()   ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 12 - Une règle qui dépend des autres
//     │ Refusé : le livre Dune est déjà dans la bibliothèque
//     │ Dune (412 pages)
//     │ Fondation (255 pages)
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Chaque règle va dans la classe qui a les infos pour la vérifier.
//     Un livre tout seul => Livre. Un livre comparé aux autres => Bibliotheque.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exception12;

Console.WriteLine("EXO 12 - Une règle qui dépend des autres");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

