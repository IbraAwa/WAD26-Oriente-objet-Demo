// ===================================================================================
//  EXO 10 — Une variable de type interface : on voit QUE le contrat
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Pas de   new IImprimer()   ... mais une VARIABLE de type IImprimer, oui :
//        IImprimer machine = new Imprimante();
//     Par cette variable, on voit seulement ce qu'il y a dans le contrat.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Steps/06.VariableDeTypeInterface.cs (   IVolant volant = new Pigeon   )
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   IImprimer   avec la méthode   void Imprimer();
//     2. Crée une classe   Imprimante   qui implémente IImprimer
//           Imprimer()   =>   L'imprimante imprime une page
//        Ajoute-lui AUSSI une méthode à elle (pas dans l'interface) :
//           Scanner()    =>   L'imprimante scanne une page
//     3. Écris   IImprimer machine = new Imprimante();   et appelle   machine.Imprimer();
//     4. Essaie   machine.Scanner();   Note le code de l'erreur, puis mets la ligne en commentaire.
//        Question en commentaire : l'objet dans   machine   c'est une vraie Imprimante... pourquoi on voit pas Scanner() ?
//     5. Crée une autre variable, de type   Imprimante   cette fois :
//           Imprimante imprimante = new Imprimante();
//        et appelle   imprimante.Scanner();   Ça marche ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 10 - Une variable de type interface
//     │ L'imprimante imprime une page
//     │ L'imprimante scanne une page
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Le type de la VARIABLE décide ce que tu peux appeler. C'est comme une étiquette collée sur l'objet :
//     l'étiquette « IImprimer » parle seulement d'imprimer.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface10;

Console.WriteLine("EXO 10 - Une variable de type interface");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

