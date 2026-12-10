namespace MagicFacile.Entities;

// ❓ Pourquoi un constructeur private et une méthode Creer() ? → 📖 Documentations/Section.md, Q1
// ❓ Pourquoi des ThrowIf ici, alors que Section utilise if + throw ? → 📖 Documentations/Note.md, Q1
// ❓ Quels sont les avantages et les inconvénients des ThrowIf ? → 📖 Documentations/Note.md, Q2
// ❓ Section et Note ne font pas pareil : on fait ça en entreprise ? → 📖 Documentations/Note.md, Q3
internal class Note
{
    private Note(Section section, DateTime dateExamen, string sujet, double valeur, double sur)
    {
        Section = section;
        DateExamen = dateExamen;
        Sujet = sujet;
        Valeur = valeur;
        Sur = sur;
    }

    // ❓ Une Note contient une Section : ça s'appelle comment ? → 📖 Documentations/Note.md, Q6
    public Section Section { get; }

    public DateTime DateExamen { get; }

    public string Sujet { get; }

    public double Valeur { get; }

    // sur combien est la note : 10, 20, 50...
    public double Sur { get; }

    // ❓ Pourquoi Sur20 n'a pas de set ? → 📖 Documentations/Note.md, Q5
    public double Sur20 => Valeur / Sur * 20;


    // ❓ Comment on écrit une règle qui n'a pas de ThrowIf tout fait ? → 📖 Documentations/Note.md, Q4
    public static Note Creer(Section section, DateTime dateExamen, string sujet, double valeur, double sur)
    {
        ArgumentNullException.ThrowIfNull(section);

        // pas dans le futur
        ArgumentOutOfRangeException.ThrowIfGreaterThan(dateExamen, DateTime.Today);

        ArgumentException.ThrowIfNullOrWhiteSpace(sujet);

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sur);

        // entre 0 et sur
        ArgumentOutOfRangeException.ThrowIfNegative(valeur);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(valeur, sur);

        return new Note(section, dateExamen, sujet, valeur, sur);
    }

    // ❓ C'est quoi ToShortDateString() et :N1 ? → 📖 Documentations/Note.md, Q7
    public override string ToString()
    {
        return $"{DateExamen.ToShortDateString()} | {Section.Nom} | {Sujet} : {Valeur}/{Sur} ({Sur20:N1}/20)";
    }


}
