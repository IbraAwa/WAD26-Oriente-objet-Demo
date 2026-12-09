// ===================================================================================
//  EXO 20 — Synthèse : le zoo
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Tout mélanger : une classe abstraite, deux interfaces, une classe qui en signe deux,
//     une liste du parent, et   is   avec une variable pour savoir qui sait faire quoi.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Models/Oiseau.cs, Models/Canard.cs et Steps/08.TesterAvecIs.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe abstraite   Animal   avec   Nom   (string) et une méthode normale   Manger()
//           Manger()   =>   Coco mange   (avec le Nom)
//     2. Crée deux interfaces :
//           IVoler    avec   void Voler();
//           INager    avec   void Nager();
//     3. Crée quatre animaux :
//           Perroquet   : Animal, IVoler            =>   Voler() :   Coco vole dans la volière
//           Dauphin     : Animal, INager            =>   Nager() :   Bulle nage dans le bassin
//           Cygne       : Animal, IVoler, INager    =>   les deux ( vole dans la volière / nage dans le bassin )
//           Lion        : Animal                    (ni l'un ni l'autre)
//        (toujours avec le Nom, pas écrit en dur)
//     4. Crée une   List<Animal> zoo   avec : Coco (Perroquet), Bulle (Dauphin), Blanche (Cygne), Léo (Lion).
//     5. Crée une liste vide   List<IVoler> voliere
//     6. Fais un foreach sur le zoo. Pour chaque animal :
//           fais-le manger
//           s'il   is IVoler volant     => affiche   "   -> "   puis   Voler()   et ajoute-le dans la volière
//           s'il   is INager nageur     => affiche   "   -> "   puis   Nager()
//     7. Après le foreach, affiche combien d'animaux il y a dans la volière.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 20 - Synthèse : le zoo
//     │ Coco mange
//     │    -> Coco vole dans la volière
//     │ Bulle mange
//     │    -> Bulle nage dans le bassin
//     │ Blanche mange
//     │    -> Blanche vole dans la volière
//     │    -> Blanche nage dans le bassin
//     │ Léo mange
//     │ Dans la volière : 2 animaux
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Deux   if   séparés (pas un   else if   ) : le cygne doit passer dans les DEUX.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface20;

Console.WriteLine("EXO 20 - Synthèse : le zoo");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

