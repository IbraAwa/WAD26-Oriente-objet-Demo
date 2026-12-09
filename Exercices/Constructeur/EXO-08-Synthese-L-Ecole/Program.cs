// ===================================================================================
//  EXO 08 — Synthèse : l'école
//  Exercices · Les constructeurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Tout mélanger : un escalier de trois classes + une classe du milieu avec DEUX constructeurs.
//     Et voir que l'escalier est plus ou moins long selon la classe qu'on crée.
//
//  📖 OÙ REGARDER
//     Démo : Demo10.Constructeur/Steps/03.PlusieursConstructeurs.cs et Steps/05.EffetEscalierTroisClasses.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Personne   avec   Prenom   et   Nom   (string)
//        et un constructeur   Personne(string prenom, string nom)
//        qui affiche   constructeur de Personne : Lucas Martin
//     2. Crée une classe   Eleve   qui hérite de Personne, avec   Classe   (string)
//        et un constructeur   Eleve(string prenom, string nom, string classe) : base(prenom, nom)
//        qui affiche   constructeur d'Eleve : 3A   (avec la classe).
//     3. Ajoute un DEUXIÈME constructeur dans Eleve :   Eleve(string prenom, string nom) : base(prenom, nom)
//        qui met   "pas encore de classe"   dans   Classe   et affiche le même message que l'autre.
//     4. Crée une classe   Delegue   qui hérite d'Eleve, avec   Annee   (int)
//        et un constructeur   Delegue(string prenom, string nom, string classe, int annee) : base(...)
//        qui affiche   constructeur de Delegue : année 2026
//     5. Ajoute dans Delegue une méthode   Presenter()   qui affiche
//           Lucas Martin, délégué de la 3A pour l'année 2026
//     6. Sous la ligne ↓↓↓ :
//           crée   delegue   avec   new Delegue("Lucas", "Martin", "3A", 2026)
//           saute une ligne, appelle   Presenter() , saute une ligne
//           crée   nouvelle   avec   new Eleve("Emma", "Petit")   et affiche   Emma Petit : pas encore de classe
//     7. Question en commentaire : combien de constructeurs ont tourné pour le délégué ? Et pour Emma ? Pourquoi ?
//     8. Question en commentaire : Delegue fait   : base(prenom, nom, classe) .
//        Lequel des deux constructeurs d'Eleve est appelé ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 08 - Synthèse : l'école
//     │ constructeur de Personne : Lucas Martin
//     │ constructeur d'Eleve : 3A
//     │ constructeur de Delegue : année 2026
//     │
//     │ Lucas Martin, délégué de la 3A pour l'année 2026
//     │
//     │ constructeur de Personne : Emma Petit
//     │ constructeur d'Eleve : pas encore de classe
//     │ Emma Petit : pas encore de classe
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Sauter une ligne :   Console.WriteLine();
//     base(...)   marche comme un   new   : C# choisit le constructeur du parent
//     en regardant ce que tu lui donnes entre les parenthèses.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Constructeur08;

Console.WriteLine("EXO 08 - Synthèse : l'école");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

