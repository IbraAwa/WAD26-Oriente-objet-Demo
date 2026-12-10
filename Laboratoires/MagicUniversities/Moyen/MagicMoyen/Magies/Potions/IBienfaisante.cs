namespace MagicMoyen.Magies.Potions;

// ❓ Une interface peut contenir une propriété ? → 📖 Documentations/IBienfaisante.md, Q1
internal interface IBienfaisante
{
    // ❓ { get; } dans une interface, c'est une propriété comme dans une classe ? → 📖 Documentations/IBienfaisante.md, Q2
    string Bonus { get; }
}
