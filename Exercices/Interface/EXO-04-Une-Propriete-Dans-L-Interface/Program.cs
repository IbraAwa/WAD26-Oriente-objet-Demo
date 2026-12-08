// ===================================================================================
//  EXO 04 — Une propriété dans l'interface : { get; set; } dans le contrat
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une interface peut aussi exiger une PROPRIÉTÉ (pas seulement des méthodes).
//     Et tout ce que la classe écrit pour le contrat doit être   public
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Interfaces/IVolant.cs (   int AltitudeMax { get; set; }   ) et Models/Pigeon.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   IAnimalDeCompagnie   avec :
//           la propriété   string Surnom { get; set; }
//           la méthode     void Venir();
//     2. Crée une classe   Chien   qui implémente IAnimalDeCompagnie
//        Venir() affiche   Rex arrive en courant   (avec le Surnom, pas "Rex" écrit en dur !)
//     3. Dans Chien, mets la propriété   Surnom   en commentaire. Note le code de l'erreur, puis remets-la.
//     4. Dans Chien, enlève le   public   devant   Venir()   Note le code de l'erreur, puis remets-le.
//     5. Crée une classe   Chat   qui implémente IAnimalDeCompagnie
//        Venir() affiche   Felix arrive... quand il en a envie
//     6. Crée   rex   (Chien, surnom Rex) et   felix   (Chat, surnom Felix)
//        avec   new Chien { Surnom = "Rex" }   et appelle   Venir()   sur les deux.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 04 - Une propriété dans l'interface
//     │ Rex arrive en courant
//     │ Felix arrive... quand il en a envie
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Dans l'interface :   string Surnom { get; set; }          (pas de public, c'est déjà public)
//     Dans la classe   :   public string Surnom { get; set; }   (là le public est obligatoire)
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface04;

Console.WriteLine("EXO 04 - Une propriété dans l'interface");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

