namespace MagicMoyen.Magies.Potions;

// ❓ Pourquoi une interface, et pas une classe Buvable dont Elixir hériterait ? → 📖 Documentations/IBuvable.md, Q1
// ❓ Pourquoi un I devant le nom, et un nom en -able ? → 📖 Documentations/IBuvable.md, Q2
// ❓ Visual Studio a écrit class IBuvable : pourquoi ? → 📖 Documentations/IBuvable.md, Q5
internal interface IBuvable
{
    // ❓ Pourquoi pas de public, et pas de code ? → 📖 Documentations/IBuvable.md, Q3
    // ❓ Pourquoi retourner un string au lieu d'afficher la phrase ? → 📖 Documentations/IBuvable.md, Q4
    string Boire();
}
