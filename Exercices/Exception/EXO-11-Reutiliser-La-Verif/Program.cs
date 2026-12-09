// ===================================================================================
//  EXO 11 — Réutiliser la vérif dans une méthode publique
//  Exercices · Les exceptions
// ===================================================================================
//
//  🎯 OBJECTIF
//     Voir l'avantage des méthodes Insert : on veut pouvoir changer le titre d'un livre,
//     sans recopier la vérif. La méthode publique rappelle juste la méthode privée.
//     La règle reste écrite UNE seule fois.
//
//  📖 OÙ REGARDER
//     Démo : Demo09.Exception/Models/Personne.cs (le commentaire « si un jour j'ajoute une méthode ChangerEmail() »)
//            Demo02.ClassesEtProprietes/Models/VoiturePrivate.cs (la méthode Immatriculer)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Recrée la classe   Livre   de l'exo 10 (Titre, Pages, InsertTitre, InsertPages, constructeur)
//     2. Ajoute une méthode   public void ChangerTitre(string titre)   qui appelle juste   InsertTitre(titre)
//     3. Sous la ligne ↓↓↓ : crée   Livre livre = new Livre("Dune", 412);   et affiche   Titre : Dune
//     4. Dans un   try   :   livre.ChangerTitre("");
//        catch (ArgumentException ex)   =>   Refusé :   suivi de   ex.Message
//        Après le try catch, affiche à nouveau   Titre :   suivi du titre
//     5. Pareil avec   livre.ChangerTitre("Le Messie de Dune");   puis réaffiche le titre
//     6. Question en commentaire : après le refus, pourquoi le titre est toujours   Dune   ?
//     7. Question en commentaire : si demain un titre doit faire au moins 2 lettres,
//        combien d'endroits tu dois modifier ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 11 - Réutiliser la vérif
//     │ Titre : Dune
//     │ Refusé : The value cannot be an empty string or composed entirely of whitespace. (Parameter 'titre')
//     │ Titre : Dune
//     │ Titre : Le Messie de Dune
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Dans InsertTitre, la vérif est AVANT   Titre = titre; . Que se passe-t-il quand elle lance l'exception ?
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exception11;

Console.WriteLine("EXO 11 - Réutiliser la vérif");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

