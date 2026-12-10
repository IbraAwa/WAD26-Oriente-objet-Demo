using MagicMoyen.Ecoles;
using MagicMoyen.Magies;
using MagicMoyen.Magies.Potions;
using MagicMoyen.Maisons;
using MagicMoyen.Personnes;
using MagicMoyen.Personnes.Eleves;
using MagicMoyen.Personnes.Professeurs;
using MagicMoyen.Sections;

namespace MagicMoyen;

// ❓ Pourquoi une classe static ? → 📖 Documentations/Donnees.md, Q1
// ❓ Le programme plante au lancement : pourquoi ? → 📖 Documentations/Donnees.md, Q4
internal static class Donnees
{
    // ❓ Pourquoi l'ordre de création compte ? → 📖 Documentations/Donnees.md, Q3
    public static Ecole CreerEcole()
    {
        // 1. le grimoire
        Sort levitation = Sort.Creer("Lévitation", "Fait flotter un objet dans les airs", "Aerolevis");
        Sort bouclier = Sort.Creer("Bouclier", "Crée un mur invisible qui arrête les sorts", "Protegis Murum");
        Sort lumiere = Sort.Creer("Lumière", "Allume une petite flamme au bout de la baguette", "Luxara");
        Sort desarmement = Sort.Creer("Désarmement", "Fait sauter la baguette des mains de l'adversaire", "Expulsar");
        Sort silence = Sort.Creer("Silence", "Rend muet celui qui parle trop", "Tacetis");
        Elixir soin = Elixir.Creer("Élixir de soin", "Referme les blessures en un instant", "Racine de mandragore, eau de source, plume de phénix", "+4 points de vie");
        Elixir vigueur = Elixir.Creer("Élixir de vigueur", "Donne une force de géant pendant une heure", "Sang de troll, miel, poivre rouge", "+2 en force");
        Fiole explosive = Fiole.Creer("Fiole explosive", "Explose en mille éclats au contact", "Poudre de feu, soufre, écaille de dragon", "-6 points de vie");
        Philtre sommeil = Philtre.Creer("Philtre de sommeil", "Endort pendant une heure", "Lavande, pavot, larme de lune", "endormi pendant une heure");
        Philtre poison = Philtre.Creer("Philtre de poison", "Un poison lent qui affaiblit", "Venin de vipère, belladone", "-3 points de vie");

        List<Magie> grimoire = new List<Magie> { levitation, bouclier, lumiere, desarmement, silence, soin, vigueur, explosive, sommeil, poison };

        // 2. les sections
        Section sortileges = Section.Creer("Sortilèges", "Lancer, contrer et briser les sorts");
        Section potions = Section.Creer("Potions", "Préparer philtres, onguents et élixirs");
        Section botanique = Section.Creer("Botanique magique", "Cultiver les plantes aux pouvoirs étranges");
        Section astronomie = Section.Creer("Astronomie", "Lire les présages dans les étoiles");
        Section creatures = Section.Creer("Créatures magiques", "Comprendre et soigner les créatures fantastiques");

        // 3. le directeur, et ce qu'il connaît
        Directeur directeur = Directeur.Creer("P-001", "Valombre", "Edmond", new DateTime(1962, 3, 12), new DateTime(1986, 9, 1), sortileges, new DateTime(2011, 9, 1));
        Apprendre(directeur, levitation, bouclier, lumiere, desarmement, silence, soin, sommeil);

        // 4. l'école (elle ajoute elle-même la section du directeur : Sortilèges)
        Ecole ecole = Ecole.Creer("Académie d'Astralys", 1312, grimoire, directeur);

        // 5. les 4 autres sections, puis les maisons
        ecole.AjouterSection(potions);
        ecole.AjouterSection(botanique);
        ecole.AjouterSection(astronomie);
        ecole.AjouterSection(creatures);

        Maison braise = Maison.Creer("Braise", "Une plume de feu sur un bouclier", Couleur.Rouge, Animal.Creer("Phénix", "l'oiseau de feu qui renaît de ses cendres"));
        Maison sylve = Maison.Creer("Sylve", "Un chêne aux racines d'argent", Couleur.Vert, Animal.Creer("Cerf", "le gardien calme et fier des forêts"));
        Maison abysse = Maison.Creer("Abysse", "Une vague qui brise un rocher", Couleur.Bleu, Animal.Creer("Kraken", "la pieuvre géante des profondeurs"));
        Maison nocturne = Maison.Creer("Nocturne", "Une lune entourée d'étoiles", Couleur.Violet, Animal.Creer("Hibou", "l'oiseau de nuit qui garde les secrets"));

        ecole.AjouterMaison(braise);
        ecole.AjouterMaison(sylve);
        ecole.AjouterMaison(abysse);
        ecole.AjouterMaison(nocturne);

        // 6. les enseignants : créer, apprendre, PUIS engager
        Enseignant clemence = Enseignant.Creer("P-002", "Ferrand", "Clémence", new DateTime(1979, 6, 21), new DateTime(2004, 9, 1), potions);
        Apprendre(clemence, soin, vigueur, explosive, sommeil, poison);
        ecole.EngagerProfesseur(clemence);

        Enseignant basile = Enseignant.Creer("P-003", "Mousseron", "Basile", new DateTime(1990, 11, 2), new DateTime(2015, 9, 1), botanique);
        Apprendre(basile, lumiere, bouclier, soin, vigueur, poison);
        ecole.EngagerProfesseur(basile);

        Enseignant selma = Enseignant.Creer("P-004", "Lunel", "Selma", new DateTime(1985, 1, 30), new DateTime(2009, 9, 1), astronomie);
        Apprendre(selma, lumiere, levitation, silence, soin, sommeil);
        ecole.EngagerProfesseur(selma);

        Enseignant victor = Enseignant.Creer("P-005", "Delorme", "Victor", new DateTime(1983, 4, 8), new DateTime(2008, 9, 1), sortileges);
        Apprendre(victor, levitation, bouclier, lumiere, desarmement, silence, explosive);
        ecole.EngagerProfesseur(victor);

        // 7. les élèves : créer, apprendre, PUIS inscrire
        Eleve lina = Eleve.Creer("E-001", "Corbin", "Lina", new DateTime(2013, 4, 15), 2, braise);
        Apprendre(lina, levitation, lumiere);
        ecole.InscrireEleve(lina);

        Eleve hugo = Eleve.Creer("E-002", "Marchal", "Hugo", new DateTime(2012, 9, 3), 3, abysse);
        Apprendre(hugo, lumiere);
        ecole.InscrireEleve(hugo);

        Eleve nora = Eleve.Creer("E-003", "Belkacem", "Nora", new DateTime(2014, 2, 27), 1, nocturne);
        ecole.InscrireEleve(nora);

        Eleve tim = Eleve.Creer("E-004", "Garnier", "Tim", new DateTime(2011, 7, 19), 4, sylve);
        Apprendre(tim, bouclier, soin);
        ecole.InscrireEleve(tim);

        Eleve zoe = Eleve.Creer("E-005", "Lambert", "Zoé", new DateTime(2010, 12, 24), 5, braise);
        Apprendre(zoe, levitation, bouclier, desarmement, vigueur);
        ecole.InscrireEleve(zoe);

        // 8. les notes (toujours un enseignant de la section, jamais le directeur)
        ecole.EncoderNote("P-002", "E-001", new DateTime(2026, 10, 14), "Philtre de sommeil", 15, 20);
        ecole.EncoderNote("P-005", "E-001", new DateTime(2026, 10, 21), "Sort de lévitation", 7, 10);
        ecole.EncoderNote("P-003", "E-001", new DateTime(2026, 11, 4), "Rempoter une mandragore", 12, 20);
        ecole.EncoderNote("P-002", "E-002", new DateTime(2026, 10, 14), "Philtre de sommeil", 8, 20);
        ecole.EncoderNote("P-005", "E-002", new DateTime(2026, 10, 21), "Sort de lévitation", 4, 10);
        ecole.EncoderNote("P-004", "E-002", new DateTime(2026, 11, 18), "Carte du ciel", 9, 20);
        ecole.EncoderNote("P-003", "E-003", new DateTime(2026, 11, 4), "Rempoter une mandragore", 18, 20);
        ecole.EncoderNote("P-004", "E-003", new DateTime(2026, 11, 18), "Carte du ciel", 16, 20);
        ecole.EncoderNote("P-002", "E-004", new DateTime(2026, 11, 12), "Élixir de vigueur", 13, 20);
        ecole.EncoderNote("P-005", "E-004", new DateTime(2026, 11, 25), "Bouclier magique", 45, 50);

        return ecole;
    }

    // ❓ C'est quoi params ? → 📖 Documentations/Donnees.md, Q2
    private static void Apprendre(Personne personne, params Magie[] magies)
    {
        foreach (Magie magie in magies)
            personne.Apprendre(magie);
    }
}
