namespace Demo09.Exceptions.Models;

// l'email doit être unique dans l'agence
// cette règle-là, Personne peut PAS la vérifier
// pourquoi ?
// une personne se connait elle-même, elle connait pas les autres
// celui qui connait toutes les personnes c'est l'agence => c'est elle qui vérifie

// chaque règle va dans la classe qui a les infos pour la vérifier
// une personne seule => Personne
// une personne comparée aux autres => Agence
internal class Agence
{
    // private => de l'extérieur on peut pas faire agence.Personnes.Add(...)
    // sinon on contourne Inscrire() et la vérif de l'email unique
    private List<Personne> Personnes { get; set; } = new List<Personne>();

    public void Inscrire(Personne personne)
    {
        foreach (Personne p in Personnes)
        {
            // ToLower() pour comparer les deux en minuscules
            // pourquoi ?
            // car C# est sensible à la casse => "Jean@mail.be" et "jean@mail.be" c'est pas pareil pour lui
            if (p.Email.ToLower() == personne.Email.ToLower())
            {
                // quand on throw une exception
                // on exécute plus le reste du code
                // donc on ne rentre pas dans le Personnes.Add()
                throw new ArgumentException($"l'email {p.Email} existe déjà");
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
