# Personne.cs — les questions

> 📄 Le code : [Entities/Personnes/Personne.cs](../Entities/Personnes/Personne.cs) · 📘 LISEZ-MOI : étapes 12, 13 et 14

## Sommaire

1. [Pourquoi `Personne` est abstraite ?](#q1)
2. [Pourquoi `Matricule` est rempli par un `return`, et `Nom` par un `private set` ?](#q2)
3. [Pourquoi le matricule passe en majuscules ?](#q3)
4. [Pourquoi la liste est `private`, et `Magies` retourne un tableau avec `ToArray()` ?](#q4)
5. [Pourquoi l'âge n'est pas stocké ?](#q5)
6. [Pourquoi `CalculerAnneesEntre()` est `protected` ?](#q6)
7. [`Role` et `PourcentageMagieMinimum` sont `abstract` : à quoi ça sert ?](#q7)
8. [Pourquoi `Apprendre()` lance une `InvalidOperationException`, et pas une `ArgumentException` ?](#q8)

---

<a id="q1"></a>
## Q1. Pourquoi `Personne` est abstraite ?

Une « personne » toute seule n'existe pas dans l'école : c'est **soit** un élève, **soit** un professeur.
Mais ils ont beaucoup en commun (matricule, nom, prénom, naissance, âge, magies connues) → on l'écrit **une fois**, dans le parent.

Même raisonnement que `Magie` : [Magie.md, Q1](Magie.md#q1). Donc, comme `Magie` : constructeur `protected`, pas de `Creer()`.

---

<a id="q2"></a>
## Q2. Pourquoi `Matricule` est rempli par un `return`, et `Nom` par un `private set` ?

Pour que vous voyiez **les deux façons** dans la même classe.

| | `Matricule` | `Nom` |
|---|---|---|
| La propriété | `{ get; }` | `{ get; private set; }` |
| La méthode | `private string InsererMatricule(...)` → **retourne** la valeur | `private void InsererNom(...)` → **remplit** elle-même |
| Le constructeur | `Matricule = InsererMatricule(matricule);` | `InsererNom(nom);` |
| Qui peut la changer plus tard ? | **personne** | n'importe quelle méthode de `Personne` |

- `Nom` → c'est la façon du **cours** (`Demo09.Exception`, `InsertPrenom`), et c'est ce que demande le LISEZ-MOI.
- `Matricule` → c'est la façon de `Magie` : la plus stricte, puisqu'un matricule ne change **jamais**.

Avantages et inconvénients de chacune : [Magie.md, Q4](Magie.md#q4).

---

<a id="q3"></a>
## Q3. Pourquoi le matricule passe en majuscules ?

Pour que `e-001`, `E-001` et `  E-001 ` soient **le même** matricule.

Sinon, la secrétaire pourrait inscrire deux élèves `E-001` et `e-001`, et l'école ne verrait pas le doublon.
En nettoyant **à l'entrée** (`.Trim().ToUpper()`), toutes les comparaisons qui suivent sont simples : `==`.

---

<a id="q4"></a>
## Q4. Pourquoi la liste est `private`, et `Magies` retourne un tableau avec `ToArray()` ?

Si la liste était publique, n'importe qui pourrait faire :

```csharp
lina.Magies.Add(fioleExplosive);   // sans passer par Apprendre() : aucune vérification !
lina.Magies.Clear();               // Lina oublie tout...
```

Donc :

1. la **vraie** liste est `private` : seules les méthodes de `Personne` y touchent ;
2. pour **ajouter** → on passe par `Apprendre()`, qui vérifie ;
3. pour **lire** → `Magies` retourne `_magies.ToArray()` : une **copie**.

Si quelqu'un modifie le tableau reçu, la vraie liste ne bouge pas. Comme `Agence` dans `Demo09`.

Même principe pour les notes de `Eleve` et pour les 5 listes de `Ecole`.

---

<a id="q5"></a>
## Q5. Pourquoi l'âge n'est pas stocké ?

Parce qu'il **change tous les ans** ! Un âge stocké serait faux un an plus tard.
On stocke ce qui ne change pas (la date de naissance), et on **calcule** l'âge à chaque lecture :

```csharp
public int Age => CalculerAnneesEntre(DateNaissance, DateTime.Today);
```

**Le calcul** des années complètes :

1. `fin.Year - debut.Year` → 2026 - 2010 = 16 ;
2. mais si l'anniversaire n'est **pas encore passé** cette année (`fin < debut.AddYears(annees)`), on retire 1.

Zoé, née le 24/12/2010, a donc **15** ans le 10/12/2026, et pas 16.

---

<a id="q6"></a>
## Q6. Pourquoi `CalculerAnneesEntre()` est `protected` ?

Parce que le **même calcul** sert à 3 endroits :

| Où | Pour |
|---|---|
| `Personne` | `Age` |
| `Professeur` | `AnneesDeProfessorat` |
| `Directeur` | `AnneesDeDirection` et la règle des 10 ans |

`Professeur` et `Directeur` sont des **enfants** → ils ont besoin d'y accéder. Mais `Program.cs` n'a rien à en faire.

| | Accessible depuis... |
|---|---|
| `private` | seulement `Personne` → ❌ `Professeur` ne pourrait pas l'utiliser |
| `protected` | `Personne` **et ses enfants** → ✅ |
| `public` | tout le monde → inutile |

---

<a id="q7"></a>
## Q7. `Role` et `PourcentageMagieMinimum` sont `abstract` : à quoi ça sert ?

`Personne` ne sait pas quel est le rôle de quelqu'un, ni combien de magie il doit connaître : **chaque enfant le sait**.

`abstract` → chaque enfant concret est **obligé** de répondre (sinon erreur CS0534).

Et le plus beau, c'est le `ToString()` :

```csharp
return $"[{Matricule}] {Prenom} {Nom}, {Age} ans - {Role}";
```

`Personne` utilise `Role` **sans savoir** quel enfant elle a devant elle : c'est le **polymorphisme**.

```
[E-001] Lina Corbin, 13 ans - élève de 2e année, maison Braise
[P-002] Clémence Ferrand, 47 ans - professeur (Potions) depuis 22 an(s)
[P-001] Edmond Valombre, 64 ans - directeur depuis 15 an(s), professeur (Sortilèges) depuis 40 an(s)
```

Une seule ligne de code, trois résultats différents.

---

<a id="q8"></a>
## Q8. Pourquoi `Apprendre()` lance une `InvalidOperationException`, et pas une `ArgumentException` ?

Parce que la donnée n'est **pas mal remplie** : *Lévitation* est un très bon sort !
Le problème, c'est l'**état** de la personne : elle le connaît **déjà**.

| Exception | Ça veut dire... | Exemple |
|---|---|---|
| `ArgumentException` | « la donnée que tu m'envoies est mauvaise » | un nom vide, une note de 25/20 |
| `InvalidOperationException` | « la donnée est bonne, mais je ne peux pas le faire **maintenant** » | apprendre un sort qu'on connaît déjà |

Et dans `Program.cs`, ça permet d'afficher `[IMPOSSIBLE]` au lieu de `[DONNÉE INVALIDE]` : [Program.md, Q2](Program.md#q2).
