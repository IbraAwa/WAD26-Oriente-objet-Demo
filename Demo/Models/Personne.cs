using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Models;

internal class Personne
{
    public Personne(string prenom, int age, string email)
    {
        Prenom = prenom;
        Age = age;
        Email = email;
    }

    // le prénom ne peut être null ou vide
    public string Prenom { get; set; }

    // l'âge doit être au-dessus de 18ans
    public int Age { get; set; }

    // doit comporter un @ et un .
    // doit être non null et non vide
    // doit être unique comparer aux autres email
    public string Email { get; set; }
}
