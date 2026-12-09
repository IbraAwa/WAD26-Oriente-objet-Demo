using Demo10.Constructeur.Steps;

LeConstructeurParDefaut.Executer();
Continuer();

CreerSonConstructeur.Executer();
Continuer();

PlusieursConstructeurs.Executer();
Continuer();

EffetEscalierDeuxClasses.Executer();
Continuer();

EffetEscalierTroisClasses.Executer();


static void Continuer()
{
    Console.WriteLine();
    Console.WriteLine("voulez-vous continuer ?");
    Console.ReadKey();
    Console.Clear();
}
