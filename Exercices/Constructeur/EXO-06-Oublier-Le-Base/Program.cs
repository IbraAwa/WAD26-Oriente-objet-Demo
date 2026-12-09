// ===================================================================================
//  EXO 06 — Oublier le base (et le base invisible)
//  Exercices · Les constructeurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Voir quand le   : base(...)   est OBLIGATOIRE (le parent a pas de constructeur vide)
//     et quand C# l'écrit tout seul en cachette (le parent a un constructeur vide).
//
//  📖 OÙ REGARDER
//     Démo : Demo10.Constructeur/Models/Teacher.cs (les commentaires au-dessus du constructeur)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Fruit   avec   Nom   (string) et un constructeur   Fruit(string nom)
//        qui remplit   Nom   puis affiche   constructeur de Fruit : Pomme   (avec le nom).
//     2. Crée une classe   Pomme   qui hérite de Fruit, avec   Variete   (string)
//        et un constructeur   Pomme(string variete)   SANS   : base(...)   qui remplit   Variete .
//        Note le code de l'erreur en commentaire.
//     3. Corrige : ajoute   : base("Pomme")   au constructeur de Pomme
//        et fais-lui afficher   constructeur de Pomme : Golden   (avec la variété).
//     4. Sous la ligne ↓↓↓ : crée   pomme   avec   new Pomme("Golden")
//     5. Crée une classe   Legume   avec un constructeur VIDE   Legume()   qui affiche   constructeur de Legume
//     6. Crée une classe   Carotte   qui hérite de Legume, avec un constructeur   Carotte()
//        SANS   : base()   qui affiche   constructeur de Carotte . Crée   carotte   avec   new Carotte()
//     7. Question en commentaire : pourquoi Pomme avait besoin du   : base(...)   et pas Carotte ?
//     8. Question en commentaire : Carotte appelle jamais Legume. Pourquoi « constructeur de Legume » s'affiche quand même ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 06 - Oublier le base (et le base invisible)
//     │ constructeur de Fruit : Pomme
//     │ constructeur de Pomme : Golden
//     │ constructeur de Legume
//     │ constructeur de Carotte
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Au   new   d'un enfant, le parent DOIT être construit d'abord. Toujours.
//     Si tu dis pas à C# quel constructeur du parent appeler, il cherche un constructeur vide.
//     Pas de vide => erreur.
//     Et dans   : base(...)   tu peux donner une valeur fixe :   : base("Pomme")
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Constructeur06;

Console.WriteLine("EXO 06 - Oublier le base (et le base invisible)");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

