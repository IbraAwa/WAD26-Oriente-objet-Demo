# IBienfaisante.cs — les questions

> 📄 Le code : [Magies/Potions/IBienfaisante.cs](../Magies/Potions/IBienfaisante.cs) · 📘 LISEZ-MOI : § 2 (la magie)
>
> Les bases d'une interface (pourquoi, le `I`, pas de `public`, pas de code) : [IBuvable.md](IBuvable.md).

## Sommaire

1. [Une interface peut contenir une propriété ?](#q1)
2. [`{ get; }` dans une interface, c'est une propriété comme dans une classe ?](#q2)

---

<a id="q1"></a>
## Q1. Une interface peut contenir une propriété ?

Oui. Une interface ne contient pas que des méthodes : elle peut aussi **exiger une propriété**.

```csharp
string Bonus { get; }   // "on doit pouvoir LIRE ton bonus" : "+4 points de vie"
```

---

<a id="q2"></a>
## Q2. `{ get; }` dans une interface, c'est une propriété comme dans une classe ?

**Non.** Dans une classe, `{ get; }` crée une vraie propriété qui **stocke** une valeur.
Dans une interface, **rien n'est stocké** : c'est juste le contrat qui dit « on doit pouvoir lire ton bonus ».

C'est la classe (`Elixir`) qui déclarera la vraie propriété :

```csharp
public string Bonus { get; }
```

Le contrat ne parle pas de `set` → la classe est libre de ne pas en mettre.
Et chez nous, un bonus ne change jamais.
