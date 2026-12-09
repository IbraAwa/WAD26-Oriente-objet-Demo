// ===================================================================================
//  EXO 01 — public : tout le monde y a accès
//  Exercices · Encapsulation
// ===================================================================================
//
//  🎯 OBJECTIF
//     Mettre des propriétés et une méthode en public et voir que tout le monde peut y toucher.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Encapsulation »
//     Démo : Demo01.Encapsulation/Steps/01.Public.cs et Models/VoiturePublic.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Telephone   (clic droit sur le projet > Ajouter > Classe)
//        avec deux propriétés public :   Marque   (string) et   Batterie   (int).
//     2. Ajoute une méthode public   Sonner()   qui affiche   Le Samsung sonne : dring !
//        (avec la marque du téléphone).
//     3. Ici dans Program.cs, crée   telephone   (Marque = Samsung, Batterie = 80) avec les accolades { }.
//     4. Affiche la marque et la batterie, puis fais sonner le téléphone.
//     5. Question en commentaire : qui a le droit de lire et de changer la Marque ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 01 - public : tout le monde y a accès
//     │ Marque : Samsung
//     │ Batterie : 80 %
//     │ Le Samsung sonne : dring !
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Le mot devant la propriété décide qui a le droit d'y toucher :   public string Marque { get; set; }
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Encap01;

Console.WriteLine("EXO 01 - public : tout le monde y a accès");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

