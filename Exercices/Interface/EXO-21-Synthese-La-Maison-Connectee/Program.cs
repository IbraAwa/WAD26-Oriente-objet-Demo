// ===================================================================================
//  EXO 21 — Synthèse : la maison connectée
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Le dernier : une propriété dans l'interface, une classe qui signe 2 contrats,
//     une méthode avec une interface en paramètre, une liste de l'interface et   is   avec une variable.
//     Et à la fin : ajouter un appareil SANS toucher à la classe Maison.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : toutes les étapes de Demo08.Interface, surtout 7 (liste), 8 (is) et 9 (paramètre)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   IAllumable   avec :
//           la propriété   string Nom { get; set; }
//           la méthode     void Allumer();
//     2. Crée une interface   IReglable   avec la méthode   void Regler(int niveau);
//     3. Crée :
//           Lampe       : IAllumable              =>   Allumer() :   La lampe du salon s'allume   (avec le Nom)
//           Chauffage   : IAllumable, IReglable   =>   Allumer() :   Le chauffage s'allume
//                                                     Regler(5) :   Le chauffage : niveau 5
//           Enceinte    : IAllumable, IReglable   =>   pareil que le chauffage, avec son Nom
//     4. Crée une classe   Maison   avec :
//           un champ privé   private List<IAllumable> _appareils = new List<IAllumable>();
//           une méthode   AjouterAppareil(IAllumable appareil)   qui l'ajoute dans la liste
//           une méthode   ToutAllumer()   qui affiche   On allume tout :   puis allume chaque appareil
//           une méthode   ToutRegler(int niveau)   qui affiche   On règle tout sur 5 :   puis,
//              pour chaque appareil qui   is IReglable reglable   , appelle   Regler(niveau)
//     5. Dans Program.cs : crée une maison, ajoute une lampe (La lampe du salon), un chauffage (Le chauffage)
//        et une enceinte (L'enceinte). Appelle   ToutAllumer()   puis   ToutRegler(5)
//     6. Crée une classe   Ventilateur   : IAllumable, IReglable   (Le ventilateur)
//        et ajoute-le dans la maison AVANT   ToutAllumer()
//     7. Question en commentaire : pour le ventilateur, combien de lignes tu as changées dans la classe Maison ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR (à la fin) :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 21 - Synthèse : la maison connectée
//     │ On allume tout :
//     │ La lampe du salon s'allume
//     │ Le chauffage s'allume
//     │ L'enceinte s'allume
//     │ Le ventilateur s'allume
//     │ On règle tout sur 5 :
//     │ Le chauffage : niveau 5
//     │ L'enceinte : niveau 5
//     │ Le ventilateur : niveau 5
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     La lampe se règle pas => dans ToutRegler, le   is IReglable   la laisse de côté toute seule.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface21;

Console.WriteLine("EXO 21 - Synthèse : la maison connectée");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

