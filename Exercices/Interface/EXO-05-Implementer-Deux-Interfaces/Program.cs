// ===================================================================================
//  EXO 05 — Implémenter deux interfaces : la virgule
//  Exercices · Les interfaces
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une classe peut signer PLUSIEURS contrats, séparés par une virgule :
//        internal class Smartphone : IAppeler, IPhotographier
//     Et chaque classe signe seulement les contrats dont elle a besoin.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Les interfaces »
//     Démo : Demo08.Interface/Models/Pingouin.cs (   Pingouin : Oiseau, IPlonger, IGlisser   )
//            et Steps/04.PlusieursInterfaces.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une interface   IAppeler          avec la méthode   void Appeler();
//     2. Crée une interface   IPhotographier    avec la méthode   void PrendrePhoto();
//     3. Crée une classe   Smartphone   qui implémente LES DEUX interfaces
//           Appeler()       =>   Le smartphone appelle maman
//           PrendrePhoto()  =>   Clic ! Le smartphone prend une photo
//     4. Crée une classe   TelephoneFixe   qui implémente SEULEMENT IAppeler
//           Appeler()       =>   Le téléphone fixe appelle mamie
//     5. Crée un smartphone et un téléphone fixe. Appelle tout ce qu'ils savent faire.
//        Essaie   telephoneFixe.PrendrePhoto();   Note le code de l'erreur, puis mets la ligne en commentaire.
//     6. Question en commentaire : pourquoi ne pas avoir fait UNE grosse interface   ITelephone
//        avec   Appeler()   ET   PrendrePhoto()   dedans ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 05 - Implémenter deux interfaces
//     │ Le smartphone appelle maman
//     │ Clic ! Le smartphone prend une photo
//     │ Le téléphone fixe appelle mamie
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Une interface = un comportement. Petites interfaces => chaque classe prend juste ce qu'il lui faut.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Interface05;

Console.WriteLine("EXO 05 - Implémenter deux interfaces");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

