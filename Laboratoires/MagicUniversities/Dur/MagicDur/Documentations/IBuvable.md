# IBuvable.cs — les questions

> 📄 Le code : [Magies/Potions/IBuvable.cs](../Magies/Potions/IBuvable.cs) · 📘 LISEZ-MOI : § 2 (la magie)
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Pourquoi une interface, et pas une classe `Buvable` dont `Elixir` hériterait ?](#q1)
2. [Pourquoi un `I` devant le nom, et un nom en *-able* ?](#q2)
3. [Pourquoi pas de `public`, et pas de code ?](#q3)
4. [Pourquoi `Boire()` retourne un `string` au lieu d'afficher la phrase ?](#q4)
5. [Visual Studio a écrit `class IBuvable` : pourquoi ?](#q5)

---

<a id="q1"></a>
## Q1. Pourquoi une interface, et pas une classe `Buvable` dont `Elixir` hériterait ?

Parce qu'en C#, on ne peut hériter que d'**une** classe : `Elixir` hérite déjà de `Potion`.
Or une potion peut être buvable **et** jetable (le philtre) → avec des classes, impossible.

Avec des interfaces, oui : une classe peut en signer **autant qu'elle veut**.

```csharp
class Philtre : Potion, IBuvable, IJetable, IMalfaisante
//              ^ le parent d'abord, puis les interfaces
```

👉 Une interface, c'est un **contrat**, une **capacité** : « je sais faire ça ».
Une classe dit ce qu'un objet **EST** (un philtre **est** une potion), une interface dit ce qu'il **SAIT FAIRE** (il **sait** se boire).

---

<a id="q2"></a>
## Q2. Pourquoi un `I` devant le nom, et un nom en *-able* ?

- Le **`I`** → convention C# : on voit tout de suite que c'est une interface (comme `IEnumerable`, `IDisposable`...).
- Le **-able** → ce que l'objet **sait faire** : on **peut** la boire.

---

<a id="q3"></a>
## Q3. Pourquoi pas de `public`, et pas de code ?

- **Pas de `public`** : dans une interface, tout est public d'office. Un contrat caché ne servirait à rien.
- **Pas de code, pas d'accolades** : juste la signature et `;`.
  C'est la classe qui signe le contrat qui écrira le code, parce que chaque potion se boit **à sa façon**.

```csharp
string Boire();   // ✅ juste la signature
```

---

<a id="q4"></a>
## Q4. Pourquoi `Boire()` retourne un `string` au lieu d'afficher la phrase ?

Une potion n'a pas à savoir **où** on affiche : console, fenêtre, site web...
C'est `Program.cs` qui décide :

```csharp
Console.WriteLine(buvable.Boire());
```

Le jour où l'école passe en application web, `Elixir` ne change pas : seul l'affichage change.

---

<a id="q5"></a>
## Q5. Visual Studio a écrit `class IBuvable` : pourquoi ?

Parce que le fichier a été créé avec *Ajouter* > *Classe*.

Pour une interface : clic droit > *Ajouter* > *Nouvel élément* > **Interface**.
Si c'est déjà fait, pas de panique : remplacez simplement `class` par `interface`.
