// ===================================================================================
//  EXO 04 — Redéfinir en cascade : l'enfant de l'enfant
//  Exercices · Les classes abstraites
// ===================================================================================
//
//  🎯 OBJECTIF
//     La méthode abstraite doit être écrite par le PREMIER enfant non abstrait.
//     Après, les petits-enfants ne sont plus obligés... mais ils peuvent encore la redéfinir
//     avec   override   (comme   Square   qui redéfinit le   Draw()   de   Rectangle   dans la démo).
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les classes abstraites » > « Le mot-clé abstract »
//        (« au plus tard par la première classe non abstraite qui en hérite »)
//     Démo : Demo07.Abstraction/Models/Rectangle.cs et Models/Square.cs (   Square : Rectangle   )
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe abstraite   Porte   avec   Nom   (string) et la méthode abstraite   Ouvrir()
//     2. Crée   PorteBattante     : Porte   =>   Porte d'entrée tourne sur ses charnières
//     3. Crée   PorteCoulissante  : Porte   =>   Porte du jardin glisse sur le côté
//     4. Crée   PorteAutomatique  : PorteCoulissante   (attention : l'enfant de PorteCoulissante !)
//        et redéfinis Ouvrir() avec   override   =>   Porte du magasin s'ouvre toute seule quand on approche
//        Question en commentaire : il n'y a PAS de   virtual   sur le Ouvrir() de PorteCoulissante... pourquoi ça compile ?
//     5. Crée   PorteDePlacard    : PorteCoulissante   et laisse-la VIDE.
//        Question en commentaire : pas d'erreur CS0534 cette fois ? Pourquoi elle n'est pas obligée d'écrire Ouvrir() ?
//     6. Crée une   List<Porte> portes   avec les 4 portes :
//           une PorteBattante (Porte d'entrée), une PorteCoulissante (Porte du jardin),
//           une PorteAutomatique (Porte du magasin), une PorteDePlacard (Porte du placard)
//        Fais un foreach et appelle   Ouvrir()   sur chaque porte.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 04 - Redéfinir en cascade
//     │ Porte d'entrée tourne sur ses charnières
//     │ Porte du jardin glisse sur le côté
//     │ Porte du magasin s'ouvre toute seule quand on approche
//     │ Porte du placard glisse sur le côté
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Porte  ─┬─ PorteBattante
//             └─ PorteCoulissante ─┬─ PorteAutomatique
//                                  └─ PorteDePlacard
//     Le placard, il remonte l'arbre jusqu'à trouver un Ouvrir() avec du code.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Abstraction04;

Console.WriteLine("EXO 04 - Redéfinir en cascade");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

