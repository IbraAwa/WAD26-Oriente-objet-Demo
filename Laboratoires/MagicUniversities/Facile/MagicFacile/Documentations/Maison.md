# Maison.cs — les questions

> 📄 Le code : [Entities/Maison.cs](../Entities/Maison.cs) · 📘 LISEZ-MOI : étape 11
>
> Pourquoi un constructeur `private` et une méthode `Creer()` ? → [Section.md, Q1](Section.md#q1).

## Sommaire

1. [Une maison a un animal : héritage ou composition ?](#q1)
2. [Une `enum` peut contenir une couleur qui n'existe pas ?](#q2)
3. [Pourquoi `if` + `throw`, et pas `ArgumentNullException.ThrowIfNull(animal)` ?](#q3)

---

<a id="q1"></a>
## Q1. Une maison a un animal : héritage ou composition ?

**Composition.** Une maison **n'est pas** un animal (pas de `Maison : Animal`) : elle **a** un animal.
C'est une propriété dont le type est une autre classe :

```csharp
public Animal Animal { get; }
```

> 📌 Pour s'en souvenir :
> - « **est un** » → héritage : un élève **est une** personne → `Eleve : Personne`
> - « **a un** » → composition : une maison **a un** animal, une note **a une** section → une propriété

---

<a id="q2"></a>
## Q2. Une `enum` peut contenir une couleur qui n'existe pas ?

**Oui**, et c'est un piège peu connu. Derrière, une `enum` est un **nombre** ([Couleur.md, Q3](Couleur.md#q3)).
Et C# laisse convertir n'importe quel nombre :

```csharp
Couleur bizarre = (Couleur)42;   // ✅ ça compile... et ça ne correspond à aucune couleur !
```

C'est pour ça que `Creer()` vérifie avec `Enum.IsDefined(couleur)` : « est-ce que cette valeur fait **vraiment** partie de la liste ? »

Ce n'est pas demandé dans le LISEZ-MOI, mais c'est le principe du labo : **une maison qui existe est forcément valide**.

---

<a id="q3"></a>
## Q3. Pourquoi `if` + `throw`, et pas `ArgumentNullException.ThrowIfNull(animal)` ?

Le LISEZ-MOI propose `ThrowIfNull`, et ça marcherait très bien.

Mais dans ce corrigé, **toutes** les classes (sauf `Note`, pour l'exemple) vérifient avec `if` + `throw` et un message en français.
Une équipe choisit **une** façon de faire, et s'y tient partout : [Note.md, Q3](Note.md#q3).

Et le message est plus clair pour la secrétaire :

```
la maison doit avoir un animal (Parameter 'animal')      ← if + throw
Value cannot be null. (Parameter 'animal')               ← ThrowIfNull
```
