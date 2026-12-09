// ===================================================================================
//  EXO 15 — Une interface en paramètre : une méthode qui accepte tout le monde
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une méthode dont le paramètre est une interface :   AllumerAppareil(IAllumable appareil)
//     Elle accepte N'IMPORTE QUELLE classe qui a signé le contrat. On l'écrit une fois, elle marche pour tous.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Steps/09.InterfaceEnParametre.cs (   FaireDecoller(IVolant volant)   )
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   IAllumable   avec la méthode   void Allumer();
//     2. Crée trois classes qui implémentent IAllumable :
//           Tele    =>   La télé s'allume
//           Radio   =>   La radio s'allume
//           Lampe   =>   La lampe s'allume
//     3. Crée une classe   Telecommande   avec une méthode   AllumerAppareil(IAllumable appareil)
//        qui affiche   Clic !   puis appelle   Allumer()   sur l'appareil reçu.
//     4. Dans Program.cs, crée UNE télécommande et allume la télé, la radio et la lampe avec.
//     5. Crée une classe   Chaussure   (vide, sans interface) et essaie
//           telecommande.AllumerAppareil(new Chaussure());
//        Note le code de l'erreur, puis mets la ligne en commentaire.
//     6. Question en commentaire : demain on achète un ventilateur. Il faut modifier la classe Telecommande ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 15 - Une interface en paramètre
//     │ Clic !
//     │ La télé s'allume
//     │ Clic !
//     │ La radio s'allume
//     │ Clic !
//     │ La lampe s'allume
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Dans AllumerAppareil, tu sais pas si c'est une télé ou une lampe.
//     Tu sais juste que c'est « quelque chose qui a une méthode Allumer() ».
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface15;

Console.WriteLine("EXO 15 - Une interface en paramètre");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

