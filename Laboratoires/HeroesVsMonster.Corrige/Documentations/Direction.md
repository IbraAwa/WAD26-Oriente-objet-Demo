# Direction.cs — les questions

> 📄 Le code : [Forets/Direction.cs](../Forets/Direction.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Exercice supplémentaire
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Pourquoi une `enum`, et pas un `string` `"haut"`, `"bas"`... ?](#q1)

---

<a id="q1"></a>
## Q1. Pourquoi une `enum`, et pas un `string` `"haut"`, `"bas"`... ?

Avec un `string`, on peut écrire n'importe quoi : `"HAUT"`, `"hautt"`, `"nord"`... et le compilateur ne dit rien.

Avec une `enum`, il n'y a que **4** valeurs possibles, et une faute de frappe ne compile pas :

```csharp
foret.DeplacerHeros(Direction.Haut);    // ✅
foret.DeplacerHeros(Direction.Hautt);   // ❌ erreur de compilation
```

Visual Studio propose même les 4 valeurs quand on tape `Direction.`.
