namespace Demo08.Interface.Models;


// le suffixe SansInterface c'est juste pour la démo (étape 1)
// ici j'ai mis Voler() dans le parent
// donc TOUS les oiseaux volent... vraiment tous ?
internal class OiseauSansInterface
{
    public string Nom { get; set; }

    public void Voler()
    {
        Console.WriteLine($"{Nom} vole");
    }
}
