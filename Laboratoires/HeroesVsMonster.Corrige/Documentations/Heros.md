# Heros.cs — les questions

> 📄 Le code : [Personnages/Heros/Heros.cs](../Personnages/Heros/Heros.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Les héros, Le butin et le repos
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.
>
> Pourquoi abstraite ? Même raison que `Personnage` : un héros est **toujours** un humain ou un nain → [Personnage.md, Q1](Personnage.md#q1).

## Sommaire

1. [On peut redéfinir `Nom` avec une propriété qui a sa propre valeur ?](#q1)
2. [Pourquoi `Or` et `Cuir` ont un `private set` ?](#q2)
3. [Comment le héros sait si le monstre a de l'or ou du cuir ?](#q3)
4. [`PointsDeVie` a un `private set` dans `Personnage` : comment le héros se soigne ?](#q4)
5. [Pourquoi le héros vérifie qu'il avance d'une seule case, mais pas les bords de la forêt ?](#q5)

---

<a id="q1"></a>
## Q1. On peut redéfinir `Nom` avec une propriété qui a sa propre valeur ?

Oui. Dans `Personnage`, `Nom` est `virtual` et calculé (`=> Espece`).
Dans `Heros`, on le redéfinit avec une propriété **sans set**, remplie dans le constructeur :

```csharp
public override string Nom { get; }

protected Heros(string nom, int x, int y) : base(x, y)
{
    Nom = InsererNom(nom);
}
```

Un `override` n'est pas obligé d'être écrit de la même façon que le parent : il doit juste avoir le même nom et le même type.

---

<a id="q2"></a>
## Q2. Pourquoi `Or` et `Cuir` ont un `private set` ?

Le butin **change** (il augmente à chaque monstre dépouillé), mais **seulement** par les règles du héros.

```csharp
heros.Or = 9999;            // ❌ ne compile pas
heros.Depouiller(monstre);  // ✅ seulement si le monstre est mort et pas encore dépouillé
```

---

<a id="q3"></a>
## Q3. Comment le héros sait si le monstre a de l'or ou du cuir ?

Il **demande** au monstre s'il signe le contrat, avec `is` :

```csharp
if (monstre is IPorteurDOr porteurDOr)
    Or += porteurDOr.Or;

if (monstre is IDepecable depecable)
    Cuir += depecable.Cuir;
```

- un loup → seulement le deuxième `if` ;
- un orque → seulement le premier ;
- un dragonnet → les deux.

Le héros ne connaît **ni** `Loup`, **ni** `Orque`, **ni** `Dragonnet` : seulement les capacités.
Demain, un *troll* qui porte de l'or signe `IPorteurDOr`, et le héros le dépouille **sans changer une ligne**.

---

<a id="q4"></a>
## Q4. `PointsDeVie` a un `private set` dans `Personnage` : comment le héros se soigne ?

Le `private set` est privé à `Personnage` : `Heros` ne peut **pas** écrire `PointsDeVie = ...`.

Il passe donc par une méthode `protected` du parent : `RestaurerPointsDeVie()`.
`Personnage` garde le contrôle de ses PV, et ses enfants ont juste le droit de demander « remets les PV au maximum ».

Et pourquoi `SeReposer()` est dans `Heros` et pas dans `Personnage` ? Parce que le LISEZ-MOI dit que ce sont **les héros** qui se reposent.

---

<a id="q5"></a>
## Q5. Pourquoi le héros vérifie qu'il avance d'une seule case, mais pas les bords de la forêt ?

**Chaque règle va dans la classe qui a les informations pour la vérifier.**

| Règle | Qui sait ? | Où ? |
|---|---|---|
| on avance d'une case à la fois | le héros (il connaît sa position) | `Heros.Deplacer()` |
| on ne sort pas de la forêt | la forêt (elle connaît sa taille) | `Foret.DeplacerHeros()` |

Le héros ne sait pas qu'il est dans une forêt de 15 sur 15 : dans l'exercice de base, il n'y a même pas de forêt !
