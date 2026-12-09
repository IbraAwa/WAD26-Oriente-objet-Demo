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





// Exception personnalisé

using Demo.Models;

try
{
    throw new LivreIndisponibleException("ISBN-1651456", DateTime.Now);
}
catch(LivreIndisponibleException ex)
{
    Console.WriteLine(ex.Isbn);
}
catch (BibliothequeException ex)
{
    Console.WriteLine("Manage exception");
    Console.WriteLine(ex.Message);
} 
catch (Exception ex)
{
    Console.WriteLine("Unmanage exception");
    Console.WriteLine(ex.Message);
}
