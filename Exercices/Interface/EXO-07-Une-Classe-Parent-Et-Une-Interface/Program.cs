// ===================================================================================
//  EXO 07 — Une classe parent ET une interface : le parent d'abord
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Mélanger héritage et interface :   internal class Guitare : Instrument, IAccorder
//     Le parent (« est un ») toujours en PREMIER, les interfaces (« sait faire ») après.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Models/Pigeon.cs (   Pigeon : Oiseau, IVolant   )
//            et Steps/03.ImplementerUneInterface.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Instrument   avec   Nom   (string) et une méthode   Jouer()
//           Jouer()   =>   La guitare joue une note   (avec le Nom)
//     2. Crée une interface   IAccorder   avec la méthode   void Accorder();
//     3. Crée une classe   Guitare   qui hérite d'Instrument ET implémente IAccorder
//           Accorder()   =>   La guitare est accordée   (avec le Nom)
//     4. Crée une classe   Tambour   qui hérite seulement d'Instrument (un tambour ça s'accorde pas).
//     5. Inverse l'ordre :   internal class Guitare : IAccorder, Instrument
//        Note le code de l'erreur en commentaire, puis remets dans le bon ordre.
//     6. Crée   guitare   (Nom = "La guitare") et   tambour   (Nom = "Le tambour").
//        Appelle   Jouer()   et   Accorder()   sur la guitare, puis   Jouer()   sur le tambour.
//        Essaie   tambour.Accorder();   Note le code de l'erreur, puis mets la ligne en commentaire.
//     7. Question en commentaire : le   Nom   de la guitare, il vient d'où ? Et   Accorder()   ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 07 - Une classe parent et une interface
//     │ La guitare joue une note
//     │ La guitare est accordée
//     │ Le tambour joue une note
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Une guitare EST UN instrument (héritage) et elle SAIT être accordée (interface).
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface07;

Console.WriteLine("EXO 07 - Une classe parent et une interface");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

