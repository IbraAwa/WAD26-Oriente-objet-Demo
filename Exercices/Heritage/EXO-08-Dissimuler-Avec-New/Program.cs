// ===================================================================================
//  EXO 08 — Dissimuler avec new (et son danger)
//  Exercices · L'héritage
// ===================================================================================
//
//  🎯 OBJECTIF
//     Cacher une méthode du parent avec   new,   puis voir le piège : quand l'objet est rangé
//     dans une variable du parent, c'est la méthode du PARENT qui est appelée.
//     Avec override, ça n'arrive pas.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « L'héritage » > « Dissimulation de méthodes »
//        et « Danger de la dissimulation »
//     Démo : Demo05.Heritage/Steps/05.DissimulerUneMethode.cs, 06.DangerDeLaDissimulation.cs et Models/PoissonRouge.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Oiseau   avec   Nom   (string) et deux méthodes :
//           Voler()   (SANS virtual)          qui affiche   Pingu s'envole
//           Crier()   (AVEC virtual)          qui affiche   Pingu fait cui cui
//     2. Crée une classe   Pingouin   qui hérite d'Oiseau, avec   public void Voler()   qui affiche   Pingu ne vole pas, il nage
//        Ça compile, mais Visual Studio souligne Voler(). Note le code de l'AVERTISSEMENT en commentaire.
//     3. Ajoute   new   :   public new void Voler()   => l'avertissement disparaît.
//     4. Dans Pingouin, redéfinis Crier() avec   override   :   Pingu fait couac
//     5. Crée   Pingouin pingouin = new Pingouin { Nom = "Pingu" };   et appelle Voler() puis Crier().
//     6. Crée   Oiseau oiseau = new Pingouin { Nom = "Pingu" };   (un pingouin rangé dans une variable Oiseau)
//        et appelle Voler() puis Crier().
//     7. Question en commentaire : pour   oiseau,   laquelle des deux méthodes est repassée chez le parent ? Pourquoi ?
//     8. Question en commentaire : alors, new ou override ? Et quand est-ce qu'on n'a pas le choix ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 08 - Dissimuler avec new (et son danger)
//     │ Pingouin dans une variable Pingouin :
//     │ Pingu ne vole pas, il nage
//     │ Pingu fait couac
//     │
//     │ Pingouin dans une variable Oiseau :
//     │ Pingu s'envole
//     │ Pingu fait couac
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Un pingouin EST UN oiseau => on a le droit de le ranger dans une variable Oiseau.
//     Regarde bien : Voler() a   new,   Crier() a   override.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Heritage08;

Console.WriteLine("EXO 08 - Dissimuler avec new (et son danger)");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

