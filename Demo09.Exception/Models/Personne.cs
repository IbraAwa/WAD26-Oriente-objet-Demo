namespace Demo09.Exceptions.Models;

// les règles métier d'une personne
// le prénom ne peut pas être vide
// il faut avoir au moins 18 ans
// l'email doit contenir un @ (un seul) et un .

// pourquoi c'est la classe Personne qui vérifie ?
// au début on faisait les vérifs dans Program.cs, avant le new
// problème : si demain je crée une personne ailleurs (un autre écran, une autre classe...)
// je dois recopier toutes les vérifs... et si j'en oublie une => une personne invalide dans mon programme

// ici les règles sont écrites UNE fois, à UN seul endroit
// impossible de créer une personne sans passer par elles
// et si une règle change (âge minimum 16 ans) => je change une ligne ici, c'est tout
// c'est ça l'encapsulation : la classe protège ses propres données
internal class Personne
{
    // private set
    // tout le monde peut LIRE le prénom
    // mais personne de l'extérieur peut le MODIFIER
    // pourquoi ?
    // si le set était public, n'importe qui pourrait faire personne.Prenom = ""
    // => on contourne toutes les vérifs
    // avec private set => le seul moyen de remplir Prenom c'est InsertPrenom()
    public string Prenom { get; private set; }

    public int Age { get; private set; }

    public string Email { get; private set; }


    // pourquoi les vérifs passent par le constructeur ?
    // le constructeur c'est la porte d'entrée => il est appelé à chaque new
    // si une vérif rate => exception => le new échoue => l'objet est jamais créé
    // donc une Personne qui existe est FORCÉMENT valide
    public Personne(string prenom, int age, string email)
    {
        InsertPrenom(prenom);
        InsertAge(age);
        InsertEmail(email);
    }


    // pourquoi des méthodes et pas tout dans le constructeur ?
    // une méthode = une règle => le constructeur reste lisible
    // et si un jour j'ajoute une méthode ChangerEmail()
    // je rappelle InsertEmail() => pas de copier-coller des vérifs

    // pourquoi private ?
    // c'est la cuisine interne de la classe
    // le cuisinier vérifie ses ingrédients, le client lui voit juste le plat
    // de l'extérieur on a rien à faire avec personne.InsertAge(...)
    private void InsertPrenom(string prenom)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prenom);

        Prenom = prenom;
    }

    private void InsertAge(int age)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(age, 18);

        Age = age;
    }

    private void InsertEmail(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        // pas de raccourci tout prêt pour ces règles-là
        // => on fait nos propres if + throw avec notre message
        if (!email.Contains('@'))
            throw new ArgumentException("l'email doit contenir un @");

        if (!email.Contains('.'))
            throw new ArgumentException("l'email doit contenir un .");

        if (email.Count('@') > 1)
            throw new ArgumentException("le @ doit apparaitre une seule fois");

        // on arrive ici seulement si toutes les règles sont respectées
        Email = email;
    }
}
