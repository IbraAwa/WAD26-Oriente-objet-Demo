using Demo.Interfaces;
using Demo.Models;

// STATIC

//// pas obligatoire de crée un objet Error
//// j'appel les propriété ou/et méthode directement avec le nom de la classe
//Console.WriteLine($"ERROR : {Error.ChatDejaRaser}");


// INTERFACE

Pingouin pingouin = new();

Aigle aigle = new();

Pigeon pigeon = new();


// ma liste va accepté toute les class qui implémente le contrat IVolant
List<IGlisser> volants = new();


volants.Add(pingouin);

foreach (var volant in volants)
{
    volant.Voler();
}

Diesel diesel = new();

Voiture voiture = new()
{
    TypeMoteur = diesel
};


