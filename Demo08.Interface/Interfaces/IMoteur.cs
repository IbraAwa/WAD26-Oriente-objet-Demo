namespace Demo08.Interface.Interfaces;


// le contrat d'un moteur => il doit savoir démarrer
// diesel, électrique, essence... chacun à sa façon (voir étape 10)
internal interface IMoteur
{
    public void Demarrer();
}
