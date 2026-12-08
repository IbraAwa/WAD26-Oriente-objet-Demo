using Demo08.Interface.Interfaces;

namespace Demo08.Interface.Models;


// un seul parent => Oiseau
// mais plusieurs interfaces => on les sépare par des virgules
// le pingouin vole pas, mais il plonge et il glisse sur la glace
internal class Pingouin : Oiseau, IPlonger, IGlisser
{
    public void Plonger()
    {
        Console.WriteLine($"{Nom} plonge pour attraper un poisson");
    }

    public void Glisser()
    {
        Console.WriteLine($"{Nom} glisse sur le ventre");
    }
}
