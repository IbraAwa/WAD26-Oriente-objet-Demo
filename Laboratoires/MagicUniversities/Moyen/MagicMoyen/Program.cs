// ##################################################################################################################
// ⚠️⚠️⚠️  ATTENTION  ⚠️⚠️⚠️
//
// 1. Ce projet est rangé par MÉTIER : chaque dossier porte le nom d'une partie de l'école
//    (Sections, Magies, Maisons, Personnes, Ecoles), avec dedans TOUT ce qui la concerne : classes, interfaces, enum, exceptions.
//    → on appelle ça une organisation PAR FONCTIONNALITÉ (en anglais : « package by feature » ou « vertical slice »).
//    C'est ma façon préférée de ranger un projet.
//
// 2. Dans le niveau FACILE, c'était rangé de façon TECHNIQUE (Entities, Enums, Interfaces, Exceptions).
//    → on appelle ça une organisation PAR COUCHE TECHNIQUE (en anglais : « package by layer »).
//
// ❓ Pourquoi ce rangement ? Avantages, inconvénients, et en entreprise ? → 📖 Documentations/ORGANISATION.md, Q2
// ##################################################################################################################

using MagicMoyen;
using MagicMoyen.Ecoles;
using MagicMoyen.Magies;
using MagicMoyen.Magies.Potions;
using MagicMoyen.Maisons;
using MagicMoyen.Personnes;
using MagicMoyen.Personnes.Eleves;
using MagicMoyen.Personnes.Professeurs;
using MagicMoyen.Sections;

Ecole ecole = Donnees.CreerEcole();

