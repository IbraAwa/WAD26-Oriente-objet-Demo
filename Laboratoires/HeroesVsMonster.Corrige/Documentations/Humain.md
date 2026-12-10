# Humain.cs — les questions

> 📄 Le code : [Personnages/Heros/Humain.cs](../Personnages/Heros/Humain.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Les héros
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Le bonus ne touche pas à `EnduranceDeBase` : comment il s'ajoute ?](#q1)
2. [`Creer()` ne vérifie rien : à quoi il sert ?](#q2)

---

<a id="q1"></a>
## Q1. Le bonus ne touche pas à `EnduranceDeBase` : comment il s'ajoute ?

L'humain **redéfinit** seulement le bonus :

```csharp
protected override int BonusEndurance => 1;
```

Et c'est `Personnage` qui fait l'addition, dans une propriété **calculée** :

```csharp
public int Endurance => EnduranceDeBase + BonusEndurance;
```

`EnduranceDeBase` n'est jamais modifiée : c'est exactement ce que demande le LISEZ-MOI ([Personnage.md, Q3](Personnage.md#q3)).

---

<a id="q2"></a>
## Q2. `Creer()` ne vérifie rien : à quoi il sert ?

Toutes les vérifications sont déjà faites par les parents (`Heros` vérifie le nom, `Personnage` la position).

On garde quand même `Creer()` pour que **toutes** les classes concrètes se créent de la même façon : `Humain.Creer(...)`, `Loup.Creer(...)`, `Foret.Creer(...)`.
Et si demain il faut une règle propre à l'humain, elle a déjà sa place.
