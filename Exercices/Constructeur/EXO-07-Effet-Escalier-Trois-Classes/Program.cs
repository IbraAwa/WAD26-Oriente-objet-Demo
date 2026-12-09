// ===================================================================================
//  EXO 07 — L'effet escalier avec trois classes
//  Exercices · Les constructeurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une marche de plus : grand-parent > parent > enfant.
//     Chacun passe à son parent ce qui le concerne pas, avec   : base(...) .
//     Au   new , C# construit du parent le plus éloigné jusqu'à l'enfant.
//
//  📖 OÙ REGARDER
//     Démo : Demo10.Constructeur/Models/Animal.cs, Oiseau.cs, Pigeon.cs
//            et Steps/05.EffetEscalierTroisClasses.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Boisson   avec   Nom   (string) et un constructeur   Boisson(string nom)
//        qui remplit   Nom   puis affiche   constructeur de Boisson : Expresso
//     2. Crée une classe   BoissonChaude   qui hérite de Boisson, avec   Temperature   (int)
//        et un constructeur   BoissonChaude(string nom, int temperature) : base(nom)
//        qui affiche   constructeur de BoissonChaude : 70 degrés
//     3. Crée une classe   Cafe   qui hérite de BoissonChaude, avec   Sucres   (int)
//        et un constructeur   Cafe(string nom, int temperature, int sucres) : base(...)   (à toi de compléter)
//        qui affiche   constructeur de Cafe : Expresso avec 2 sucres   (utilise   Nom   dans le message).
//     4. Sous la ligne ↓↓↓ : crée   cafe   avec   new Cafe("Expresso", 70, 2)
//     5. Question en commentaire : dans quel ordre s'affichent les 3 messages ? Pourquoi ?
//     6. Question en commentaire : dans le constructeur de Cafe tu utilises   Nom .
//        C'est Boisson qui le remplit. Pourquoi il est déjà rempli ?
//     7. Question en commentaire : et AU-DESSUS de Boisson, il y a encore quelqu'un ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 07 - L'effet escalier avec trois classes
//     │ constructeur de Boisson : Expresso
//     │ constructeur de BoissonChaude : 70 degrés
//     │ constructeur de Cafe : Expresso avec 2 sucres
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Cafe parle seulement à son parent direct (BoissonChaude), jamais à Boisson.
//     C'est BoissonChaude qui parle à Boisson.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Constructeur07;

Console.WriteLine("EXO 07 - L'effet escalier avec trois classes");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

