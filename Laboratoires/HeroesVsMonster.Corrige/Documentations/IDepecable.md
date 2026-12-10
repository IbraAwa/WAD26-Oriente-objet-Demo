# IDepecable.cs — les questions

> 📄 Le code : [Personnages/Monstres/IDepecable.cs](../Personnages/Monstres/IDepecable.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Les monstres (Cuir, peut être dépecé)
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Pourquoi `IPorteurDOr` et `IDepecable` sont séparées ?](#q1)

---

<a id="q1"></a>
## Q1. Pourquoi `IPorteurDOr` et `IDepecable` sont séparées ?

Parce que les monstres ne les ont **pas toujours ensemble** :

| | `IPorteurDOr` | `IDepecable` |
|---|---|---|
| Loup | | ✅ |
| Orque | ✅ | |
| Dragonnet | ✅ | ✅ |

Avec une seule interface `IButin { Or; Cuir; }`, le loup serait obligé d'avoir de l'or, et l'orque du cuir.

> 📌 Une interface = **une** capacité. Une classe qui en a plusieurs les signe toutes ([Dragonnet.md, Q1](Dragonnet.md#q1)).
