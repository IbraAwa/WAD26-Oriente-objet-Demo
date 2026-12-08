// ===================================================================================
//  EXO 02 — Une méthode abstraite : l'enfant DOIT la redéfinir
//  Exercices · Les classes abstraites
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une méthode   abstract   n'a pas de corps (pas d'accolades), juste un   ;
//     Chaque enfant est OBLIGÉ de l'écrire avec   override.
//     virtual => l'enfant PEUT redéfinir.   abstract => l'enfant DOIT redéfinir.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les classes abstraites » > « Le mot-clé abstract »
//     Démo : Demo07.Abstraction/Models/Form.cs (   public abstract void Draw();   ) et Models/Cercle.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe abstraite   Personnage   avec   Nom   (string)
//        et la méthode   public abstract void Attaquer();      (pas d'accolades, juste le ;)
//     2. Essaie de mettre des accolades :   public abstract void Attaquer() { }
//        Note le code de l'erreur en commentaire, puis remets le   ;
//     3. Crée une classe   Guerrier   qui hérite de Personnage... et laisse-la VIDE.
//        Note le code de l'erreur (sur Guerrier) en commentaire. Pourquoi Visual Studio râle ?
//     4. Dans Guerrier, ajoute   public override void Attaquer()   qui affiche   Conan frappe avec son épée
//     5. Crée une classe   Mage   qui hérite de Personnage :   Merlin lance une boule de feu
//     6. Crée un guerrier (Conan) et un mage (Merlin) et fais-les attaquer.
//     7. Enlève   abstract   devant   class Personnage   (laisse-le sur la méthode).
//        Note le code de l'erreur en commentaire, puis remets-le.
//        Question en commentaire : pourquoi une classe qui a une méthode abstraite doit être abstraite ?
//     8. Question en commentaire : quelle différence entre   virtual   (chapitre héritage) et   abstract   ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 02 - Une méthode abstraite
//     │ Conan frappe avec son épée
//     │ Merlin lance une boule de feu
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Un personnage, tout le monde sait qu'il attaque... mais COMMENT ? Ça dépend de qui c'est.
//     Le parent dit juste « il y aura une méthode Attaquer() », c'est l'enfant qui écrit le code.
//     Astuce : sur l'erreur de Guerrier, Ctrl + .   => « Implémenter la classe abstraite » l'écrit pour toi.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Abstraction02;

Console.WriteLine("EXO 02 - Une méthode abstraite");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

