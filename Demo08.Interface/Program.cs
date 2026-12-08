using Demo08.Interface.Steps;

LeProbleme.Executer();
Continuer();

CreerUneInterface.Executer();
Continuer();

ImplementerUneInterface.Executer();
Continuer();

PlusieursInterfaces.Executer();
Continuer();

SansLienDeParente.Executer();
Continuer();

VariableDeTypeInterface.Executer();
Continuer();

UneListeDInterface.Executer();
Continuer();

TesterAvecIs.Executer();
Continuer();

InterfaceEnParametre.Executer();
Continuer();

ProprieteDeTypeInterface.Executer();
Continuer();

InterfaceQuiHerite.Executer();
Continuer();

InterfaceOuClasseAbstraite.Executer();


static void Continuer()
{
    Console.WriteLine();
    Console.WriteLine("voulez-vous continuer ?");
    Console.ReadKey();
    Console.Clear();
}
