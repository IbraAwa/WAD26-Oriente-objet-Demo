// ===================================================================================
//  EXO 17 — Changer de comportement : on remplace l'objet derrière l'interface
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Avec une propriété de type interface, on peut CHANGER l'objet en cours de route.
//     Même objet LecteurMusique, même méthode   Jouer()   ... mais un résultat différent.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Models/Voiture.cs (   ChangerMoteur(IMoteur nouveauMoteur)   )
//            et Steps/10.ProprieteDeTypeInterface.cs (la Golf qui passe à l'électrique)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   ISourceMusique   avec la méthode   void Jouer();
//     2. Crée trois classes qui implémentent ISourceMusique :
//           CD          =>   le CD joue la piste 1
//           Radio       =>   la radio joue le hit du moment
//           Streaming   =>   le streaming joue ta playlist
//     3. Crée une classe   LecteurMusique   avec :
//           une propriété   Source   de type   ISourceMusique
//           une méthode   Jouer()   qui affiche   Lecture :   (sans retour à la ligne) puis appelle   Jouer()   sur la source
//           une méthode   ChangerSource(ISourceMusique nouvelleSource)   qui remplace la source
//     4. Crée UN lecteur qui démarre avec un CD :   new LecteurMusique { Source = new CD() }
//        et appelle   Jouer()
//     5. Change la source pour une Radio, appelle   Jouer()
//        Puis pour le Streaming, appelle   Jouer()
//     6. Question en commentaire : combien de lecteurs tu as créés ? Et combien de fois tu as modifié la classe LecteurMusique ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 17 - Changer de comportement
//     │ Lecture : le CD joue la piste 1
//     │ Lecture : la radio joue le hit du moment
//     │ Lecture : le streaming joue ta playlist
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     ChangerSource   c'est juste   Source = nouvelleSource;
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface17;

Console.WriteLine("EXO 17 - Changer de comportement");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

