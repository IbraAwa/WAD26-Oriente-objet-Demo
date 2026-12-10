namespace HeroesVsMonster.Des;

internal class De
{
    // ❓ Pourquoi un constructeur private et une méthode Creer() ? → 📖 Documentations/De.md, Q1
    private De(int minimum, int maximum)
    {
        Minimum = minimum;
        Maximum = maximum;
    }

    public int Minimum { get; }

    public int Maximum { get; }


    public static De Creer(int minimum, int maximum)
    {
        if (minimum < 1)
            throw new ArgumentOutOfRangeException(nameof(minimum), "un dé commence au moins à 1");

        if (maximum <= minimum)
            throw new ArgumentOutOfRangeException(nameof(maximum), "le maximum du dé doit être plus grand que le minimum");

        return new De(minimum, maximum);
    }

    // ❓ Pourquoi Random.Shared, et pas new Random() ? → 📖 Documentations/De.md, Q2
    // ❓ Pourquoi Maximum + 1 ? → 📖 Documentations/De.md, Q3
    public int Lance()
    {
        return Random.Shared.Next(Minimum, Maximum + 1);
    }

    // dé de 1 à 6
    public override string ToString()
    {
        return $"dé de {Minimum} à {Maximum}";
    }
}
