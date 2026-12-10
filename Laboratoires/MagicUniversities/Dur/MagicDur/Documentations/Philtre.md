# Philtre.cs — les questions

> 📄 Le code : [Magies/Potions/Philtre.cs](../Magies/Potions/Philtre.cs) · 📘 LISEZ-MOI : § 2 (la magie)
>
> Le philtre est construit **exactement** comme l'élixir. Toutes les questions sur `Creer()`, `public`, `Libelle`... : [Elixir.md](Elixir.md).

## Sommaire

1. [Une classe peut vraiment signer 3 interfaces ?](#q1)
2. [Un seul `Malus` pour `IMalfaisante`, alors que le philtre se boit **et** se lance ?](#q2)

---

<a id="q1"></a>
## Q1. Une classe peut vraiment signer 3 interfaces ?

Oui, autant qu'elle veut. C'est **toute la force** des interfaces ([IBuvable.md, Q1](IBuvable.md#q1)).

```csharp
class Philtre : Potion, IBuvable, IJetable, IMalfaisante
```

Le philtre doit simplement remplir **tous** les contrats qu'il signe :

| Il signe | Il doit écrire |
|---|---|
| `IBuvable` | `Boire()` |
| `IJetable` | `Lancer()` |
| `IMalfaisante` | `Malus` |

Il en manque un ? → `Philtre` est souligné en rouge, et ne compile pas.

Et du coup, dans `Program.cs`, **les deux** tests sont vrais pour un philtre :

```csharp
if (magie is IBuvable buvable)   Console.WriteLine(buvable.Boire());    // ✅ le philtre passe ici
if (magie is IJetable jetable)   Console.WriteLine(jetable.Lancer());   // ✅ ET ici
```

---

<a id="q2"></a>
## Q2. Un seul `Malus` pour `IMalfaisante`, alors que le philtre se boit **et** se lance ?

Oui : le **malus** est le même (*endormi pendant une heure*). Ce qui change, c'est **sur qui** il tombe.

```
Tu bois Philtre de sommeil... endormi pendant une heure pour toi !
Tu lances Philtre de sommeil : endormi pendant une heure pour ta cible !
```

→ Une seule propriété `Malus`, mais deux méthodes qui l'utilisent chacune **à leur façon**.
C'est pour ça que l'interface demande des **méthodes** (`Boire()`, `Lancer()`) et pas juste des textes : chaque classe décide de la phrase.
