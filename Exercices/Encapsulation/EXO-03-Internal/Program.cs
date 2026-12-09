// ===================================================================================
//  EXO 03 — internal : seulement dans le projet
//  Exercices · Encapsulation
// ===================================================================================
//
//  🎯 OBJECTIF
//     Comprendre que internal marche comme public, mais seulement à l'intérieur du projet.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Encapsulation »
//     Démo : Demo01.Encapsulation/Steps/03.Internal.cs et Models/VoitureInternal.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Livre   avec une propriété internal   Titre   (string).
//     2. Ajoute une méthode public   Lire()   qui affiche   Je lis Le Petit Prince   (avec le titre du livre).
//     3. Crée   livre   (Titre = Le Petit Prince) avec les accolades { }. Est-ce que ça marche ?
//     4. Affiche   Titre :   suivi du titre, puis appelle   Lire().
//     5. Questions en commentaire :
//        - pourquoi ici internal marche comme public ?
//        - si un AUTRE projet utilisait ta classe Livre, il pourrait toucher au Titre ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 03 - internal : seulement dans le projet
//     │ Titre : Le Petit Prince
//     │ Je lis Le Petit Prince
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Regarde dans quel projet se trouvent ta classe Livre et ton Program.cs.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Encap03;

Console.WriteLine("EXO 03 - internal : seulement dans le projet");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

