# IMalfaisante.cs — les questions

> 📄 Le code : [Magies/Potions/IMalfaisante.cs](../Magies/Potions/IMalfaisante.cs) · 📘 LISEZ-MOI : § 2 (la magie)
>
> Même principe que `IBienfaisante` : [IBienfaisante.md](IBienfaisante.md).
> Les bases d'une interface : [IBuvable.md](IBuvable.md).

## Sommaire

1. [Pourquoi la fiole et le philtre signent le même contrat ?](#q1)

---

<a id="q1"></a>
## Q1. Pourquoi la fiole et le philtre signent le même contrat ?

Parce qu'ils savent faire la même chose : **retirer** quelque chose (`-6 points de vie`, `endormi pendant une heure`).

Deux classes **différentes**, un **même** contrat.
→ Plus tard, on pourra écrire :

```csharp
if (magie is IMalfaisante malfaisante)
    Console.WriteLine(malfaisante.Malus);
```

... **sans savoir** si c'est une fiole ou un philtre. Et le jour où on ajoute un poison, il suffira qu'il signe `IMalfaisante` : ce code marchera sans le toucher.
