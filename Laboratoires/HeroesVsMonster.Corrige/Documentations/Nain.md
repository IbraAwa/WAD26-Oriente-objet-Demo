# Nain.cs — les questions

> 📄 Le code : [Personnages/Heros/Nain.cs](../Personnages/Heros/Nain.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Les héros
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.
>
> Comment le bonus s'ajoute sans toucher à la base ? → [Humain.md, Q1](Humain.md#q1).

## Sommaire

1. [Pourquoi on ne redéfinit pas `BonusForce` ?](#q1)

---

<a id="q1"></a>
## Q1. Pourquoi on ne redéfinit pas `BonusForce` ?

Parce que le nain n'a **pas** de bonus de force, et que `BonusForce` est `virtual` avec 0 par défaut.

On ne réécrit que ce qui **change** : le bonus d'endurance (+2).
Si `BonusForce` avait été `abstract`, on aurait été obligé d'écrire `protected override int BonusForce => 0;` dans le nain, le loup... pour rien ([Personnage.md, Q4](Personnage.md#q4)).
