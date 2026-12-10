# IPorteurDOr.cs — les questions

> 📄 Le code : [Personnages/Monstres/IPorteurDOr.cs](../Personnages/Monstres/IPorteurDOr.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Les monstres (Or)
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Pourquoi une interface, et pas une propriété `Or` dans `Monstre` ?](#q1)

---

<a id="q1"></a>
## Q1. Pourquoi une interface, et pas une propriété `Or` dans `Monstre` ?

Parce que **tous** les monstres n'ont pas d'or : le loup n'en a pas.

Avec `Or` dans `Monstre`, le loup aurait de l'or (à 0)... et on ne saurait plus faire la différence entre
« n'a pas d'or » et « a 0 pièce ».

Avec une interface, c'est une **capacité** : seuls l'orque et le dragonnet la signent.
Le héros demande `monstre is IPorteurDOr` ([Heros.md, Q3](Heros.md#q3)).

> 📌 Héritage = « **est un** » (un orque **est un** monstre). Interface = « **sait faire / possède** » (un orque **porte de l'or**).
