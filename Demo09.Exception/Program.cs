using Demo09.Exceptions.Steps;

// le projet s'appelle Demo09.Exception
// mais le namespace c'est Demo09.Exceptions (avec un s)
// pourquoi ?
// si le namespace s'appelait Demo09.Exception
// C# confondrait le namespace Exception avec la classe Exception
// => catch (Exception ex) => erreur CS0118
// donc on évite de donner à un namespace le nom d'une classe de C#


// étape 1 : le programme plante => il s'arrête net
// décommentez pour le voir planter, puis remettez en commentaire pour la suite
//LeCrash.Executer();

TryCatch.Executer();
Continuer();

PlusieursCatch.Executer();
Continuer();

LancerUneException.Executer();
Continuer();

LesRaccourcisThrowIf.Executer();
Continuer();

LaFamilleDesExceptions.Executer();
Continuer();

LesReglesDansLaClasse.Executer();
Continuer();

UneRegleQuiDependDesAutres.Executer();
Continuer();

LeProgramOrchestre.Executer();


static void Continuer()
{
    Console.WriteLine();
    Console.WriteLine("voulez-vous continuer ?");
    Console.ReadKey();
    Console.Clear();
}
