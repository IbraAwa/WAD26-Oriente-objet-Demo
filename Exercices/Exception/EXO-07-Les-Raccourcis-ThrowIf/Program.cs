// ===================================================================================
//  EXO 07 — Les raccourcis ThrowIf
//  Exercices · Les exceptions
// ===================================================================================
//
//  🎯 OBJECTIF
//     Le   if   +   throw   ça marche, mais on l'écrit tout le temps.
//     C# a des raccourcis tout prêts : une ligne au lieu de quatre.
//
//  📖 OÙ REGARDER
//     Démo : Demo09.Exception/Steps/05.LesRaccourcisThrowIf.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Recopie ton code de l'exo 06 (les pseudos).
//        Remplace le   if   du pseudo vide par   ArgumentException.ThrowIfNullOrWhiteSpace(pseudo);
//        Garde le   if   du pseudo trop long (pas de raccourci tout prêt pour ça).
//     2. En dessous, crée un tableau   int[] ages = [25, -3, 130];
//     3. Fais un   foreach   sur les âges. Dedans, un   try   :
//           ArgumentOutOfRangeException.ThrowIfLessThan(age, 0);
//           ArgumentOutOfRangeException.ThrowIfGreaterThan(age, 120);
//           puis affiche   Âge accepté : 25
//     4. Ajoute un   catch (ArgumentOutOfRangeException ex)   qui affiche   Refusé :   suivi de   ex.Message
//     5. Question en commentaire : avec les raccourcis, qui écrit le message ? dans quelle langue ?
//        Qu'est-ce qu'il y a en plus dedans, entre parenthèses ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 07 - Les raccourcis ThrowIf
//     │ Bienvenue Neo
//     │ Refusé : The value cannot be an empty string or composed entirely of whitespace. (Parameter 'pseudo')
//     │ Bienvenue Trinity
//     │ Refusé : le pseudo est trop long (10 max)
//     │ Âge accepté : 25
//     │ Refusé : age ('-3') must be greater than or equal to '0'. (Parameter 'age')
//     │ Actual value was -3.
//     │ Refusé : age ('130') must be less than or equal to '120'. (Parameter 'age')
//     │ Actual value was 130.
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     ThrowIfLessThan(age, 0)   veut dire   « lance une exception si age est plus petit que 0 »
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exception07;

Console.WriteLine("EXO 07 - Les raccourcis ThrowIf");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

