namespace Demo.Interfaces;


// une interface c'est une classe dite abstraite
// qui permet de donner un comportement à une classe
internal interface IVolant
{
    public bool Plane { get; set; }
    public void Voler();
}
