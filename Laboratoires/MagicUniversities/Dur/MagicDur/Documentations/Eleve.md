# Eleve.cs — les questions

> 📄 Le code : [Personnes/Eleves/Eleve.cs](../Personnes/Eleves/Eleve.cs) · 📘 LISEZ-MOI : § 2 (les personnes) et § 3 (Élève)
>
> Pourquoi un constructeur `private` et une méthode `Creer()` ? → [Section.md, Q1](Section.md#q1).
> Pourquoi la liste des notes est `private` ? → même principe que les magies : [Personne.md, Q4](Personne.md#q4).

## Sommaire

1. [Pourquoi l'âge est vérifié dans le constructeur, et pas dans `Creer()` ?](#q1)
2. [Pourquoi `Annee` a un `private set`, alors que `Maison` n'a pas de set ?](#q2)
3. [Pourquoi `InsererAnnee()` ne retourne rien, alors que `InsererNom()` de `Magie` retourne le nom ?](#q3)
4. [Pourquoi `PourcentagePourLAnnee()` est `private static` ?](#q4)
5. [Pourquoi la moyenne se calcule avec les `Sur20` ?](#q5)
6. [Pourquoi l'élève reçoit son pourcentage, au lieu de le calculer lui-même ?](#q6)
7. [Pourquoi trois exceptions différentes dans `PasserAnneeSuivante()` ?](#q7)

---

<a id="q1"></a>
## Q1. Pourquoi l'âge est vérifié dans le constructeur, et pas dans `Creer()` ?

Parce que pour connaître l'âge, il faut **l'objet**.

`Age` est une propriété de `Personne`, calculée à partir de `DateNaissance`.
Dans `Creer()`, qui est `static`, l'objet n'existe pas encore → pas d'`Age`.

Dans le constructeur, **après** `: base(...)`, c'est possible. Rappelez-vous l'effet escalier (`Demo10`) :

1. `: base(...)` → `Personne` vérifie et remplit le matricule, le nom, le prénom, **la date de naissance** ;
2. on redescend dans le constructeur d'`Eleve` → la partie `Personne` est **déjà construite** → `Age` fonctionne.

> 📌 Ce que `Creer()` vérifie : ce qui ne dépend **que des paramètres** (la maison n'est pas `null`).
> Ce que le constructeur vérifie : ce qui a besoin de la **partie parent déjà construite** (l'âge).

Et le résultat est le même : si l'élève a 10 ans, l'exception part du constructeur, et l'élève n'existe jamais.

---

<a id="q2"></a>
## Q2. Pourquoi `Annee` a un `private set`, alors que `Maison` n'a pas de set ?

| | Ça change ? | Donc |
|---|---|---|
| `Maison` | **jamais** : un élève ne change pas de maison | `{ get; }` |
| `Annee` | **oui**, quand l'élève passe dans l'année supérieure | `{ get; private set; }` |

`private set` → l'année peut changer, mais **seulement** par une méthode d'`Eleve` (`PasserAnneeSuivante()`), qui vérifie les règles.

```csharp
lina.Annee = 5;   // ❌ erreur CS0272 : le set est private, Program.cs ne peut pas tricher
```

---

<a id="q3"></a>
## Q3. Pourquoi `InsererAnnee()` ne retourne rien, alors que `InsererNom()` de `Magie` retourne le nom ?

Parce qu'on en a besoin **deux fois** :

1. dans le constructeur → `InsererAnnee(annee);`
2. dans `PasserAnneeSuivante()` → `InsererAnnee(Annee + 1);`

Avec `{ get; }` + une méthode qui retourne, seul le **constructeur** pourrait remplir `Annee` → impossible de la changer dans `PasserAnneeSuivante()`.

Avec `{ get; private set; }` + une méthode qui remplit elle-même, on **réutilise** la même vérification (« entre 1 et 7 ») aux deux endroits.

> 📌 La propriété ne change jamais → `{ get; }` + `Inserer` qui retourne (`Magie`, `Matricule`).
> La propriété change, par une méthode de la classe → `{ get; private set; }` + `Inserer` qui remplit (`Annee`, `Nom`).

Plus de détails : [Magie.md, Q4](Magie.md#q4).

---

<a id="q4"></a>
## Q4. Pourquoi `PourcentagePourLAnnee()` est `private static` ?

- **`private`** → c'est la cuisine interne d'`Eleve`.
- **`static`** → elle n'utilise **aucune donnée** de l'élève : elle reçoit l'année en paramètre, et retourne un pourcentage.

Et c'est justement ce qui la rend utile **deux fois** :

```csharp
PourcentagePourLAnnee(Annee)       // l'année actuelle    → PourcentageMagieMinimum
PourcentagePourLAnnee(Annee + 1)   // l'année SUIVANTE    → PasserAnneeSuivante()
```

Si elle lisait directement `Annee`, elle ne pourrait jamais répondre pour l'année suivante.

---

<a id="q5"></a>
## Q5. Pourquoi la moyenne se calcule avec les `Sur20` ?

Parce que les notes ne sont pas toutes sur le même total : un 7/10 et un 15/20, ça ne s'additionne pas tel quel.

```
(7 + 15) / 2 = 11     ❌ ça ne veut rien dire
(14 + 15) / 2 = 14,5  ✅ tout est ramené sur 20 d'abord
```

C'est à ça que sert la propriété calculée `Sur20` de `Note` : [Note.md, Q5](Note.md#q5).

---

<a id="q6"></a>
## Q6. Pourquoi l'élève reçoit son pourcentage, au lieu de le calculer lui-même ?

Parce qu'il **ne peut pas** : pour savoir quel pourcentage du grimoire il connaît, il faut connaître **le grimoire de l'école**. L'élève ne le connaît pas.

> 📌 Chacun son travail :
> - **l'école** fournit l'info qu'elle seule possède (le grimoire) → `CalculerPourcentageConnu(eleve)` ;
> - **l'élève** applique ses propres règles (année, moyenne, minimum de l'année suivante).

C'est l'école qui appelle : `eleve.PasserAnneeSuivante(CalculerPourcentageConnu(eleve));` (voir `Ecole.FairePasserAnneeSuivante()`).

---

<a id="q7"></a>
## Q7. Pourquoi trois exceptions différentes dans `PasserAnneeSuivante()` ?

Parce que ce sont trois raisons **différentes**, et celui qui attrape l'erreur peut vouloir réagir différemment :

| La situation | L'exception | Pourquoi celle-là |
|---|---|---|
| déjà en 7e année | `InvalidOperationException` | l'action est impossible **dans l'état** de l'élève ([Personne.md, Q8](Personne.md#q8)) |
| moyenne sous 10 | `PassageRefuseException` | une **règle de l'école** dit non |
| pas assez de magie | `ConnaissancesInsuffisantesException` | une autre **règle de l'école** dit non |

L'ordre compte aussi : inutile de calculer la moyenne d'une élève de 7e année.
