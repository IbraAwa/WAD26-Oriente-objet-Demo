// ===================================================================================
//  EXO 19 — Interface ou classe abstraite ? « est un » ou « sait faire »
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Savoir CHOISIR entre une classe abstraite et une interface, puis utiliser les deux ensemble.
//        « c'est ce qu'il EST »         => classe (abstraite ou pas)
//        « c'est ce qu'il SAIT FAIRE »  => interface
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces » (et « Les classes abstraites »)
//     Démo : Demo08.Interface/Steps/12.InterfaceOuClasseAbstraite.cs et Models/Oiseau.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. AVANT de coder, réponds en commentaire : classe ou interface ?
//           a. un café EST UNE boisson
//           b. un jus d'orange EST UNE boisson
//           c. un café PEUT être chauffé
//           d. une soupe PEUT être chauffée (mais une soupe c'est pas une boisson !)
//           e. « une boisson » tout court, sans dire laquelle : ça existe ? Donc abstraite ou pas ?
//     2. Crée une classe abstraite   Boisson   avec   Nom   (string) et une méthode NORMALE   Boire()
//           Boire()   =>   On boit le café   (avec le Nom)
//     3. Crée une interface   IChauffer   avec la méthode   void Chauffer();
//     4. Crée :
//           Cafe    : Boisson, IChauffer   =>   Chauffer() affiche   Le café chauffe 1 minute
//           Jus     : Boisson              (pas d'interface)
//           Soupe   : IChauffer            (pas de parent)   =>   Chauffer() affiche   La soupe chauffe 3 minutes
//     5. Crée   cafe   (Nom = "le café"),   jus   (Nom = "le jus d'orange") et   soupe
//     6. Mets le café et la soupe dans une   List<IChauffer> microOndes   et fais-les chauffer avec un foreach.
//     7. Ensuite, fais boire le café et le jus.
//     8. Question en commentaire : pourquoi on n'a pas mis   Chauffer()   directement dans la classe Boisson ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 19 - Interface ou classe abstraite ?
//     │ Le café chauffe 1 minute
//     │ La soupe chauffe 3 minutes
//     │ On boit le café
//     │ On boit le jus d'orange
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Une classe abstraite peut avoir du code normal (   Boire()   ). Une interface, c'est juste le contrat.
//     La soupe et le café n'ont pas la même famille... mais ils passent tous les deux au micro-ondes.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface19;

Console.WriteLine("EXO 19 - Interface ou classe abstraite ?");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

