# Program.cs — les questions

> 📄 Le code : [Program.cs](../Program.cs) · 📘 LISEZ-MOI : § 5 (l'application console)

## Sommaire

1. [Pourquoi un seul `try / catch`, autour du `switch` ?](#q1)
2. [Pourquoi l'ordre des `catch` compte ?](#q2)
3. [Pourquoi pas de `try / catch` dans `InscrireEleve()` ?](#q3)
4. [Les méthodes `Demander...()` ne vérifient que le format : et les règles ?](#q4)
5. [Pourquoi toutes ces méthodes sont `static`, et tout en bas ?](#q5)
6. [Pourquoi tester `Connait()` avant d'appeler `Apprendre()` ?](#q6)
7. [`potion is IBuvable buvable && potion is IJetable jetable` : comment ça marche ?](#q7)
8. [Pourquoi on affiche `i + 1` ?](#q8)

---

<a id="q1"></a>
## Q1. Pourquoi un seul `try / catch`, autour du `switch` ?

Parce que **toutes** les actions du menu passent par ce `switch`. En l'entourant **une seule fois** :

- les 14 choix sont protégés d'un coup ;
- quelle que soit l'erreur, le programme affiche le message et **revient au menu** : il ne plante plus jamais ;
- les méthodes des choix restent **simples** : elles ne s'occupent pas des erreurs.

Une exception lancée tout au fond (dans `Eleve`, dans `Ecole`...) **remonte** toute seule jusqu'à ce `catch`.

---

<a id="q2"></a>
## Q2. Pourquoi l'ordre des `catch` compte ?

C# essaie les `catch` **dans l'ordre**, et prend le **premier** qui correspond.

```
Exception
├── BusinessValidationException
├── InvalidOperationException
└── ArgumentException
    ├── ArgumentNullException
    └── ArgumentOutOfRangeException
```

> 📌 Les enfants **avant** les parents. Un `catch (Exception ex)` serait toujours le **dernier** : il attrape tout.

Si `catch (Exception ex)` était en premier, il attraperait **tout**, et les autres ne serviraient jamais (le compilateur refuse d'ailleurs : erreur CS0160).

| `catch` | Affiche | Quand ? |
|---|---|---|
| `BusinessValidationException` | `[RÈGLE DE L'ÉCOLE]` | une règle de l'école dit non ([BusinessValidationException.md, Q2](BusinessValidationException.md#q2)) |
| `InvalidOperationException` | `[IMPOSSIBLE]` | une action impossible dans l'état actuel ([Personne.md, Q8](Personne.md#q8)) |
| `ArgumentException` | `[DONNÉE INVALIDE]` | une donnée mal remplie (attrape aussi `ArgumentNullException` et `ArgumentOutOfRangeException`, ses enfants) |

---

<a id="q3"></a>
## Q3. Pourquoi pas de `try / catch` dans `InscrireEleve()` ?

Parce que le `try / catch` du menu s'en occupe déjà ([Q1](#q1)).

Si l'élève est refusé (trop jeune, matricule pris, pas assez de magie...), l'exception **remonte toute seule** jusqu'au menu, qui affiche le message.

Mettre un `try / catch` ici, ce serait :

- écrire **deux fois** la même chose ;
- risquer d'**avaler** l'erreur (un `catch` qui n'affiche rien, et la secrétaire croit que l'élève est inscrit).

> 📌 On attrape une exception **là où on sait quoi en faire**. Ici, c'est le menu.

---

<a id="q4"></a>
## Q4. Les méthodes `Demander...()` ne vérifient que le format : et les règles ?

**Chacun son travail :**

| Qui | Vérifie | Exemple |
|---|---|---|
| `DemanderEntier()`, `DemanderDate()`... | le **format** : est-ce bien un nombre, une date ? | `abc` → « Tape un nombre » |
| les classes (`Eleve`, `Note`, `Ecole`...) | les **règles** : est-ce permis ? | un élève de 6 ans, une note de 25/20 |

Si `Program.cs` vérifiait aussi les règles, elles seraient écrites **deux fois**... et un jour, elles ne diraient plus la même chose.
Les règles sont dans les classes : elles s'appliquent **partout**, que les données viennent du clavier, de `Donnees.cs` ou d'ailleurs.

💡 `int.TryParse(...)` et `DateTime.TryParse(...)` ne plantent pas : ils retournent `false` si le texte n'est pas valable. D'où la boucle `while`.

---

<a id="q5"></a>
## Q5. Pourquoi toutes ces méthodes sont `static`, et tout en bas ?

`Program.cs` utilise les **instructions de niveau supérieur** : le code principal est écrit directement, sans `class Program` ni `Main`.

Dans ce mode :

- les méthodes s'écrivent **après** le code principal (tout en bas) ;
- elles sont `static`, parce qu'il n'y a pas d'objet `Program` : on les appelle directement, `AfficherMenu(ecole)`.

Et elles reçoivent toutes l'**école** en paramètre, au lieu de la lire dans une variable globale : chacune dit clairement de quoi elle a besoin.

---

<a id="q6"></a>
## Q6. Pourquoi tester `Connait()` avant d'appeler `Apprendre()` ?

Parce qu'`Apprendre()` lance une exception si la personne connaît déjà la magie.

Sans le test, une simple faute de frappe (taper deux fois le même numéro) ferait remonter l'exception jusqu'au menu... et **toute l'inscription serait annulée** !

Avec le test, on affiche gentiment `Désarmement : déjà connu.`, et on continue.

> 📌 Une exception, c'est pour ce qu'on n'a **pas pu** empêcher. Ce qu'on **peut** tester avant, on le teste.

---

<a id="q7"></a>
## Q7. `potion is IBuvable buvable && potion is IJetable jetable` : comment ça marche ?

Deux tests `is` avec variable, reliés par `&&` (ET) :

```csharp
if (potion is IBuvable buvable && potion is IJetable jetable)
{
    // la potion est les DEUX : buvable ET jetable sont prêts à l'emploi
}
else if (potion is IBuvable seulementBuvable) { ... }
else if (potion is IJetable seulementJetable) { ... }
```

| La potion | Ce qui se passe |
|---|---|
| Philtre (buvable **et** jetable) | le premier `if` → on demande : la boire ou la lancer ? |
| Élixir (buvable seulement) | le `else if` buvable |
| Fiole (jetable seulement) | le `else if` jetable |

💡 Les variables du `else if` ont un autre nom (`seulementBuvable`), parce que `buvable` existe déjà dans le premier `if`.

Le programme ne teste **jamais** `is Elixir` ou `is Fiole` : il teste les **capacités** (les interfaces). Une nouvelle potion qui signe `IBuvable` marchera sans rien changer.

---

<a id="q8"></a>
## Q8. Pourquoi on affiche `i + 1` ?

Parce qu'un tableau commence à l'**index 0**, mais qu'un humain compte à partir de **1**.

| Ce que voit la secrétaire | L'index dans le tableau |
|---|---|
| `1. Braise` | `maisons[0]` |
| `2. Sylve` | `maisons[1]` |

- Pour **afficher** : `i + 1`.
- Pour **retrouver** ce qu'elle a choisi : `maisons[numero - 1]` (dans `ChoisirMaison()`).
