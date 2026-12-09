namespace Demo.Models;

internal class Agence
{
    private List<Personne> Personnes {  get;  set; } = new();

    public void Inscrire(Personne personne)
    {
        foreach (Personne p in Personnes)
        {
            // ToLower() pour comparer deux chaines exactement les même
            // pourquoi ?
            // car C# est sensible à la casse
            if(p.Email.ToLower() == personne.Email.ToLower())
            {
                // quand on throw une exception
                // on exécute plus le reste du code 
                // donc on ne rentre pas dans le Personnes.Add()..
                throw new ArgumentOutOfRangeException($"l'email {p.Email} existe déjà");
            }
        }

        Personnes.Add(personne);
    }

    public void Afficher()
    {
        foreach (Personne p in Personnes)
        {
            Console.WriteLine($"{p.Prenom} {p.Age} ans avec email : {p.Email}");
        }
    }
}
