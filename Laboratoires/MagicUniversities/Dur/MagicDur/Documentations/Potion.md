# Potion.cs — les questions

> 📄 Le code : [Magies/Potions/Potion.cs](../Magies/Potions/Potion.cs) · 📘 LISEZ-MOI : § 2 (la magie)
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Pourquoi `Potion` est abstraite, alors qu'elle est déjà l'enfant d'une classe abstraite ?](#q1)
2. [Pourquoi pas de `Creer()`, et un constructeur `protected` ?](#q2)
3. [Pourquoi `Potion` n'écrit pas `Libelle`, et compile quand même ?](#q3)
4. [Pourquoi `InsererRecette()` retourne la recette ?](#q4)

---

<a id="q1"></a>
## Q1. Pourquoi `Potion` est abstraite, alors qu'elle est déjà l'enfant d'une classe abstraite ?

Parce qu'une potion « tout court », ça n'existe pas : il existe des **élixirs**, des **fioles**, des **philtres**.

Une classe abstraite peut très bien hériter d'une autre classe abstraite :

```
Magie (abstraite)
├── Sort (concrète)
└── Potion (abstraite)
    ├── Elixir (concrète)
    ├── Fiole (concrète)
    └── Philtre (concrète)
```

---

<a id="q2"></a>
## Q2. Pourquoi pas de `Creer()`, et un constructeur `protected` ?

Même principe que `Magie` :

- abstraite → on ne peut pas faire `new Potion(...)` (**erreur CS0144**) → pas de `Creer()` possible ([Magie.md, Q1](Magie.md#q1)) ;
- les **seuls** qui appelleront ce constructeur, ce sont les enfants (`Elixir`, `Fiole`, `Philtre`) avec `: base(...)` → `protected` ([Magie.md, Q2](Magie.md#q2)).

L'effet escalier, cette fois sur **trois** étages :

1. `new Elixir(...)` → remonte dans `Potion(...)` → remonte dans `Magie(...)` ;
2. `Magie` vérifie et remplit `Nom` et `Description` ;
3. on redescend dans `Potion` → `Recette = InsererRecette(recette);` ;
4. on redescend dans `Elixir` → le bonus.

---

<a id="q3"></a>
## Q3. Pourquoi `Potion` n'écrit pas `Libelle`, et compile quand même ?

`Magie` oblige chaque enfant à dire comment on l'appelle (`protected abstract string Libelle`, voir [Magie.md, Q6](Magie.md#q6)).

`Sort` est **obligé** de répondre, sinon **erreur CS0534**. Mais `Potion` est **abstraite elle aussi** :
elle a le droit de ne pas répondre, et l'obligation **passe à ses enfants**.
C'est `Elixir`, `Fiole` et `Philtre` qui devront écrire leur `override`.

Et c'est mieux comme ça : *l'élixir doit avoir une recette* est plus précis que *la potion doit avoir une recette*.

---

<a id="q4"></a>
## Q4. Pourquoi `InsererRecette()` retourne la recette ?

Pour la même raison que `InsererNom()` dans `Magie` ([Magie.md, Q4](Magie.md#q4)) :

`Recette` est en `{ get; }`, sans set → **seul le constructeur** peut la remplir.
`Recette = recette;` dans `InsererRecette()` → **erreur CS0200** (la propriété est en lecture seule).

Donc `InsererRecette()` **vérifie** et **retourne** la recette, et le constructeur la range : `Recette = InsererRecette(recette);`.

Elle est `private` pour la même raison que `InsererNom()` : c'est la cuisine interne de `Potion`, même ses enfants n'y ont pas accès ([Magie.md, Q5](Magie.md#q5)).
