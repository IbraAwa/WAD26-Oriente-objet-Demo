// ===================================================================================
//  EXO 14 — is avec une variable : tester et caster en une fois
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Remplacer le duo   if (x is IConduire)   +   (IConduire)x   de l'exo 13 par UNE ligne :
//        if (employe is IConduire conducteur)
//     Et ranger ceux qui ont signé dans une liste de l'interface.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Steps/08.TesterAvecIs.cs (la « 2ème façon » avec   if (oiseau is IVolant volant)   )
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Employe   avec   Prenom   (string).
//     2. Crée une interface   IConduire   avec la méthode   void Conduire();
//     3. Crée trois classes qui héritent d'Employe :
//           Livreur      : Employe, IConduire   =>   Karim conduit la camionnette   (avec le Prenom)
//           Chauffeur    : Employe, IConduire   =>   Marc conduit le bus
//           Comptable    : Employe              (pas d'interface)
//     4. Crée une   List<Employe> equipe   avec : Karim (Livreur), Sophie (Comptable), Marc (Chauffeur).
//     5. Avant le foreach, crée une liste vide   List<IConduire> conducteurs = new List<IConduire>();
//     6. Fais un foreach. Pour chaque employé :
//           affiche   Karim arrive au travail
//           if (employe is IConduire conducteur)   => affiche      -> Karim conduit la camionnette
//                                                     et ajoute le conducteur dans   conducteurs
//     7. Après le foreach, affiche le nombre de conducteurs.
//     8. Question en commentaire : pourquoi   conducteurs.Add(employe);   ne compile pas,
//        alors que   conducteurs.Add(conducteur);   oui ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 14 - is avec une variable
//     │ Karim arrive au travail
//     │    -> Karim conduit la camionnette
//     │ Sophie arrive au travail
//     │ Marc arrive au travail
//     │    -> Marc conduit le bus
//     │ Nombre de conducteurs : 2
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Pour la flèche :   Console.Write("   -> ");   puis   conducteur.Conduire();
//     Le nombre d'éléments d'une liste :   conducteurs.Count
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface14;

Console.WriteLine("EXO 14 - is avec une variable");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

