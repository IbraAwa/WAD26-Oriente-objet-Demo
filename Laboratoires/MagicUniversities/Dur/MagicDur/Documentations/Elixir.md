# Elixir.cs — les questions

> 📄 Le code : [Magies/Potions/Elixir.cs](../Magies/Potions/Elixir.cs) · 📘 LISEZ-MOI : § 2 (la magie)
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.
>
> Pourquoi un constructeur `private` et une méthode `Creer()` ? → [Section.md, Q1](Section.md#q1).
> Pourquoi `Creer()` ne vérifie que le bonus ? → même raison que pour le sort : [Sort.md, Q2](Sort.md#q2).

## Sommaire

1. [Pourquoi `Potion` d'abord, puis les interfaces ? Et on peut en signer plusieurs ?](#q1)
2. [Pourquoi `Bonus` et `Boire()` sont `public`, alors que dans l'interface il n'y a pas de `public` ?](#q2)
3. [Visual Studio avait écrit `=> throw new NotImplementedException();` : c'est quoi ?](#q3)
4. [Pourquoi le message est écrit en dur, et n'utilise pas `Libelle` ?](#q4)

---

<a id="q1"></a>
## Q1. Pourquoi `Potion` d'abord, puis les interfaces ? Et on peut en signer plusieurs ?

```csharp
class Elixir : Potion, IBuvable, IBienfaisante
//             ^ le parent      ^ les interfaces
```

- **Une seule** classe parent, et elle se met **toujours en premier**. Sinon → erreur de compilation.
- Autant d'interfaces qu'on veut, après, dans n'importe quel ordre.

On lit la ligne comme une phrase : un élixir **EST** une potion, qui **SAIT** se boire et **SAIT** faire du bien.

---

<a id="q2"></a>
## Q2. Pourquoi `Bonus` et `Boire()` sont `public`, alors que dans l'interface il n'y a pas de `public` ?

Dans l'interface, tout est **public d'office** ([IBuvable.md, Q3](IBuvable.md#q3)) : on ne l'écrit pas.

Mais dans la **classe**, c'est l'inverse : sans rien, un membre est `private`.
Or un contrat doit pouvoir être utilisé **de l'extérieur** (`buvable.Boire()` dans `Program.cs`).
→ La classe doit écrire `public`. Sinon → erreur : `Elixir` ne remplit pas le contrat `IBuvable`.

---

<a id="q3"></a>
## Q3. Visual Studio avait écrit `=> throw new NotImplementedException();` : c'est quoi ?

Quand on signe une interface, **Ctrl+.** > *Implémenter l'interface* écrit tout seul les membres du contrat.
Mais Visual Studio ne sait pas **quoi** mettre dedans. Alors il met un code qui plante exprès :

```csharp
public string Bonus => throw new NotImplementedException();   // « pas encore écrit ! »
```

C'est un **pense-bête** : ça compile, mais si on l'appelle, ça plante avec un message clair.
👉 À **remplacer** par le vrai code. Un `NotImplementedException` qui reste dans un projet terminé, c'est un oubli.

Ici, `Bonus` devient une vraie propriété **sans set**, remplie par le constructeur :

```csharp
public string Bonus { get; }
```

---

<a id="q4"></a>
## Q4. Pourquoi le message est écrit en dur, et n'utilise pas `Libelle` ?

Parce que `Creer()` est **`static`** : quand elle tourne, **il n'y a pas encore d'objet** ([Section.md, Q4](Section.md#q4)).
Or `Libelle` appartient à un **objet** (c'est la réponse d'un élixir précis).

```csharp
public static Elixir Creer(...)
{
    throw new ArgumentNullException(nameof(bonus), $"{Libelle} doit donner quelque chose");   // ❌ erreur CS0120
}
```

→ Dans une méthode `static`, on écrit le texte en dur : `"l'élixir doit donner quelque chose"`.

Dans `Magie` et `Potion`, ça marche, parce que `InsererNom()` et `InsererRecette()` sont appelées **par le constructeur** : l'objet est déjà en train de se construire.
