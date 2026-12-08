namespace Demo08.Interface.Interfaces;


// une interface peut hériter d'une autre interface (voir étape 11)
// un rapace => il vole ET il chasse
// donc IRapace reprend tout le contrat de IVolant + Chasser()
internal interface IRapace : IVolant
{
    public void Chasser();
}
