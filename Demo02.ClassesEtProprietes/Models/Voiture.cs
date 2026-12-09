namespace Demo02.ClassesEtProprietes.Models;

// une classe c'est un plan
// le plan pour construire une voiture
// avec ce plan on peut construire autant de voitures qu'on veut
public class Voiture
{
    // les propriétés
    // ce que la voiture a
    public string Marque { get; set; }
    public int Kilometrage { get; set; }

    // la méthode
    // ce que la voiture sait faire
    public void Klaxonner()
    {
        Console.WriteLine("Tuuut !");
    }
}
