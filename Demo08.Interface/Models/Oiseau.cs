namespace Demo08.Interface.Models;


// abstract => un oiseau tout court ça existe pas (voir démo 07)
// dans le parent je mets seulement ce que TOUS les oiseaux ont
// tous les oiseaux ont un nom et pondent des oeufs
// mais tous les oiseaux volent pas => pas de Voler() ici
internal abstract class Oiseau
{
    public string Nom { get; set; }

    public void Pondre()
    {
        Console.WriteLine($"{Nom} pond un oeuf");
    }
}
