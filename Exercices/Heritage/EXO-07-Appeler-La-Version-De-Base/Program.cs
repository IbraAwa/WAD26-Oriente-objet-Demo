// ===================================================================================
//  EXO 07 — Appeler la version du parent avec base
//  Exercices · L'héritage
// ===================================================================================
//
//  🎯 OBJECTIF
//     Dans un override, garder ce que fait le parent avec   base.Methode()
//     et rajouter son truc en plus, sans tout réécrire.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « L'héritage » > « Appel des versions de base »
//     Démo : Demo05.Heritage/Steps/07.AppelerLaVersionDeBase.cs et Models/Chat.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Employe   avec   Nom   (string)
//        et une méthode   virtual   Presenter()   qui affiche   Bonjour, je m'appelle Tom
//     2. Crée une classe   Manager   qui hérite d'Employe, avec   Equipe   (string).
//        Redéfinis Presenter() pour qu'elle affiche SEULEMENT   Je gère l'équipe Marketing
//     3. Crée   employe   (Tom) et   manager   (Sarah, Marketing). Appelle Presenter() sur les deux.
//        Question en commentaire : qu'est-ce qui manque pour Sarah ?
//     4. Dans le Presenter() de Manager, ajoute   base.Presenter();   en PREMIÈRE ligne. Relance.
//     5. Déplace   base.Presenter();   en DERNIÈRE ligne. Qu'est-ce qui change ? Puis remets-la en premier.
//     6. Question en commentaire : pourquoi c'est mieux que de recopier le Console.WriteLine d'Employe dans Manager ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 07 - Appeler la version du parent avec base
//     │ Bonjour, je m'appelle Tom
//     │ Bonjour, je m'appelle Sarah
//     │ Je gère l'équipe Marketing
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     base   => c'est le parent.   base.Presenter()   => le Presenter() d'Employe.
//     Pour la consigne 6 : imagine qu'un jour on change le message d'Employe...
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Heritage07;

Console.WriteLine("EXO 07 - Appeler la version du parent avec base");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

