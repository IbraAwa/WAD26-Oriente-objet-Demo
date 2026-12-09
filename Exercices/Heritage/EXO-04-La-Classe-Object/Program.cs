// ===================================================================================
//  EXO 04 — object : la classe de base universelle
//  Exercices · L'héritage
// ===================================================================================
//
//  🎯 OBJECTIF
//     Voir qu'une classe qui n'hérite de personne hérite quand même de   object,
//     et utiliser les méthodes qu'elle nous donne : ToString(), GetType(), Equals().
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « L'héritage » > « Classe de base universelle »
//     Démo : Demo05.Heritage/Steps/03.ClasseDeBaseUniverselle.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Livre   avec   Titre   (string) et   Auteur   (string). Pas de   :   !
//     2. Crée   livre1   (Le Petit Prince, Saint-Exupéry) et affiche   livre1.ToString()
//        Question en commentaire : on n'a jamais écrit ToString()... elle vient d'où ?
//     3. Affiche   Type :   suivi de   livre1.GetType().Name
//     4. Crée   livre2   avec EXACTEMENT les mêmes valeurs que livre1.
//        Affiche   livre1 Equals livre2 :   suivi de   livre1.Equals(livre2)
//        Question : pourquoi False alors que c'est le même titre et le même auteur ?
//     5. Crée   Livre livre3 = livre1;   et affiche   livre1 Equals livre3 :   suivi de   livre1.Equals(livre3)
//        Question : pourquoi True cette fois ?
//     6. Dans ta classe, écris   internal class Livre : object   puis relance.
//        Question : qu'est-ce que ça change ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 04 - object : la classe de base universelle
//     │ Heritage04.Livre
//     │ Type : Livre
//     │ livre1 Equals livre2 : False
//     │ livre1 Equals livre3 : True
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Par défaut, Equals() compare les RÉFÉRENCES (l'adresse dans la mémoire), comme == entre deux objets.
//     Combien de   new   pour livre1 et livre2 ? Et pour livre3 ?
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Heritage04;

Console.WriteLine("EXO 04 - object : la classe de base universelle");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

