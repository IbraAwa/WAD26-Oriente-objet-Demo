# Animal.cs — les questions

> 📄 Le code : [Maisons/Animal.cs](../Maisons/Animal.cs) · 📘 LISEZ-MOI : § 2 (les maisons)
>
> Pourquoi un constructeur `private` et une méthode `Creer()` ? → [Section.md, Q1](Section.md#q1).

## Sommaire

1. [Pourquoi `Animal` n'est pas abstraite, alors que `Magie` l'est ?](#q1)

---

<a id="q1"></a>
## Q1. Pourquoi `Animal` n'est pas abstraite, alors que `Magie` l'est ?

Une classe est **abstraite** quand on ne crée **jamais** d'objet « tout court » avec elle.

| | On crée des objets « tout court » ? | Des enfants avec quelque chose en plus ? | Abstraite ? |
|---|---|---|---|
| `Magie` | ❌ jamais : c'est soit un sort, soit une potion | ✅ le sort a une incantation, la potion une recette | ✅ oui |
| `Animal` | ✅ un phénix, un cerf... | ❌ un phénix n'a rien de plus qu'un cerf : un nom, une description | ❌ non |

Pas besoin d'enfants → pas besoin d'abstraction.

> 📌 On ne rend pas une classe abstraite « au cas où ». On le fait quand **l'objet tout seul n'a pas de sens**.
