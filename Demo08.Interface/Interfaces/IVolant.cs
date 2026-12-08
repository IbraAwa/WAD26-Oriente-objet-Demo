namespace Demo08.Interface.Interfaces;


// une interface c'est un contrat
// elle dit CE QUE la classe doit savoir faire, pas COMMENT elle le fait
// le mot : interface à la place de class
// convention Csharp : le nom commence toujours par un I majuscule => IVolant
internal interface IVolant
{
    // une propriété => juste { get; set; }, pas de valeur
    // le public est pas obligatoire, dans une interface tout est public
    public int AltitudeMax { get; set; }

    // une méthode => pas d'accolades, pas de code
    // juste la signature et un ;
    public void Voler();
}
