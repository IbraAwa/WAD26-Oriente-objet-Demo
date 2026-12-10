# Professeur.cs — les questions

> 📄 Le code : [Personnes/Professeurs/Professeur.cs](../Personnes/Professeurs/Professeur.cs) · 📘 LISEZ-MOI : § 3 (Professeur)

## Sommaire

1. [Pourquoi `Professeur` est abstraite ?](#q1)
2. [Pourquoi `Professeur` ne signe pas `IExaminateur` ?](#q2)
3. [Comment on peut vérifier la règle des 18 ans, qui dépend de la date de naissance ?](#q3)
4. [Pourquoi `Role` et `PourcentageMagieMinimum` sont redéfinis ici, et pas dans `Enseignant` ?](#q4)

---

<a id="q1"></a>
## Q1. Pourquoi `Professeur` est abstraite ?

Dans l'école, un professeur est **toujours** l'un ou l'autre :

- un **enseignant**, qui donne cours et évalue les élèves ;
- le **directeur**, qui est professeur lui aussi, mais qui dirige et n'évalue plus.

Un professeur « tout court » n'existe pas → abstraite, avec deux enfants.

```
Personne (abstraite)
├── Eleve
└── Professeur (abstraite)
    ├── Enseignant
    └── Directeur (sealed)
```

---

<a id="q2"></a>
## Q2. Pourquoi `Professeur` ne signe pas `IExaminateur` ?

Parce qu'un enfant **hérite de tout**, y compris des contrats signés par son parent.

Si `Professeur` signait `IExaminateur`, `Directeur` le serait aussi... et on ne peut **pas** « dé-signer » un contrat dans un enfant.
Or le directeur **ne doit pas** évaluer.

→ Le contrat est signé **plus bas**, par `Enseignant` seulement.

> 📌 On signe une interface au niveau où **tous** les enfants peuvent la respecter.

Résultat : `edmond is IExaminateur` → `False`, et `edmond.Evaluer(...)` ne compile même pas.

---

<a id="q3"></a>
## Q3. Comment on peut vérifier la règle des 18 ans, qui dépend de la date de naissance ?

Grâce à l'**effet escalier** : `: base(...)` s'exécute **avant** le corps du constructeur de `Professeur`.

Quand on arrive dans `InsererDateDebutCarriere()`, `Personne` a **déjà** vérifié et rempli `DateNaissance`. On peut l'utiliser :

```csharp
if (dateDebutCarriere < DateNaissance.AddYears(18))   // DateNaissance.AddYears(18) = le jour de ses 18 ans
```

C'est une règle qui **dépend d'une autre donnée** : elle ne peut se vérifier qu'une fois l'autre donnée connue.

---

<a id="q4"></a>
## Q4. Pourquoi `Role` et `PourcentageMagieMinimum` sont redéfinis ici, et pas dans `Enseignant` ?

`Personne` les a déclarés `abstract` : un enfant **concret** doit y répondre ([Personne.md, Q7](Personne.md#q7)).

`Professeur` est abstraite : elle n'y est **pas obligée**... mais elle **peut** répondre pour ses enfants.
Comme `Enseignant` et `Directeur` partagent la même base (« professeur (Potions) depuis 22 an(s) », 50 %), on l'écrit **une fois** ici.

- `Enseignant` ne redéfinit rien : il **garde** la version de `Professeur`.
- `Directeur` la redéfinit **encore** (70 %, et « directeur depuis... ») : [Directeur.md, Q5](Directeur.md#q5).
