# IJetable.cs — les questions

> 📄 Le code : [Magies/Potions/IJetable.cs](../Magies/Potions/IJetable.cs) · 📘 LISEZ-MOI : § 2 (la magie)
>
> Les bases d'une interface (pourquoi, le `I`, pas de `public`, pas de code) : [IBuvable.md](IBuvable.md).

## Sommaire

1. [Pourquoi `IBuvable` et `IJetable` sont séparées ?](#q1)

---

<a id="q1"></a>
## Q1. Pourquoi `IBuvable` et `IJetable` sont séparées ?

Pourquoi pas une seule interface `IUtilisable`, avec `Boire()` **et** `Lancer()` ?

Parce que l'élixir se boit, mais ne se lance pas.
→ Il serait obligé d'écrire un `Lancer()` qui n'a **aucun sens**.

```csharp
interface IUtilisable
{
    string Boire();
    string Lancer();   // ❌ l'élixir devrait l'écrire quand même...
}
```

> 📌 Une interface = **une** capacité.
> Une classe ne signe que ce qu'elle sait **vraiment** faire.
