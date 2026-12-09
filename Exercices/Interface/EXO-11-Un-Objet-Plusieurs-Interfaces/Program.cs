// ===================================================================================
//  EXO 11 — Un objet, plusieurs interfaces : plusieurs étiquettes sur le même objet
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Un objet qui signe 2 contrats peut être rangé dans une variable de CHAQUE interface.
//     Une seule   new   => un seul objet, juste vu à travers 2 étiquettes différentes.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Steps/06.VariableDeTypeInterface.cs (le canard rangé dans   IVolant   et   IPlonger   )
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   IDonnerLHeure     avec   void DonnerLHeure();
//     2. Crée une interface   ICompterLesPas    avec   void CompterLesPas();
//     3. Crée une classe   MontreConnectee   qui implémente les deux
//           DonnerLHeure()    =>   Il est 10h30
//           CompterLesPas()   =>   Tu as fait 5000 pas aujourd'hui
//     4. Crée UNE montre :   MontreConnectee montre = new MontreConnectee();
//     5. Range-la dans deux variables :
//           IDonnerLHeure horloge = montre;
//           ICompterLesPas podometre = montre;
//        Appelle   DonnerLHeure()   avec   horloge   et   CompterLesPas()   avec   podometre
//     6. Essaie   horloge.CompterLesPas();   Note le code de l'erreur, puis mets la ligne en commentaire.
//     7. Question en commentaire : combien d'objets MontreConnectee il y a en mémoire ? Combien de variables ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 11 - Un objet, plusieurs interfaces
//     │ Il est 10h30
//     │ Tu as fait 5000 pas aujourd'hui
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Compte les   new   : c'est ça le nombre d'objets.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface11;

Console.WriteLine("EXO 11 - Un objet, plusieurs interfaces");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