int choix;
do
{
    Console.Clear();
    AfficherMenu(ecole);
    choix = DemanderEntier("Ton choix : ", 0, 14);
    Console.WriteLine();

    // ❓ Pourquoi un seul try / catch, autour du switch ? → 📖 Documentations/Program.md, Q1
    try
    {
        switch (choix)
        {
            case 1: AfficherPresentation(ecole); break;
            case 2: AfficherMaisons(ecole); break;
            case 3: AfficherProfesseurs(ecole); break;
            case 4: AfficherEleves(ecole); break;
            case 5: AfficherSections(ecole); break;
            case 6: AfficherGrimoire(ecole); break;
            case 7: InscrireEleve(ecole); break;
            case 8: EngagerEnseignant(ecole); break;
            case 9: EncoderNote(ecole); break;
            case 10: ApprendreMagie(ecole); break;
            case 11: UtiliserPotion(ecole); break;
            case 12: AfficherBulletin(ecole); break;
            case 13: PasserAnneeSuivante(ecole); break;
            case 14: AfficherStatistiques(ecole); break;
            case 0: Console.WriteLine("Au revoir et que la magie soit avec toi !"); break;
        }
    }
    // ❓ Pourquoi l'ordre des catch compte ? → 📖 Documentations/Program.md, Q2
    catch (EcoleException ex)
    {
        Console.WriteLine($"[RÈGLE DE L'ÉCOLE] {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"[IMPOSSIBLE] {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"[DONNÉE INVALIDE] {ex.Message}");
    }
    catch(Exception ex)
    {
        Console.WriteLine($"[NON GERER] {ex.Message}");
    }

    if (choix != 0)
    {
        Console.WriteLine();
        Console.WriteLine("Appuie sur une touche pour revenir au menu...");
        Console.ReadKey();
    }
}
while (choix != 0);


// ❓ Pourquoi toutes ces méthodes sont static, et tout en bas ? → 📖 Documentations/Program.md, Q5

// ---------- le menu ----------

static void AfficherMenu(Ecole ecole)
{
    Console.WriteLine($"===== {ecole.Nom.ToUpper()} =====");
    Console.WriteLine("1. Présentation de l'école");
    Console.WriteLine("2. Les maisons");
    Console.WriteLine("3. Les professeurs");
    Console.WriteLine("4. Les élèves");
    Console.WriteLine("5. Les sections");
    Console.WriteLine("6. Le grimoire");
    Console.WriteLine("7. Inscrire un élève");
    Console.WriteLine("8. Engager un enseignant");
    Console.WriteLine("9. Encoder une note");
    Console.WriteLine("10. Apprendre un sort ou une potion");
    Console.WriteLine("11. Utiliser une potion");
    Console.WriteLine("12. Bulletin d'un élève");
    Console.WriteLine("13. Passage en année supérieure");
    Console.WriteLine("14. Statistiques");
    Console.WriteLine("0. Quitter");
}

// ---------- voir l'école (choix 1 à 6) ----------

static void AfficherPresentation(Ecole ecole)
{
    Console.WriteLine($"{ecole.Nom}, fondée en {ecole.AnneeFondation} (il y a {ecole.Anciennete} ans)");
    Console.WriteLine($"Direction  : {ecole.Directeur.Prenom} {ecole.Directeur.Nom}, depuis {ecole.Directeur.AnneesDeDirection} an(s)");
    Console.WriteLine($"Maisons    : {ecole.Maisons.Length}");
    Console.WriteLine($"Professeurs: {ecole.NombreProfesseurs}");
    Console.WriteLine($"Élèves     : {ecole.NombreEleves}");
    Console.WriteLine($"Sections   : {ecole.Sections.Length}");
    Console.WriteLine($"Grimoire   : {ecole.Grimoire.Length} sorts et potions");
}

// ❓ Pourquoi on affiche i + 1 ? → 📖 Documentations/Program.md, Q8
static void AfficherMaisons(Ecole ecole)
{
    Console.WriteLine("===== MAISONS =====");
    Maison[] maisons = ecole.Maisons;

    for (int i = 0; i < maisons.Length; i++)
        Console.WriteLine($"{i + 1}. {maisons[i]} ({ecole.CompterEleves(maisons[i])} élève(s))");
}

static void AfficherProfesseurs(Ecole ecole)
{
    Console.WriteLine("===== PROFESSEURS =====");

    foreach (Professeur professeur in ecole.Professeurs)
        Console.WriteLine($"{professeur} | magie : {ecole.CalculerPourcentageConnu(professeur):N0} %");
}

static void AfficherEleves(Ecole ecole)
{
    Console.WriteLine("===== ÉLÈVES =====");

    foreach (Eleve eleve in ecole.Eleves)
        Console.WriteLine($"{eleve} | magie : {ecole.CalculerPourcentageConnu(eleve):N0} %");
}

static void AfficherSections(Ecole ecole)
{
    Console.WriteLine("===== SECTIONS =====");
    Section[] sections = ecole.Sections;

    for (int i = 0; i < sections.Length; i++)
        Console.WriteLine($"{i + 1}. {sections[i]}");
}

static void AfficherGrimoire(Ecole ecole)
{
    Console.WriteLine("===== GRIMOIRE =====");
    Magie[] grimoire = ecole.Grimoire;

    for (int i = 0; i < grimoire.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {grimoire[i]}");

        if (grimoire[i] is Potion potion)
            Console.WriteLine($"     {DecrirePotion(potion)}");
    }
}

static string DecrirePotion(Potion potion)
{
    string description = "";

    if (potion is IBuvable)
        description += "buvable ";

    if (potion is IJetable)
        description += "jetable ";

    if (potion is IBienfaisante bienfaisante)
        description += $"| donne : {bienfaisante.Bonus} ";

    if (potion is IMalfaisante malfaisante)
        description += $"| retire : {malfaisante.Malus} ";

    return description.Trim();
}

// ---------- choisir ----------

static Section ChoisirSection(Ecole ecole)
{
    AfficherSections(ecole);
    Section[] sections = ecole.Sections;
    int numero = DemanderEntier("Numéro de la section : ", 1, sections.Length);

    return sections[numero - 1];
}

static Maison ChoisirMaison(Ecole ecole)
{
    AfficherMaisons(ecole);
    Maison[] maisons = ecole.Maisons;
    int numero = DemanderEntier("Numéro de la maison : ", 1, maisons.Length);

    return maisons[numero - 1];
}

static Magie ChoisirMagie(Ecole ecole)
{
    AfficherGrimoire(ecole);
    Magie[] grimoire = ecole.Grimoire;
    int numero = DemanderEntier("Numéro dans le grimoire : ", 1, grimoire.Length);

    return grimoire[numero - 1];
}

// ❓ Pourquoi tester Connait() avant d'appeler Apprendre() ? → 📖 Documentations/Program.md, Q6
static void ApprendreDesMagies(Ecole ecole, Personne personne)
{
    AfficherGrimoire(ecole);
    Magie[] grimoire = ecole.Grimoire;
    int numero = DemanderEntier("Numéro d'un sort ou d'une potion qu'il/elle connaît (0 pour terminer) : ", 0, grimoire.Length);

    while (numero != 0)
    {
        Magie magie = grimoire[numero - 1];

        if (personne.Connait(magie))
        {
            Console.WriteLine($"{magie.Nom} : déjà connu.");
        }
        else
        {
            personne.Apprendre(magie);
            Console.WriteLine($"{magie.Nom} : ajouté.");
        }

        numero = DemanderEntier("Numéro suivant (0 pour terminer) : ", 0, grimoire.Length);
    }
}

// ---------- les actions (choix 7 à 14) ----------

// ❓ Pourquoi pas de try / catch ici ? → 📖 Documentations/Program.md, Q3
static void InscrireEleve(Ecole ecole)
{
    Console.WriteLine("===== INSCRIRE UN ÉLÈVE =====");
    string matricule = DemanderTexte("Matricule (ex : E-006) : ");
    string prenom = DemanderTexte("Prénom : ");
    string nom = DemanderTexte("Nom : ");
    DateTime dateNaissance = DemanderDate("Date de naissance (jj/mm/aaaa) : ");
    int annee = DemanderEntier("Année (1 à 7) : ", 1, 7);
    Maison maison = ChoisirMaison(ecole);

    Eleve eleve = Eleve.Creer(matricule, nom, prenom, dateNaissance, annee, maison);
    ApprendreDesMagies(ecole, eleve);
    ecole.InscrireEleve(eleve);

    Console.WriteLine($"Bienvenue à {eleve.Prenom} {eleve.Nom} dans la maison {maison.Nom} ! Matricule : {eleve.Matricule}");
}

static void EngagerEnseignant(Ecole ecole)
{
    Console.WriteLine("===== ENGAGER UN ENSEIGNANT =====");
    string matricule = DemanderTexte("Matricule (ex : P-006) : ");
    string prenom = DemanderTexte("Prénom : ");
    string nom = DemanderTexte("Nom : ");
    DateTime dateNaissance = DemanderDate("Date de naissance (jj/mm/aaaa) : ");
    DateTime dateDebutCarriere = DemanderDate("Début de carrière (jj/mm/aaaa) : ");
    Section section = ChoisirSection(ecole);

    Enseignant enseignant = Enseignant.Creer(matricule, nom, prenom, dateNaissance, dateDebutCarriere, section);
    ApprendreDesMagies(ecole, enseignant);
    ecole.EngagerProfesseur(enseignant);

    Console.WriteLine($"{enseignant.Prenom} {enseignant.Nom} rejoint l'équipe en {section.Nom} !");
}

static void EncoderNote(Ecole ecole)
{
    Console.WriteLine("===== ENCODER UNE NOTE =====");
    string matriculeProfesseur = DemanderTexte("Matricule de l'enseignant : ");
    string matriculeEleve = DemanderTexte("Matricule de l'élève : ");
    DateTime dateExamen = DemanderDate("Date de l'examen (jj/mm/aaaa) : ");
    string sujet = DemanderTexte("Sujet de l'examen : ");
    double sur = DemanderDouble("Sur combien : ");
    double valeur = DemanderDouble("Note obtenue : ");

    Note note = ecole.EncoderNote(matriculeProfesseur, matriculeEleve, dateExamen, sujet, valeur, sur);

    Console.WriteLine($"Note encodée : {note}");
}

static void ApprendreMagie(Ecole ecole)
{
    Console.WriteLine("===== APPRENDRE UN SORT OU UNE POTION =====");
    string matricule = DemanderTexte("Matricule : ");
    Personne personne = ecole[matricule];
    Magie magie = ChoisirMagie(ecole);

    personne.Apprendre(magie);

    Console.WriteLine($"{personne.Prenom} {personne.Nom} connaît maintenant {magie.Nom} ({ecole.CalculerPourcentageConnu(personne):N0} % du grimoire).");
}

// ❓ potion is IBuvable buvable && potion is IJetable jetable : comment ça marche ? → 📖 Documentations/Program.md, Q7
static void UtiliserPotion(Ecole ecole)
{
    Console.WriteLine("===== UTILISER UNE POTION =====");
    Magie magie = ChoisirMagie(ecole);

    if (magie is not Potion potion)
    {
        Console.WriteLine($"{magie.Nom} n'est pas une potion.");
        return;
    }

    if (potion is IBuvable buvable && potion is IJetable jetable)
    {
        int geste = DemanderEntier("1. La boire   2. La lancer : ", 1, 2);

        if (geste == 1)
            Console.WriteLine(buvable.Boire());
        else
            Console.WriteLine(jetable.Lancer());
    }
    else if (potion is IBuvable seulementBuvable)
    {
        Console.WriteLine(seulementBuvable.Boire());
    }
    else if (potion is IJetable seulementJetable)
    {
        Console.WriteLine(seulementJetable.Lancer());
    }
}

static void AfficherBulletin(Ecole ecole)
{
    string matricule = DemanderTexte("Matricule de l'élève : ");
    Personne personne = ecole[matricule];

    if (personne is not Eleve eleve)
    {
        Console.WriteLine($"{personne.Prenom} {personne.Nom} n'est pas un élève : pas de bulletin.");
        return;
    }

    Console.WriteLine($"===== BULLETIN DE {eleve.Prenom.ToUpper()} {eleve.Nom.ToUpper()} =====");
    Console.WriteLine(eleve);
    Console.WriteLine($"Sorts et potions : {eleve.NombreDeMagies} ({ecole.CalculerPourcentageConnu(eleve):N0} % du grimoire, minimum {eleve.PourcentageMagieMinimum} %)");

    if (eleve.NombreDeNotes == 0)
    {
        Console.WriteLine("Aucune note pour le moment.");
        return;
    }

    Console.WriteLine("------------------------");
    foreach (Note note in eleve.Notes)
        Console.WriteLine(note);

    Console.WriteLine("------------------------");
    foreach (Section section in ecole.Sections)
    {
        double moyenneSection = eleve.CalculerMoyenne(section);

        if (moyenneSection > 0)
            Console.WriteLine($"{section.Nom} : {moyenneSection:N1}/20");
    }

    Console.WriteLine("------------------------");
    Console.WriteLine($"Moyenne générale : {eleve.CalculerMoyenne():N1}/20");
}

static void PasserAnneeSuivante(Ecole ecole)
{
    string matricule = DemanderTexte("Matricule de l'élève : ");
    Eleve eleve = ecole.FairePasserAnneeSuivante(matricule);

    Console.WriteLine($"Bravo {eleve.Prenom} ! Tu passes en {eleve.Annee}e année.");
}

static void AfficherStatistiques(Ecole ecole)
{
    Console.WriteLine("===== STATISTIQUES =====");

    foreach (Section section in ecole.Sections)
    {
        double moyenne = ecole.CalculerMoyenne(section);

        if (moyenne == 0)
            Console.WriteLine($"{section.Nom} : aucune note");
        else
            Console.WriteLine($"{section.Nom} : {moyenne:N1}/20 de moyenne");
    }

    Console.WriteLine("------------------------");

    Eleve meilleur = ecole.TrouverMeilleurEleve();
    if (meilleur == null)
        Console.WriteLine("Meilleur élève : aucun élève n'a de note.");
    else
        Console.WriteLine($"Meilleur élève : {meilleur.Prenom} {meilleur.Nom} ({meilleur.CalculerMoyenne():N1}/20)");

    Professeur experimente = ecole.TrouverProfesseurLePlusExperimente();
    Console.WriteLine($"Professeur le plus expérimenté : {experimente.Prenom} {experimente.Nom} ({experimente.AnneesDeProfessorat} ans)");
}

// ---------- les saisies ----------

// ❓ Ces méthodes ne vérifient que le format : et les règles ? → 📖 Documentations/Program.md, Q4
static string DemanderTexte(string question)
{
    Console.Write(question);
    string texte = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(texte))
    {
        Console.Write("Ce champ est obligatoire, recommence : ");
        texte = Console.ReadLine();
    }

    return texte;
}

static int DemanderEntier(string question, int min, int max)
{
    Console.Write(question);
    int nombre;

    while (!int.TryParse(Console.ReadLine(), out nombre) || nombre < min || nombre > max)
        Console.Write($"Tape un nombre entre {min} et {max} : ");

    return nombre;
}

static double DemanderDouble(string question)
{
    Console.Write(question);
    double nombre;

    while (!double.TryParse(Console.ReadLine(), out nombre))
        Console.Write("Tape un nombre (ex : 12,5) : ");

    return nombre;
}

static DateTime DemanderDate(string question)
{
    Console.Write(question);
    DateTime date;

    while (!DateTime.TryParse(Console.ReadLine(), out date))
        Console.Write("Date invalide, format jj/mm/aaaa : ");

    return date;
}
