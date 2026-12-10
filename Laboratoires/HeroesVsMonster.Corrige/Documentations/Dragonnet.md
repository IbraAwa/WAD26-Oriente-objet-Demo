# Dragonnet.cs — les questions

> 📄 Le code : [Personnages/Monstres/Dragonnet.cs](../Personnages/Monstres/Dragonnet.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Les monstres
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Une classe peut signer deux interfaces ?](#q1)

---

<a id="q1"></a>
## Q1. Une classe peut signer deux interfaces ?

Oui, autant qu'on veut, **après** le parent :

```csharp
class Dragonnet : Monstre, IPorteurDOr, IDepecable
//                ^ le parent  ^ les capacités
```

On le lit comme une phrase : un dragonnet **est un** monstre, qui **porte de l'or** et **peut être dépecé**.

Une seule classe parent, par contre : c'est pour ça que l'or et le cuir sont des interfaces, et pas des classes.
