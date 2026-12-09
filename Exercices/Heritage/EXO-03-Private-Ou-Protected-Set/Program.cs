// ===================================================================================
//  EXO 03 — private set ou protected set ?
//  Exercices · L'héritage
// ===================================================================================
//
//  🎯 OBJECTIF
//     L'enfant récupère tout... mais l'encapsulation est toujours là :
//     un private set, même l'enfant n'y a pas accès. Il faut un protected set.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « L'héritage » > « Héritage simple »
//        (« en respectant l'encapsulation »)
//     Démo : Demo01.Encapsulation/Steps/04.Protected.cs et Demo02.ClassesEtProprietes (private set)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Personnage   avec   Nom   (string) et   Experience   (int) avec un   private set.
//        Ajoute une méthode   Combattre()   qui ajoute 10 à Experience
//        et une méthode   Afficher()   qui affiche   Merlin a 10 points d'expérience
//     2. Crée une classe   Magicien   qui hérite de Personnage,
//        avec une méthode   LireUnLivre()   qui ajoute 50 à Experience.
//        Note le code de l'erreur en commentaire. Pourquoi Magicien n'a pas le droit ?
//     3. Dans Personnage, remplace   private set   par   protected set.   L'erreur a disparu ?
//     4. Crée   magicien   (Merlin) puis : Combattre(), Afficher(), LireUnLivre(), Afficher().
//     5. Ici dans Program.cs, essaie   magicien.Experience = 1000;
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire.
//        Pourquoi Program.cs n'a pas le droit alors que Magicien oui ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 03 - private set ou protected set ?
//     │ Merlin a 10 points d'expérience
//     │ Merlin a 60 points d'expérience
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     private   => seulement dans la classe.
//     protected => dans la classe ET dans ses enfants.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Heritage03;

Console.WriteLine("EXO 03 - private set ou protected set ?");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

