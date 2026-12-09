// ===================================================================================
//  EXO 03 — Le constructeur oblige
//  Exercices · Les constructeurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Comprendre POURQUOI on écrit un constructeur : avec les accolades on peut oublier
//     une propriété sans que C# dise rien. Avec un constructeur, C# t'oblige à tout donner.
//
//  📖 OÙ REGARDER
//     Démo : Demo10.Constructeur/Steps/01.LeConstructeurParDefaut.cs (la fin, le problème des accolades)
//            et Steps/02.CreerSonConstructeur.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Joueur   avec   Pseudo   (string) et   Niveau   (int). AUCUN constructeur.
//     2. Crée une classe   JoueurAvecConstructeur   avec les mêmes propriétés
//        et un constructeur   JoueurAvecConstructeur(string pseudo, int niveau)   qui les remplit.
//        (le suffixe AvecConstructeur c'est juste pour l'exercice)
//     3. Crée   joueur1   avec   new Joueur { Niveau = 5 }   => tu oublies le pseudo EXPRÈS.
//        Affiche   Joueur :  niveau 5
//     4. Crée   joueur2   avec   new JoueurAvecConstructeur("Shadow", 12)
//        et affiche   Joueur : Shadow niveau 12
//     5. Provoque une erreur : essaie d'oublier le pseudo avec le constructeur :
//           JoueurAvecConstructeur oubli = new JoueurAvecConstructeur { Niveau = 5 };
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire.
//     6. Question en commentaire : lequel des deux t'empêche d'oublier le pseudo ? Pourquoi c'est mieux ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 03 - Le constructeur oblige
//     │ Joueur :  niveau 5
//     │ Joueur : Shadow niveau 12
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Ce qu'on met entre les parenthèses du constructeur => ce qu'on OBLIGE à donner au   new .
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Constructeur03;

Console.WriteLine("EXO 03 - Le constructeur oblige");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

