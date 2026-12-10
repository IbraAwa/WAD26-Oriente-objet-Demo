# Directeur.cs — les questions

> 📄 Le code : [Personnes/Professeurs/Directeur.cs](../Personnes/Professeurs/Directeur.cs) · 📘 LISEZ-MOI : § 3 (Directeur)

## Sommaire

1. [Pourquoi `Directeur` hérite de `Professeur`, et pas d'`Enseignant` ?](#q1)
2. [Pourquoi `sealed` ?](#q2)
3. [Pourquoi les 10 ans sont vérifiés dans le constructeur, et la date de nomination dans `Creer()` ?](#q3)
4. [Pourquoi `base.Role` ?](#q4)
5. [70, alors que `Professeur` dit déjà 50 ?](#q5)

---

<a id="q1"></a>
## Q1. Pourquoi `Directeur` hérite de `Professeur`, et pas d'`Enseignant` ?

Parce qu'`Enseignant` a signé `IExaminateur`. Si `Directeur` héritait d'`Enseignant`, il **hériterait du contrat**, et il saurait évaluer.

Or un directeur **ne donne plus d'évaluation**. Il hérite donc de `Professeur` : il a une carrière et une section, mais **pas** le contrat.

```csharp
edmond is IExaminateur   // False
clemence is IExaminateur // True
edmond.Evaluer(...)      // ❌ ne compile pas : le directeur ne sait pas évaluer
```

Pourquoi `Professeur` ne signe pas le contrat : [Professeur.md, Q2](Professeur.md#q2).

---

<a id="q2"></a>
## Q2. Pourquoi `sealed` ?

`sealed` = **scellée** : personne ne peut hériter de `Directeur`.

```csharp
class SousDirecteur : Directeur { }   // ❌ erreur CS0509
```

Un directeur, c'est le bout de la chaîne : il n'y a pas de « sorte de directeur ».
`sealed` le **dit** dans le code, et empêche quelqu'un de bricoler un enfant qui changerait ses règles (70 %, 10 ans).

---

<a id="q3"></a>
## Q3. Pourquoi les 10 ans sont vérifiés dans le constructeur, et la date de nomination dans `Creer()` ?

Même logique que l'âge de l'élève ([Eleve.md, Q1](Eleve.md#q1)) :

| La règle | Elle a besoin de... | Donc |
|---|---|---|
| la nomination n'est pas dans le futur | seulement du paramètre `dateNomination` | dans `Creer()`, **avant** de créer |
| 10 ans entre début de carrière et nomination | `CalculerAnneesEntre()` (une méthode de l'objet) et `DateDebutCarriere` (vérifiée par `Professeur`) | dans le constructeur, **après** `: base(...)` |

L'escalier à **3 marches** : `Directeur` → `Professeur` → `Personne`. Quand on revient dans le constructeur de `Directeur`, les deux étages du dessus sont déjà construits et valides.

---

<a id="q4"></a>
## Q4. Pourquoi `base.Role` ?

Pour **réutiliser** le rôle du professeur au lieu de le réécrire :

```csharp
public override string Role => $"directeur depuis {AnneesDeDirection} an(s), {base.Role}";
//                                                                          ^ "professeur (Sortilèges) depuis 40 an(s)"
```

```
directeur depuis 15 an(s), professeur (Sortilèges) depuis 40 an(s)
```

Si un jour on change la phrase du professeur, le directeur suit automatiquement.

---

<a id="q5"></a>
## Q5. 70, alors que `Professeur` dit déjà 50 ?

C'est la **redéfinition en cascade** (`Demo07`, EXO 04) :

| Classe | `PourcentageMagieMinimum` |
|---|---|
| `Personne` | `abstract` : « chaque enfant me dira » |
| `Professeur` | `override` → **50** |
| `Enseignant` | rien : il garde 50 |
| `Directeur` | `override` **encore** → **70** |

Et c'est toujours la version **la plus basse** qui gagne, même si on regarde l'objet comme une `Personne` :

```csharp
Personne personne = edmond;
Console.WriteLine(personne.PourcentageMagieMinimum);   // 70, et pas 50
```
