//using Demo.Models;

//// j'utilise un constructeur
//// C# par défaut donne à votre classe un constructeur par défaut
//// qui est vide
//// pourquoi ?
//// pour vous permettre de faire new() ou new Personne();
////Personne personne = new() {
//// Prenom = "Jean",
//// Nom = "Doe"
////}



//// avec constructeur crée par nous même
//// Personne personne = new("Jean", "Doe");


//// j'ai utilisé mon deuxième constructor dans ma classe Personne
//// Personne personne1 = new("Jean", "Baptiste", 35);


//// une classe
//// peut avoir plusieurs constructeur
//// si il en a pas il a un constructeur vide par défaut



//// teacher

//Teacher professeur = new("Aurélien", "Strimelle", 30, 15669);


//// animaux


//Pigeon pigeon = new("Robin", "Soyeux", "BubulleLand");
//Console.WriteLine();



// EXCEPTION

//using Demo;
//using System.Data.SqlTypes;

//int[] moyennes = [12, 9, 15, 8];

//// le try essaie votre logique
//// si il trouve une exception il la passe au catch
//try
//{
//	int step = 0;
//	string phrase = " ";
//	//if(string.IsNullOrWhiteSpace(phrase))
//	//{
//	//	throw new ArgumentException("une phrase ne peut être vide");
//	//}
//	ArgumentException.ThrowIfNullOrEmpty(" ");

//	if(step >= 5)
//	{
//		throw new ArgumentOutOfRangeException("step trop haut");
//	}
//	ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(step, 5);
//	while (step < 10)
//	{
//		Console.WriteLine(moyennes[step]);
//		step++;
//	}

//}
// //il va catch l'execption et insérer les informations 
// //de l'exception dans le "ex"
//catch( IndexOutOfRangeException ex)
//{
//    Console.WriteLine("Index out of range envoyer des log a la DB");
//}
//catch (Exception ex)
//{
//    Console.WriteLine("on ne connait pas l'erreur envoyer un log critique directement à l'admin");
//}


//Console.WriteLine("Je continue tranquille");



// crée une personne


using Demo.Models;


// notre try permet de lancer et rattraper des exceptions trouver par notre application
// mais on doit quand même crée notre logique qui va lancerl 'exception
//try
//{
//    Agence agence = new();


//    Console.WriteLine("Quel est votre prénom ?");
//    string? prenom = Console.ReadLine();
//    ArgumentException.ThrowIfNullOrWhiteSpace(prenom);


//    Console.WriteLine("Quel est votre age ?");
//    int? age = int.Parse(Console.ReadLine()!);
//    ArgumentNullException.ThrowIfNull(age);
//    ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(age.Value, 18);


//    Console.WriteLine("Quel est votre email ?");
//    string? email = Console.ReadLine();

//    Personne personne = new(prenom, age.Value, email);

//    agence.Personnes.Add(personne);


//    foreach (var person in agence.Personnes)
//    {
//        Console.WriteLine($"{personne.Prenom} {personne.Age} ans, email : {personne.Email}");
//    }
//}
////       ENFANT          :     PARENT
//// ArgumentNullException : ArgumentException
//catch(ArgumentException ex)
//{
//    Console.WriteLine("Exception gérée");
//    Console.WriteLine(ex.Message);
//}
//catch (Exception ex)
//{
//    Console.WriteLine("Exception non gérée");
//    Console.WriteLine(ex.Message);
//}


try
{
    // lancer mon système et l'arrêter quand je veux
    Agence agence = new();
	bool continuer = true;

	while (continuer)
	{
        Console.WriteLine("Quel est votre prénom ?");
        string? prenom = Console.ReadLine();

        Console.WriteLine("Quel est votre age ?");
        int? age = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Quel est votre email ?");
        string? email = Console.ReadLine();

        Personne personne = new(prenom, age, email);

        agence.Inscrire(personne);

        Console.WriteLine();
        agence.Afficher();
        Console.WriteLine();

        Console.WriteLine("Stop program ?");
        continuer = !bool.Parse(Console.ReadLine());
    }

}
catch (ArgumentException ex)
{
    Console.WriteLine("Exception manage");
    Console.WriteLine(ex.Message);
}
catch (Exception ex)
{
    Console.WriteLine("Exception none managed");
    Console.WriteLine(ex.Message);
}