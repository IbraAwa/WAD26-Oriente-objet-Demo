// ===================================================================================
//  EXO 06 — Implémenter trois interfaces : autant qu'on veut
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Un seul parent maximum pour une classe... mais des interfaces, autant qu'on veut.
//     En plus du contrat, la classe peut avoir SES propriétés à elle.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Steps/04.PlusieursInterfaces.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée trois interfaces :
//           INager      avec   void Nager();
//           IPedaler    avec   void Pedaler();
//           ICourir     avec   void Courir();
//     2. Crée une classe   Triathlete   qui implémente les TROIS interfaces.
//        Ajoute-lui une propriété à elle :   Prenom   (string)   (elle n'est dans aucune interface)
//           Nager()    =>   Léa nage le crawl
//           Pedaler()  =>   Léa pédale sur son vélo
//           Courir()   =>   Léa court jusqu'à l'arrivée
//        (avec le Prenom, pas "Léa" écrit en dur)
//     3. Crée   lea   (Prenom = "Léa") et appelle les trois méthodes dans l'ordre de la course.
//     4. Question en commentaire : une classe peut avoir combien de classes parent ? Et combien d'interfaces ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 06 - Implémenter trois interfaces
//     │ Léa nage le crawl
//     │ Léa pédale sur son vélo
//     │ Léa court jusqu'à l'arrivée
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     internal class Triathlete : INager, IPedaler, ICourir
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface06;

Console.WriteLine("EXO 06 - Implémenter trois interfaces");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

