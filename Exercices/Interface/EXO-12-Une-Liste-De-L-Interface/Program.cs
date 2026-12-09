// ===================================================================================
//  EXO 12 — Une liste de l'interface : List<IFaireDuBruit>
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une liste qui accepte TOUT ce qui a signé le contrat, peu importe la classe.
//     Dans le foreach, chaque objet appelle SA méthode à lui.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Steps/07.UneListeDInterface.cs (   List<IVolant> volants   )
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   IFaireDuBruit   avec la méthode   void FaireDuBruit();
//     2. Crée trois classes qui implémentent IFaireDuBruit :
//           Tambour   =>   Le tambour fait BOUM BOUM
//           Chien     =>   Le chien fait Wouf wouf
//           Klaxon    =>   Le klaxon fait Pouet pouet
//        (un instrument, un animal, un bout de voiture : aucun lien de famille !)
//     3. Crée une   List<IFaireDuBruit> bruyants   vide, puis ajoute un objet de chaque classe avec   .Add(...)
//     4. Fais un foreach et appelle   FaireDuBruit()   sur chacun.
//     5. Crée une classe   Livre   (vide, sans interface) et essaie   bruyants.Add(new Livre());
//        Note le code de l'erreur, puis mets la ligne en commentaire.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 12 - Une liste de l'interface
//     │ Le tambour fait BOUM BOUM
//     │ Le chien fait Wouf wouf
//     │ Le klaxon fait Pouet pouet
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     foreach (IFaireDuBruit bruyant in bruyants)   => le type de la variable du foreach, c'est l'interface.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface12;

Console.WriteLine("EXO 12 - Une liste de l'interface");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

