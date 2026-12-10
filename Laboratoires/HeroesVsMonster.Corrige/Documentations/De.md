# De.cs — les questions

> 📄 Le code : [Des/De.cs](../Des/De.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Contraintes (la classe `De`)
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Pourquoi un constructeur `private` et une méthode `Creer()` ?](#q1)
2. [Pourquoi `Random.Shared`, et pas `new Random()` ?](#q2)
3. [Pourquoi `Maximum + 1` ?](#q3)

---

<a id="q1"></a>
## Q1. Pourquoi un constructeur `private` et une méthode `Creer()` ?

Pour qu'un dé **invalide** ne puisse **jamais** exister.

- Le constructeur est `private` : personne ne peut faire `new De(...)` de l'extérieur.
- La seule porte d'entrée, c'est `De.Creer(...)`, qui **vérifie** d'abord, et ne construit le dé que si tout est bon.

```csharp
De de6 = De.Creer(1, 6);   // ✅
De bizarre = De.Creer(6, 1); // ❌ ArgumentOutOfRangeException : le maximum doit être plus grand
De interdit = new De(1, 6);  // ❌ ne compile pas : le constructeur est private
```

**✅ Avantages** : la règle est écrite **une seule fois**, et le nom `Creer` dit clairement « ici, on vérifie ».

**❌ Inconvénients** : une ligne de plus à écrire, et c'est moins connu des débutants que le simple `new`.

> 📌 C'est la même façon de faire dans **toutes** les classes concrètes du corrigé (`Humain`, `Loup`, `Combat`, `Foret`...).

---

<a id="q2"></a>
## Q2. Pourquoi `Random.Shared`, et pas `new Random()` ?

`Random.Shared` est **un seul** générateur de hasard, partagé par tout le programme, prêt à l'emploi.

Avec `new Random()` dans `Lance()`, on créerait un générateur **à chaque lancer**. Ça marche aujourd'hui,
mais dans les anciennes versions de .NET, deux `new Random()` créés en même temps donnaient **les mêmes nombres** :
tous les dés tombaient sur la même face !

> 📌 Le LISEZ-MOI dit « la classe `Random` devrait vous aider » : c'est bien elle, et elle n'est utilisée **qu'ici**.
> Tout le reste du programme passe par `De` : le hasard est rangé à **un seul endroit**.

---

<a id="q3"></a>
## Q3. Pourquoi `Maximum + 1` ?

Parce que `Next(min, max)` donne un nombre entre `min` **compris** et `max` **exclu**.

```csharp
Random.Shared.Next(1, 6)   // donne 1, 2, 3, 4 ou 5 → jamais 6 !
Random.Shared.Next(1, 7)   // donne 1 à 6 ✅
```

Le `+ 1` permet d'écrire `De.Creer(1, 6)` comme on le dit en vrai : « un dé de 1 à 6 ».
