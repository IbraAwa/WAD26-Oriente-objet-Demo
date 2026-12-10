# Enseignant.cs — les questions

> 📄 Le code : [Personnes/Professeurs/Enseignant.cs](../Personnes/Professeurs/Enseignant.cs) · 📘 LISEZ-MOI : § 3 (Enseignant)
>
> Pourquoi `Evaluer()` reçoit un `IEvaluable` et pas un `Eleve` ? → [IExaminateur.md, Q2](IExaminateur.md#q2).

## Sommaire

1. [`Creer()` ne vérifie rien : à quoi il sert ?](#q1)
2. [La propriété `Section` remplit le contrat `IExaminateur` sans rien écrire ?](#q2)
3. [Pourquoi la note est créée avec la section de l'enseignant ?](#q3)

---

<a id="q1"></a>
## Q1. `Creer()` ne vérifie rien : à quoi il sert ?

C'est vrai : `Enseignant` n'a **aucune donnée à lui**. Tout ce qu'il reçoit monte chez les parents, qui vérifient.

Mais on garde `Creer()` pour deux raisons :

1. **La même porte d'entrée partout.** Toutes les classes concrètes se créent avec `Classe.Creer(...)`. Celui qui lit `Program.cs` n'a pas à se demander « celle-ci, c'est `new` ou `Creer()` ? ».
2. **Le jour où une règle arrive** (ex : un enseignant doit avoir un diplôme), on l'ajoute dans `Creer()`, et **personne** n'a à changer sa façon de créer un enseignant.

---

<a id="q2"></a>
## Q2. La propriété `Section` remplit le contrat `IExaminateur` sans rien écrire ?

Oui ! Le contrat demande `Section Section { get; }`.
`Enseignant` **hérite** déjà de `Section` (de `Professeur`), qui est `public` → le contrat est rempli **tout seul**.

Une interface se fiche de savoir **où** est écrit le code : dans la classe ou chez un parent, du moment qu'il existe.

---

<a id="q3"></a>
## Q3. Pourquoi la note est créée avec la section de l'enseignant ?

```csharp
Note note = Note.Creer(Section, dateExamen, sujet, valeur, sur);
//                     ^ la section de l'enseignant, pas un paramètre
```

Parce qu'un enseignant de Potions ne donne **que** des notes de Potions.

Si `Evaluer()` recevait la section en paramètre, Clémence pourrait mettre une note d'Astronomie.
En ne la demandant **pas**, on rend l'erreur **impossible**, au lieu de devoir la vérifier.
