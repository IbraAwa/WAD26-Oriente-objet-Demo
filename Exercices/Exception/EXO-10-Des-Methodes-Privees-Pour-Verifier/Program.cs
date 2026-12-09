// ===================================================================================
//  EXO 10 — Des méthodes privées pour vérifier
//  Exercices · Les exceptions
// ===================================================================================
//
//  🎯 OBJECTIF
//     Quand il y a plusieurs règles, on range chaque vérif dans sa propre méthode   private .
//     Le constructeur se contente de les appeler : il reste court et lisible.
//
//  📖 OÙ REGARDER
//     Démo : Demo09.Exception/Models/Personne.cs (InsertPrenom, InsertAge, InsertEmail)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Recrée la classe   Livre   de l'exo 09 et ajoute une propriété   Pages   (int) en   { get; private set; }
//     2. Crée deux méthodes   private   dans Livre :
//           InsertTitre(string titre)   =>   ThrowIfNullOrWhiteSpace   puis remplit   Titre
//           InsertPages(int pages)      =>   au moins 1 page :   ArgumentOutOfRangeException.ThrowIfLessThan(pages, 1);
//                                            puis remplit   Pages
//     3. Le constructeur   Livre(string titre, int pages)   appelle juste   InsertTitre   et   InsertPages
//     4. Reprends   CreerLivre   (exo 09) avec un 2ème paramètre   int pages
//        et affiche   Livre créé : Dune (412 pages)
//     5. Sous la ligne ↓↓↓, appelle :
//           CreerLivre("Dune", 412);
//           CreerLivre("", 300);
//           CreerLivre("Fondation", 0);
//           CreerLivre("Hypérion", 600);
//     6. Provoque une erreur : crée un livre   test   et écris   test.InsertPages(0);
//        Note le code de l'erreur en commentaire, puis mets les lignes en commentaire.
//     7. Question en commentaire : pourquoi les méthodes Insert sont   private   ?
//     8. Question en commentaire : pourquoi des méthodes plutôt que tout écrire dans le constructeur ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 10 - Des méthodes privées pour vérifier
//     │ Livre créé : Dune (412 pages)
//     │ Refusé : The value cannot be an empty string or composed entirely of whitespace. (Parameter 'titre')
//     │ Refusé : pages ('0') must be greater than or equal to '1'. (Parameter 'pages')
//     │ Actual value was 0.
//     │ Livre créé : Hypérion (600 pages)
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Le cuisinier vérifie ses ingrédients dans sa cuisine. Le client voit juste le plat.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exception10;

Console.WriteLine("EXO 10 - Des méthodes privées pour vérifier");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

