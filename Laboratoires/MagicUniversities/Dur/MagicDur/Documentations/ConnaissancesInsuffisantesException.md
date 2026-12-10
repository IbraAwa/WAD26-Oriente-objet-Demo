# ConnaissancesInsuffisantesException.cs — les questions

> 📄 Le code : [Personnes/ConnaissancesInsuffisantesException.cs](../Personnes/ConnaissancesInsuffisantesException.cs) · 📘 LISEZ-MOI : § 4 (une exception mère et cinq enfants)
>
> Pourquoi des propriétés, et le message dans `: base(...)` ? → [PassageRefuseException.md](PassageRefuseException.md).

## Sommaire

1. [Pourquoi le constructeur reçoit la personne entière ?](#q1)
2. [C'est quoi `:N0` ?](#q2)

---

<a id="q1"></a>
## Q1. Pourquoi le constructeur reçoit la personne entière ?

Parce que le message a besoin de **trois** infos sur elle : le prénom, le nom (pour la phrase), et le matricule (pour la propriété).

```csharp
// avec la personne : 3 paramètres
new ConnaissancesInsuffisantesException(personne, pourcentage, minimum);

// sans : 5 paramètres, et on peut se tromper d'ordre (prénom et nom inversés...)
new ConnaissancesInsuffisantesException(personne.Matricule, personne.Prenom, personne.Nom, pourcentage, minimum);
```

Et ça marche pour un élève, un enseignant **et** le directeur : le paramètre est une `Personne`.

---

<a id="q2"></a>
## Q2. C'est quoi `:N0` ?

Un **format** : le nombre **sans** chiffre après la virgule (N = nombre, 0 = zéro décimale).

```
{pourcentage:N0}   →   33     (au lieu de 33,333333333)
{moyenne:N1}       →   13,7   (un chiffre après la virgule)
```

```
Lina Corbin connaît 15 % des sorts et potions de l'école, il en faut au moins 20 %.
```
