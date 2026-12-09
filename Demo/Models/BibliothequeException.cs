using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Models;

// uniquement une convention
// permet de savoir rien qu'avec le nom de la classe
// que la classe est une exception

// obligé d'hérité d'exception
// pourquoi ?
// car sinon je ne sais pas utilisé le mot 'throw'


// d'avoir un nom d'excpetion qui nous parle
internal class BibliothequeException : Exception
{
    public BibliothequeException()
    {
        
    }

    public BibliothequeException(string message) : base(message) { }
}
