// ===================================================================================
//  EXO 01 — Héritage simple : le :
//  Exercices · L'héritage
// ===================================================================================
//
//  🎯 OBJECTIF
//     Faire hériter une classe d'une autre avec le   :   et voir que l'enfant
//     récupère les propriétés du parent sans les réécrire.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « L'héritage » > « Héritage simple »
//     Démo : Demo05.Heritage/Steps/01.HeritageSimple.cs, Models/Animal.cs et Models/PoissonRouge.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Vehicule   avec   Marque   (string) et   VitesseMax   (int).
//     2. Crée une classe   Voiture   qui hérite de Vehicule :   internal class Voiture : Vehicule
//        Ajoute-lui UNE seule propriété :   NombrePortes   (int).
//     3. Crée   voiture   (Peugeot, 180, 5 portes) en remplissant les 3 propriétés entre les accolades.
//     4. Affiche la marque, la vitesse max et le nombre de portes.
//     5. Question en commentaire : Marque on ne l'a jamais écrite dans Voiture... elle vient d'où ?
//     6. Essaie   Vehicule vehicule = new Vehicule { NombrePortes = 3 };
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire (Ctrl+K puis Ctrl+C).
//        Pourquoi un Vehicule n'a pas de NombrePortes ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 01 - Héritage simple : le :
//     │ Marque : Peugeot
//     │ Vitesse max : 180 km/h
//     │ Nombre de portes : 5
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Le   :   tu peux le lire « est un » => une voiture EST UN véhicule.
//     Mais l'inverse est faux : un véhicule c'est pas forcément une voiture (une moto ?).
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Heritage01;

Console.WriteLine("EXO 01 - Héritage simple : le :");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

