namespace Demo.Models;

internal class Personne
{
    public Personne(string? prenom, int? age, string? email)
    {
        InsertPrenom(prenom);
        InsertAge(age);
        InsertEmail(email);
    }

    // le prénom ne peut être null ou vide7
    // private set pour être sur que c'est uniquement via 
    // la méthode InsertPrenom qui possède les vérifications nécessaire
    // qui va insérer un prénom dans la propriété Prenom
    public string Prenom { get; private set; }

    // l'âge doit être au-dessus de 18ans
    public int Age { get; private set; }

    // doit comporter un @ et un .
    // doit être unique comparer aux autres email
    public string Email { get; private set; }

    private void InsertPrenom(string? prenom)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prenom);
        Prenom = prenom;
    }

    private void InsertAge(int? age)
    {
        ArgumentNullException.ThrowIfNull(age);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(age.Value, 18);

        Age = age.Value;
    }

    private void InsertEmail(string? email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        if (!email.Contains('@')) 
            throw new ArgumentException("l'email doit contenir un @");

        if (!email.Contains(".")) 
            throw new ArgumentException("l'email doit contenir un '.'");

        if (email.Count('@') > 1)
            throw new ArgumentOutOfRangeException("le '@' doit apparaitre uniquement une fois");

        Email = email;
    }
}
