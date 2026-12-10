# Orque.cs — les questions

> 📄 Le code : [Personnages/Monstres/Orque.cs](../Personnages/Monstres/Orque.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Les monstres
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.
>
> Pourquoi l'or est tiré dans le constructeur ? Même raison que le cuir du loup → [Loup.md, Q1](Loup.md#q1).

## Sommaire

1. [L'orque et le dragonnet tirent leur or de la même façon : on ne pourrait pas le mettre en commun ?](#q1)

---

<a id="q1"></a>
## Q1. L'orque et le dragonnet tirent leur or de la même façon : on ne pourrait pas le mettre en commun ?

On pourrait, mais **où** ?

- Dans `Monstre` ? Non : le loup n'a pas d'or ([IPorteurDOr.md, Q1](IPorteurDOr.md#q1)).
- Dans une classe `MonstreAvecOr` entre `Monstre` et `Orque` ? Le dragonnet a de l'or **et** du cuir, le loup seulement du cuir :
  il faudrait `MonstreAvecOr`, `MonstreAvecCuir`, `MonstreAvecOrEtCuir`... Ça explose vite.

Ici, la « répétition » tient en **une ligne** (`Or = De.Creer(1, 6).Lance();`) : la copier est plus simple et plus lisible
que de construire une hiérarchie compliquée pour l'éviter.

> 📌 Ne pas se répéter, c'est important. Mais pas au prix d'un code plus compliqué que la répétition elle-même.
