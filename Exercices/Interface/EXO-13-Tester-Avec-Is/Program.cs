// ===================================================================================
//  EXO 13 — Tester avec is : est-ce qu'il a signé le contrat ?
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Dans une liste du PARENT, certains enfants ont signé une interface, d'autres pas.
//     On teste avec   is   (comme au polymorphisme), puis on caste pour appeler la méthode.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Steps/08.TesterAvecIs.cs (la « 1ère façon » avec   if (oiseau is IPlonger)   )
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Fruit   avec   Nom   (string).
//     2. Crée une interface   IEplucher   avec la méthode   void Eplucher();
//     3. Crée trois classes qui héritent de Fruit :
//           Banane   : Fruit, IEplucher   =>   Banane : on l'épluche   (avec le Nom)
//           Orange   : Fruit, IEplucher   =>   Orange : on l'épluche
//           Pomme    : Fruit              (pas d'interface)
//     4. Crée une   List<Fruit> corbeille   avec une banane, une pomme et une orange (dans cet ordre).
//     5. Fais un foreach. Pour chaque fruit :
//           if (fruit is IEplucher)   => caste le fruit en IEplucher et appelle   Eplucher()
//           sinon                     => affiche   Pomme : on la mange avec la peau
//     6. Essaie   fruit.Eplucher();   directement dans le foreach. Note le code de l'erreur, mets la ligne en commentaire.
//        Question en commentaire : pourquoi on doit caster ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 13 - Tester avec is
//     │ Banane : on l'épluche
//     │ Pomme : on la mange avec la peau
//     │ Orange : on l'épluche
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     IEplucher fruitAEplucher = (IEplucher)fruit;
//     fruitAEplucher.Eplucher();
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface13;

Console.WriteLine("EXO 13 - Tester avec is");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

