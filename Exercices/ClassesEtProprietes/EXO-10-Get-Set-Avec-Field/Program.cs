// ===================================================================================
//  EXO 10 — get et set avec field (nouvelle méthode) : on met tout ensemble
//  Exercices · Classes et propriétés
// ===================================================================================
//
//  🎯 OBJECTIF
//     Utiliser field (C# 14) à la place de la variable _xxx, et mettre ensemble tout ce qu'on a vu :
//     constructeur, { get; }, set qui vérifie, méthode.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Propriétés »
//     Démo : Demo02.ClassesEtProprietes/Steps/06.GetSetNouvelleMethode.cs
//            et Models/VoiturePrivate.cs (Marque)
//     Exos 06 à 09
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Produit   avec   Code   (string) en   { get; }, donné par le constructeur.
//     2. Ajoute   Nom   (string) avec   field   : si le nom est vide => throw new Exception("Le nom est vide")
//     3. Ajoute   Prix   (decimal) avec   field   : si le prix est négatif
//        => throw new Exception("Le prix ne peut pas être négatif")
//     4. Ajoute une méthode   Afficher()   qui affiche   [P001] Pomme : 0,50 EUR
//     5. Crée   pomme   (code P001, Pomme, 0.50) et affiche-la avec ta méthode.
//     6. Dans un   try / catch, crée un produit P002 avec un nom vide   ""   et un prix de 1.
//     7. Dans un AUTRE   try / catch, crée un produit P003   Pain   avec un prix de   -2.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 10 - get et set avec field (nouvelle méthode) : on met tout ensemble
//     │ [P001] Pomme : 0,50 EUR
//     │ Erreur : Le nom est vide
//     │ Erreur : Le prix ne peut pas être négatif
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Avec field plus besoin de la variable _nom : field c'est la variable cachée que C# crée pour nous.
//        get;
//        set { ... field = value; }
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Classe10;

Console.WriteLine("EXO 10 - get et set avec field (nouvelle méthode) : on met tout ensemble");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

