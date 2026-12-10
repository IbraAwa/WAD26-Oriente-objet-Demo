# PassageRefuseException.cs — les questions

> 📄 Le code : [Personnes/Eleves/PassageRefuseException.cs](../Personnes/Eleves/PassageRefuseException.cs) · 📘 LISEZ-MOI : § 4 (une exception mère et cinq enfants)
>
> Pourquoi nos propres exceptions ? → [BusinessValidationException.md](BusinessValidationException.md).

## Sommaire

1. [Pourquoi des propriétés, si le message dit déjà tout ?](#q1)
2. [Pourquoi le message est construit dans `: base(...)` ?](#q2)

---

<a id="q1"></a>
## Q1. Pourquoi des propriétés, si le message dit déjà tout ?

Le **message** est fait pour un **humain** : on l'affiche à l'écran.
Les **propriétés** sont faites pour le **code** : on peut s'en servir sans découper le texte.

```csharp
catch (PassageRefuseException ex)
{
    if (ex.Moyenne >= 9)
        Console.WriteLine($"{ex.Matricule} a raté de peu : proposer un examen de repêchage ?");
}
```

Essayer de retrouver `9,5` à l'intérieur de la phrase *Passage refusé pour E-002 : 9,5/20 de moyenne...* serait fragile : le jour où on change la phrase, tout casse.

---

<a id="q2"></a>
## Q2. Pourquoi le message est construit dans `: base(...)` ?

Parce que `Message` appartient à `Exception` (le parent), et qu'il ne peut être donné **qu'à la construction**, via le constructeur du parent.

```csharp
public PassageRefuseException(string matricule, double moyenne)
    : base($"Passage refusé pour {matricule} : {moyenne:N1}/20 de moyenne, il faut au moins 10/20.")
```

Comme `LivreIndisponibleException` dans le projet `Demo`.
Celui qui lance l'exception donne juste les **données** (`matricule`, `moyenne`) : c'est l'exception qui sait **comment** écrire la phrase.
