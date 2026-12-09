// ===================================================================================
//  EXO 06 — private set et le constructeur
//  Exercices · Classes et propriétés
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une propriété que tout le monde peut lire, mais que seule la classe peut modifier.
//     Et la donner au moment du new grâce au constructeur.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : les parties « Propriétés » et « Constructeur »
//     Démo : Demo02.ClassesEtProprietes/Steps/04.ConstructeurOuMethode.cs et Models/VoiturePrivate.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Etudiant   avec   Matricule   (string) en   { get; private set; }
//        et   Nom   (string) en simple   { get; set; }.
//     2. Ajoute un constructeur qui reçoit le matricule et le met dans la propriété Matricule.
//     3. Crée   etudiant   avec   new Etudiant("E001") { Nom = "Léa" }   et affiche-le.
//     4. Essaie   new Etudiant("E002") { Matricule = "E003", Nom = "Tom" }
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire.
//     5. Essaie   new Etudiant { Nom = "Tom" }   (sans matricule entre parenthèses).
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 06 - private set et le constructeur
//     │ Étudiant E001 : Léa
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Le constructeur c'est la méthode appelée quand on fait new :
//     même nom que la classe et pas de type de retour   =>   public Etudiant(string matricule)
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Classe06;

Console.WriteLine("EXO 06 - private set et le constructeur");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

