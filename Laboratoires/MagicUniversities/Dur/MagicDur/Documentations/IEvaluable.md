# IEvaluable.cs — les questions

> 📄 Le code : [Personnes/Eleves/IEvaluable.cs](../Personnes/Eleves/IEvaluable.cs) · 📘 LISEZ-MOI : § 4 (une interface par capacité)
>
> Les bases d'une interface : [IBuvable.md](IBuvable.md).

## Sommaire

1. [Deux méthodes `CalculerMoyenne()` avec le même nom ?](#q1)
2. [Pourquoi c'est `Eleve` qui signe ce contrat, et pas `Personne` ?](#q2)

---

<a id="q1"></a>
## Q1. Deux méthodes `CalculerMoyenne()` avec le même nom ?

Oui : c'est une **surcharge**. Même nom, **paramètres différents**. Comme les constructeurs de `Demo10`.

```csharp
double CalculerMoyenne();                  // la moyenne générale
double CalculerMoyenne(Section section);   // la moyenne dans UNE section
```

C# choisit la bonne selon ce qu'on lui donne :

```csharp
lina.CalculerMoyenne()          // 13,7 → la première
lina.CalculerMoyenne(potions)   // 14,5 → la deuxième
```

---

<a id="q2"></a>
## Q2. Pourquoi c'est `Eleve` qui signe ce contrat, et pas `Personne` ?

Parce qu'un professeur ne reçoit **pas** de notes. Si `Personne` signait `IEvaluable`, tous ses enfants (professeurs compris) devraient avoir des notes et une moyenne.

Même règle que pour `IExaminateur` : on signe au niveau où **tous** les enfants peuvent respecter le contrat ([Professeur.md, Q2](Professeur.md#q2)).

Et demain, si l'école évalue autre chose qu'un élève (une maison entière ?), il suffira que cette classe signe `IEvaluable` : les enseignants pourront l'évaluer sans rien changer ([IExaminateur.md, Q2](IExaminateur.md#q2)).
