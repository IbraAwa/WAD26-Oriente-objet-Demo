// ===================================================================================
//  EXO 05 — Tester et caster en une fois : is avec une variable
//  Exercices · Le polymorphisme
// ===================================================================================
//
//  🎯 OBJECTIF
//     Remplacer le duo   if (x is Sms)   +   (Sms)x   de l'exo 04 par UNE seule ligne :
//        if (message is Sms sms)
//     Ça teste le type ET ça crée la variable   sms   déjà castée.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Le polymorphisme » > « Méthode moderne : tester et convertir en une fois »
//     Démo : Demo06.Polymorphisme/Program.cs (dans le foreach :   if (person is Responsable resp)
//        et   f1.Students.Add(...)   pour ranger les étudiants dans une autre liste)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Message   avec   Auteur   (string).
//     2. Crée une classe   Sms     qui hérite de Message avec   Numero    (string)
//        et une classe   Email   qui hérite de Message avec   Adresse   (string).
//     3. Crée une   List<Message> boite   avec :
//           un Sms   (Alice, 0470 12 34 56)
//           un Email (Bob, bob@mail.be)
//           un Sms   (Chloé, 0499 11 22 33)
//     4. Fais un foreach sur la boîte et affiche   Message de Alice   (l'auteur de chaque message).
//     5. Dans le foreach :   if (message is Sms sms)   => affiche      -> SMS du 0470 12 34 56
//        Pas de   (Sms)   à écrire : la variable   sms   est déjà prête !
//     6. Pareil avec   if (message is Email email)   => affiche      -> Email à bob@mail.be
//     7. Avant le foreach, crée une liste vide   List<Sms> lesSms = [];
//        Dans le   if   des SMS, ajoute le sms dedans. Après le foreach, affiche combien il y a de SMS.
//     8. Question en commentaire : compare avec l'exo 04. Qu'est-ce que   is Sms sms   t'évite d'écrire ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 05 - Tester et caster en une fois : is avec une variable
//     │ Message de Alice
//     │    -> SMS du 0470 12 34 56
//     │ Message de Bob
//     │    -> Email à bob@mail.be
//     │ Message de Chloé
//     │    -> SMS du 0499 11 22 33
//     │ Nombre de SMS : 2
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     if (message is Sms sms)   se lit : « si le message EST UN Sms, appelle-le   sms   et entre dans le if »
//     Le nombre d'éléments d'une liste :   lesSms.Count
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Polymorphisme05;

Console.WriteLine("EXO 05 - Tester et caster en une fois : is avec une variable");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

