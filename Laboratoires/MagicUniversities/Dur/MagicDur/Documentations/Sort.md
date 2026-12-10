# Sort.cs — les questions

> 📄 Le code : [Magies/Sort.cs](../Magies/Sort.cs) · 📘 LISEZ-MOI : § 2 (la magie)
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Pourquoi `Sort` a une méthode `Creer()`, alors que `Magie` n'en a pas ?](#q1)
2. [Pourquoi `Creer()` ne vérifie pas le nom et la description ?](#q2)
3. [Que fait `: base(nom, description)` ?](#q3)
4. [Pourquoi `Libelle => "le sort"` ?](#q4)
5. [Pourquoi `base.ToString()` ? Et c'est quoi `\"` ?](#q5)

---

<a id="q1"></a>
## Q1. Pourquoi `Sort` a une méthode `Creer()`, alors que `Magie` n'en a pas ?

Parce que `Sort` est une classe **concrète** : on crée vraiment des sorts.
→ Même principe que `Section` et `Note` : constructeur `private` + méthode `public static Creer()` ([Section.md, Q1](Section.md#q1)).

`Magie`, elle, est **abstraite** : un `Creer()` y est impossible ([Magie.md, Q1](Magie.md#q1)).

| La classe | Le constructeur | La vérification |
|---|---|---|
| abstraite (`Magie`) | `protected` | des méthodes `private Inserer...()` |
| concrète (`Sort`) | `private` | une méthode `public static Creer()` |

---

<a id="q2"></a>
## Q2. Pourquoi `Creer()` ne vérifie pas le nom et la description ?

Parce que ce n'est **pas son travail** : le nom et la description appartiennent à `Magie`.

`Creer()` vérifie **uniquement** ce qui appartient au sort : **l'incantation**.

On ne recopie **pas** ici les vérifications du nom et de la description : grâce à `: base(...)`, elles sont faites de toute façon.
`new Sort(...)` → `: base(...)` → `Magie` vérifie → si le nom est vide, l'exception part de `Magie`, et le sort n'est jamais créé.

(Pourquoi c'est mieux que de recopier : [Magie.md, Q3](Magie.md#q3).)

---

<a id="q3"></a>
## Q3. Que fait `: base(nom, description)` ?

C'est l'**effet escalier** (`Demo10.Constructeur`) :

1. on **remonte** d'abord dans `Magie`, qui vérifie et remplit `Nom` et `Description` ;
2. puis on **redescend** dans les accolades du constructeur de `Sort`.

Quand on arrive dans les accolades, la partie `Magie` est **déjà construite et valide**.
Il ne reste plus qu'à remplir ce qui est propre au sort : `Incantation = incantation;`.

---

<a id="q4"></a>
## Q4. Pourquoi `Libelle => "le sort"` ?

`Magie` oblige chaque enfant à dire comment on l'appelle (`protected abstract string Libelle`).
`override` → `Sort` répond : « le sort ».

Grâce à ça, si le nom est vide, `Magie` affiche *le sort doit avoir un nom* au lieu de *le nom de la magie est obligatoire*.
(Tout le principe : [Magie.md, Q6](Magie.md#q6).)

⚠️ Le texte est **fixe** (pas d'`Incantation` dedans) : cette propriété est lue **avant** que le constructeur de `Sort` ait rempli `Incantation`.
(Le piège expliqué : [Magie.md, Q7](Magie.md#q7).)

---

<a id="q5"></a>
## Q5. Pourquoi `base.ToString()` ? Et c'est quoi `\"` ?

`base.ToString()` → on **réutilise** le `ToString()` de `Magie` au lieu de le réécrire.
Si un jour on change l'affichage du nom, on le change **une fois** dans `Magie`, et `Sort` suit.

`\"` → pour écrire un guillemet **à l'intérieur** d'un texte (sinon C# croit que le texte s'arrête là).

```
Sort : Lévitation
   -> Fait flotter un objet dans les airs
   -> incantation : "Aerolevis"
```
