# Fiole.cs — les questions

> 📄 Le code : [Magies/Potions/Fiole.cs](../Magies/Potions/Fiole.cs) · 📘 LISEZ-MOI : § 2 (la magie)
>
> La fiole est construite **exactement** comme l'élixir. Toutes les questions sur `Creer()`, `public`, `Libelle`... : [Elixir.md](Elixir.md).

## Sommaire

1. [`Fiole` ressemble beaucoup à `Elixir` : on ne pourrait pas mettre ce code en commun ?](#q1)

---

<a id="q1"></a>
## Q1. `Fiole` ressemble beaucoup à `Elixir` : on ne pourrait pas mettre ce code en commun ?

C'est **déjà fait** ! Tout ce qui est commun est déjà monté chez les parents :

| Ce qui est commun | Où c'est écrit |
|---|---|
| le nom, la description, leurs vérifications | `Magie` |
| la recette, sa vérification | `Potion` |
| l'affichage (`ToString()`) | `Magie` et `Potion` |

Ce qui reste dans `Fiole`, c'est ce qui **lui appartient** :

| | `Elixir` | `Fiole` |
|---|---|---|
| ce qu'elle sait faire | se **boire** (`IBuvable`) | se **lancer** (`IJetable`) |
| ce qu'elle fait | **donne** (`Bonus`) | **retire** (`Malus`) |
| son libellé | « l'élixir » | « la fiole » |

Ça se ressemble dans la **forme**, mais ce n'est pas le **même** code : ce ne sont pas les mêmes propriétés, ni les mêmes méthodes.
Les mettre en commun voudrait dire donner un `Lancer()` à l'élixir... exactement ce qu'on a refusé dans [IJetable.md, Q1](IJetable.md#q1).
