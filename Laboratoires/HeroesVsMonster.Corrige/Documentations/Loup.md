# Loup.cs — les questions

> 📄 Le code : [Personnages/Monstres/Loup.cs](../Personnages/Monstres/Loup.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Les monstres, note 2 (le butin)
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Pourquoi le cuir est tiré dans le constructeur ?](#q1)
2. [Le loup n'a pas de bonus : on n'écrit rien ?](#q2)

---

<a id="q1"></a>
## Q1. Pourquoi le cuir est tiré dans le constructeur ?

Le LISEZ-MOI dit : *l'or et le cuir sont calculés à la création du monstre* (le cuir avec un dé à 4 faces).

Dans le constructeur, c'est fait **une fois pour toutes** : `Cuir` est en `{ get; }`, il ne changera plus.
Le loup qu'on dépouille donne exactement le cuir tiré à sa naissance.

---

<a id="q2"></a>
## Q2. Le loup n'a pas de bonus : on n'écrit rien ?

Rien du tout. `BonusForce` et `BonusEndurance` sont `virtual` et valent 0 dans `Personnage`.

Le loup n'écrit que ce qui le rend **différent** : son espèce, son symbole et son cuir.
