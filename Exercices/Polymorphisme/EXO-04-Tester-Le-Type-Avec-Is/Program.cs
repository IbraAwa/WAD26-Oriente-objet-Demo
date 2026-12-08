// ===================================================================================
//  EXO 04 — Tester le type avec is (avant de caster)
//  Exercices · Le polymorphisme
// ===================================================================================
//
//  🎯 OBJECTIF
//     Dans une liste du parent, appeler une méthode que SEULS certains enfants ont.
//     On teste d'abord avec   is,   et seulement si c'est bon, on caste.
//     Bonus : voir la différence entre   is   et   GetType() == typeof(...)
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Le polymorphisme » > « Casting implicite et explicite »
//     Démo : Demo06.Polymorphisme/Program.cs (dans le foreach :   if (person is Student)   et le commentaire juste au-dessus)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Jouet   avec   Nom   (string).
//     2. Crée une classe   Peluche   qui hérite de Jouet (vide, rien dedans).
//     3. Crée une classe   Robot   qui hérite de Jouet, avec une méthode   Allumer()   qui affiche      -> R2 s'allume : bip bip
//     4. Crée une   List<Jouet> coffre   avec : une Peluche (Nounours), un Robot (R2), une Peluche (Doudou), un Robot (Wall-E).
//     5. Fais un foreach sur le coffre et affiche   - Nounours   (le nom de chaque jouet).
//     6. Dans le foreach, essaie   jouet.Allumer();
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire (Ctrl+K puis Ctrl+C).
//     7. Toujours dans le foreach : SI le jouet est un Robot (   is   ), caste-le en Robot et appelle Allumer().
//     8. Crée une classe   RobotVolant   qui hérite de Robot (vide).
//        Ajoute un RobotVolant (Drone) à la fin du coffre et relance. Le drone s'allume aussi ?
//     9. Remplace   jouet is Robot   par   jouet.GetType() == typeof(Robot)   et relance.
//        Le drone s'allume encore ? Note la différence en commentaire, puis remets le   is.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 04 - Tester le type avec is
//     │  - Nounours
//     │  - R2
//     │    -> R2 s'allume : bip bip
//     │  - Doudou
//     │  - Wall-E
//     │    -> Wall-E s'allume : bip bip
//     │  - Drone
//     │    -> Drone s'allume : bip bip
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     jouet is Robot   => renvoie true ou false. Ça répond à « est-ce que ce jouet EST UN Robot ? »
//     Sans le test, le cast   (Robot)   planterait sur les peluches (souviens-toi de l'exo 02).
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Polymorphisme04;

Console.WriteLine("EXO 04 - Tester le type avec is");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

