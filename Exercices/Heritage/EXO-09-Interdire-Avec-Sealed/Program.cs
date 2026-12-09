// ===================================================================================
//  EXO 09 — Interdire avec sealed
//  Exercices · L'héritage
// ===================================================================================
//
//  🎯 OBJECTIF
//     sealed   sur une méthode override => plus personne en dessous ne peut la redéfinir.
//     sealed   sur une classe           => plus personne ne peut hériter d'elle.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « L'héritage » > « Interdire l'héritage d'une classe »
//     Démo : Demo05.Heritage/Steps/08.InterdireLHeritage.cs et Models/Chat.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Telephone   avec   Marque   (string)
//        et une méthode   virtual   Sonner()   qui affiche   Nokia fait dring dring !
//     2. Crée une classe   Smartphone   qui hérite de Telephone et redéfinit Sonner() :
//           Samsung joue ta musique préférée
//     3. Crée une classe   SmartphonePliable   qui hérite de Smartphone et redéfinit AUSSI Sonner() :
//           Motorola s'ouvre et joue ta musique
//        Ça compile ? (oui : on peut redéfinir un override)
//     4. Dans Smartphone, mets   sealed   devant override :   public sealed override void Sonner()
//        Note le code de l'erreur dans SmartphonePliable en commentaire, puis mets son Sonner() en commentaire.
//     5. Mets   sealed   devant la classe SmartphonePliable :   internal sealed class SmartphonePliable : Smartphone
//        Crée une classe   SmartphoneTriple   qui hérite de SmartphonePliable.
//        Note le code de l'erreur en commentaire, puis mets la classe en commentaire.
//     6. Crée un téléphone (Nokia), un smartphone (Samsung), un pliable (Motorola) et appelle Sonner() sur les trois.
//     7. Question en commentaire : pourquoi le pliable affiche le message du Smartphone ?
//        Et on peut encore créer des SmartphonePliable alors que la classe est sealed ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 09 - Interdire avec sealed
//     │ Nokia fait dring dring !
//     │ Samsung joue ta musique préférée
//     │ Motorola joue ta musique préférée
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     sealed = scellé (fermé).
//     Sur une méthode, sealed se met seulement avec override (jamais tout seul).
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Heritage09;

Console.WriteLine("EXO 09 - Interdire avec sealed");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

