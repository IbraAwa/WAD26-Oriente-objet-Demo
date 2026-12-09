// ===================================================================================
//  EXO 09 — Une vérif dans le constructeur + private set
//  Exercices · Les exceptions
// ===================================================================================
//
//  🎯 OBJECTIF
//     Mettre la règle DANS la classe. Le constructeur vérifie avant de remplir la propriété :
//     si la règle est pas respectée => exception => le   new   échoue => l'objet existe pas.
//     Et   private set   pour que personne puisse contourner la vérif de l'extérieur.
//
//  📖 OÙ REGARDER
//     Démo : Demo09.Exception/Models/Personne.cs et Steps/07.LesReglesDansLaClasse.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Livre   avec une propriété   Titre   (string) en   { get; private set; }
//     2. Ajoute un constructeur   Livre(string titre)   qui :
//           vérifie avec   ArgumentException.ThrowIfNullOrWhiteSpace(titre);
//           puis remplit   Titre
//     3. Tout en bas de Program.cs, écris une méthode   static void CreerLivre(string titre)
//        avec un   try   qui fait le   new Livre(titre)   et affiche   Livre créé : Dune
//        et un   catch (ArgumentException ex)   qui affiche   Refusé :   suivi de   ex.Message
//     4. Sous la ligne ↓↓↓, appelle :
//           CreerLivre("Dune");
//           CreerLivre("");
//           CreerLivre("Fondation");
//     5. Provoque une erreur : crée   Livre test = new Livre("Dune");   puis écris   test.Titre = "";
//        Note le code de l'erreur en commentaire, puis mets les deux lignes en commentaire.
//     6. Question en commentaire : pourquoi   private set   et pas   set   ?
//     7. Question en commentaire : quand   new Livre("")   lance l'exception, est-ce que le livre existe ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 09 - Une vérif dans le constructeur
//     │ Livre créé : Dune
//     │ Refusé : The value cannot be an empty string or composed entirely of whitespace. (Parameter 'titre')
//     │ Livre créé : Fondation
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Le constructeur c'est la porte d'entrée : il est appelé à CHAQUE   new .
//     Une vérif dedans => impossible de créer un livre sans passer par elle.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exception09;

Console.WriteLine("EXO 09 - Une vérif dans le constructeur");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

