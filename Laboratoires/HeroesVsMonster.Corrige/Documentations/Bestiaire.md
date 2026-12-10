# Bestiaire.cs — les questions

> 📄 Le code : [Personnages/Monstres/Bestiaire.cs](../Personnages/Monstres/Bestiaire.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Les monstres
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Pourquoi une classe `static` ? Et pourquoi pas une méthode dans `Monstre` ?](#q1)
2. [Pourquoi le type de retour est `Monstre`, alors qu'on crée un `Loup`, un `Orque` ou un `Dragonnet` ?](#q2)

---

<a id="q1"></a>
## Q1. Pourquoi une classe `static` ? Et pourquoi pas une méthode dans `Monstre` ?

**`static`** : on n'a pas besoin d'un objet « bestiaire ». On veut juste une **méthode** utilisable partout :
`Bestiaire.CreerMonstreAuHasard(x, y)`. `static class` empêche même de faire `new Bestiaire()`.

**Pas dans `Monstre`** : un parent ne devrait pas connaître ses enfants.
Si `Monstre` créait des `Loup`, `Orque` et `Dragonnet`, il dépendrait d'eux, alors que ce sont eux qui dépendent de lui.
Le bestiaire, lui, est **fait** pour connaître tous les monstres.

Elle sert à deux endroits : les combats en chaîne (`Program.cs`) et la forêt (`Foret.cs`). Écrite **une fois**.

---

<a id="q2"></a>
## Q2. Pourquoi le type de retour est `Monstre`, alors qu'on crée un `Loup`, un `Orque` ou un `Dragonnet` ?

C'est le **polymorphisme** : un loup **est un** monstre, donc on peut le ranger dans une variable de type `Monstre`.

Celui qui appelle ne sait pas (et n'a pas besoin de savoir) quel monstre il reçoit : il le fait combattre, et c'est tout.
Et quand le monstre frappe, c'est bien **sa** force (avec **son** bonus) qui compte.
