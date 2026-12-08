// ===================================================================================
//  EXO 03 — Une liste du parent, et le bon override qui s'exécute
//  Exercices · Le polymorphisme
// ===================================================================================
//
//  🎯 OBJECTIF
//     Mettre des enfants différents dans UNE seule   List<Boisson>,   faire un foreach,
//     et voir que chaque objet appelle SA version de la méthode (son override).
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Le polymorphisme » > « Introduction »
//     Démo : Demo06.Polymorphisme/Program.cs (la   List<Person> people   et le foreach)
//        et Models/Person.cs, Student.cs, Teacher.cs (chacun a son override de ToString)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Boisson   avec   Nom   (string)
//        et une méthode   public virtual void Servir()   qui affiche   Eau -> dans un verre
//     2. Crée une classe   Cafe   qui hérite de Boisson et redéfinit Servir() :   Expresso -> dans une tasse bien chaude
//     3. Crée une classe   Jus    qui hérite de Boisson et redéfinit Servir() :   Jus d'orange -> avec des glaçons
//     4. Crée une classe   Eau    qui hérite de Boisson, SANS redéfinir Servir().
//     5. Crée une   List<Boisson> commande   avec dedans : un Cafe (Expresso), un Jus (Jus d'orange) et une Eau (Eau).
//     6. Ajoute un 4e élément avec   commande.Add(...)   : un Cafe (Cappuccino).
//     7. Fais un   foreach (Boisson boisson in commande)   et appelle   boisson.Servir()
//     8. Question en commentaire : la variable   boisson   est de type Boisson pour les 4...
//        alors pourquoi on ne voit pas 4 fois le même message ?
//     9. Question en commentaire : si demain on crée une classe   The,   faut-il changer le foreach ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 03 - Une liste du parent, et le bon override qui s'exécute
//     │ Expresso -> dans une tasse bien chaude
//     │ Jus d'orange -> avec des glaçons
//     │ Eau -> dans un verre
//     │ Cappuccino -> dans une tasse bien chaude
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Une liste de Boisson peut contenir n'importe quel enfant de Boisson (un café EST UNE boisson).
//     Pour remplir la liste d'un coup, regarde comment est faite   people   dans la démo :   [ new ..., new ... ]
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Polymorphisme03;

Console.WriteLine("EXO 03 - Une liste du parent, et le bon override qui s'exécute");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

