// ##################################################################################################################
// ⚠️⚠️⚠️  ATTENTION  ⚠️⚠️⚠️
//
// 1. Ce projet est rangé par MÉTIER : chaque dossier porte le nom d'une partie du jeu
//    (Des, Personnages, Combats, Forets), avec dedans TOUT ce qui la concerne : classes, interfaces, enum.
//    → on appelle ça une organisation PAR FONCTIONNALITÉ (en anglais : « package by feature » ou « vertical slice »).
//    C'est ma façon préférée de ranger un projet.
//
// 2. L'autre façon, c'est de ranger de façon TECHNIQUE (Entities, Enums, Interfaces, Exceptions).
//    → on appelle ça une organisation PAR COUCHE TECHNIQUE (en anglais : « package by layer »).
//
// ❓ Pourquoi ce rangement ? Avantages, inconvénients, et en entreprise ? → 📖 Documentations/ORGANISATION.md, Q2
// ##################################################################################################################

using HeroesVsMonster.Combats;
using HeroesVsMonster.Forets;
using HeroesVsMonster.Personnages.Heros;
using HeroesVsMonster.Personnages.Monstres;

Console.WriteLine("Bienvenue dans la forêt de Shorewood, au pays de Stormwall !");
Heros heros = CreerHeros();

int choix;
do
{
    Console.Clear();
    AfficherMenu(heros);
    choix = DemanderEntier("Ton choix : ", 0, 4);
    Console.WriteLine();

    // ❓ Pourquoi un seul try / catch, et pas de catch pour nos propres exceptions ? → 📖 Documentations/Program.md, Q1
    try
    {
        switch (choix)
        {
            case 1: Console.WriteLine(heros); break;
            case 2: EnchainerLesCombats(heros); break;
            case 3: ExplorerLaForet(heros); break;
            case 4: heros = CreerHeros(); break;
            case 0: Console.WriteLine("Au revoir, et que tes lames restent affûtées !"); break;
        }
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"[IMPOSSIBLE] {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"[DONNÉE INVALIDE] {ex.Message}");
    }
    catch (Exception ex)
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


// ---------- le menu ----------

static void AfficherMenu(Heros heros)
{
    Console.WriteLine("===== LA FORÊT DE SHOREWOOD =====");
    Console.WriteLine($"Ton héros : {heros}");
    Console.WriteLine();
    Console.WriteLine("1. Voir mon héros");
    Console.WriteLine("2. Affronter les monstres un par un");
    Console.WriteLine($"3. Explorer la forêt ({Foret.Taille} x {Foret.Taille}, 10 monstres cachés)");
    Console.WriteLine("4. Créer un nouveau héros");
    Console.WriteLine("0. Quitter");
}

// ❓ Pourquoi le héros est déclaré avec le type Heros, alors qu'on crée un Humain ou un Nain ? → 📖 Documentations/Program.md, Q2
static Heros CreerHeros()
{
    Console.WriteLine("===== NOUVEAU HÉROS =====");
    string nom = DemanderTexte("Son nom : ");
    int race = DemanderEntier("1. Humain (+1 For, +1 End)   2. Nain (+2 End) : ", 1, 2);

    // le héros commence au milieu de la forêt
    int milieu = Foret.Taille / 2;

    Heros heros;
    if (race == 1)
        heros = Humain.Creer(nom, milieu, milieu);
    else
        heros = Nain.Creer(nom, milieu, milieu);

    Console.WriteLine($"Voici {heros}");
    return heros;
}

// ---------- l'exercice de base : un monstre après l'autre ----------

// ❓ Pourquoi la boucle while (!combat.EstTermine) est ici, et pas dans Combat ? → 📖 Documentations/Program.md, Q3
static void EnchainerLesCombats(Heros heros)
{
    int victoires = 0;
    bool continuer = true;

    while (heros.EstVivant && continuer)
    {
        Monstre monstre = Bestiaire.CreerMonstreAuHasard(0, 0);
        Combat combat = Combat.Creer(heros, monstre);

        Console.WriteLine();
        Console.WriteLine($"Un monstre surgit des fourrés : {monstre}");

        while (!combat.EstTermine)
            Console.WriteLine(combat.JouerTour());

        if (heros.EstVivant)
        {
            victoires++;
            Console.WriteLine(heros);
            continuer = DemanderEntier("1. Monstre suivant   0. Rentrer au village : ", 0, 1) == 1;
        }
    }

    Console.WriteLine();
    Console.WriteLine($"{heros.Nom} a vaincu {victoires} monstre(s) et a amassé {heros.Or} or et {heros.Cuir} cuir.");
}

// ---------- l'exercice supplémentaire : la forêt ----------

static void ExplorerLaForet(Heros heros)
{
    Foret foret = Foret.Creer(heros, 10);
    string message = "Des monstres se cachent quelque part... Avance prudemment.";

    while (!foret.EstTerminee)
    {
        Console.Clear();
        AfficherForet(foret);
        Console.WriteLine(message);

        int touche = DemanderDirection();
        if (touche == 0)
        {
            Console.WriteLine("Tu quittes la forêt.");
            return;
        }

        Direction direction = ConvertirEnDirection(touche);

        // ❓ Pourquoi demander PeutDeplacerHeros() avant DeplacerHeros() ? → 📖 Documentations/Foret.md, Q5
        if (!foret.PeutDeplacerHeros(direction))
        {
            message = "Tu ne peux pas sortir de la forêt !";
            continue;
        }

        Combat combat = foret.DeplacerHeros(direction);
        message = "";

        if (combat != null)
        {
            Console.Clear();
            AfficherForet(foret);
            Console.WriteLine($"Un monstre surgit : {combat.Monstre} !");

            while (!combat.EstTermine)
                Console.WriteLine(combat.JouerTour());

            Console.Write("Appuie sur Entrée pour continuer...");
            Console.ReadLine();
        }
    }

    Console.WriteLine();
    if (heros.EstVivant)
        Console.WriteLine($"Bravo {heros.Nom} ! La forêt de Shorewood est libérée de ses monstres.");
    else
        Console.WriteLine($"{heros.Nom} est tombé dans la forêt de Shorewood...");
}

// ❓ Pourquoi on demande chaque case à la forêt avec LireCase() ? → 📖 Documentations/Foret.md, Q7
static void AfficherForet(Foret foret)
{
    for (int y = 0; y < Foret.Taille; y++)
    {
        for (int x = 0; x < Foret.Taille; x++)
            Console.Write($"{foret.LireCase(x, y)} ");

        Console.WriteLine();
    }

    Console.WriteLine();
    Console.WriteLine(foret.Heros);
    Console.WriteLine($"Monstres encore cachés : {foret.NombreMonstresVivants}");
}

static Direction ConvertirEnDirection(int touche)
{
    switch (touche)
    {
        case 8: return Direction.Haut;
        case 2: return Direction.Bas;
        case 4: return Direction.Gauche;
        default: return Direction.Droite;
    }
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

// ❓ Pourquoi 8, 2, 4 et 6 ? → 📖 Documentations/Program.md, Q5
static int DemanderDirection()
{
    Console.Write("Ton déplacement (8 haut, 2 bas, 4 gauche, 6 droite, 0 quitter la forêt) : ");
    int touche;

    while (!int.TryParse(Console.ReadLine(), out touche) || (touche != 0 && touche != 2 && touche != 4 && touche != 6 && touche != 8))
        Console.Write("Tape 8, 2, 4, 6 ou 0 : ");

    return touche;
}
