# Note.cs — les questions

> 📄 Le code : [Sections/Note.cs](../Sections/Note.cs) · 📘 LISEZ-MOI : § 2 (sections et notes) et § 3 (Note)
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.
>
> Pourquoi un constructeur `private` et une méthode `Creer()` ? C'est le même principe que `Section` : [Section.md, Q1](Section.md#q1).

## Sommaire

1. [Pourquoi des `ThrowIf...` ici, alors que `Section` utilise `if` + `throw` ?](#q1)
2. [Quels sont les avantages et les inconvénients des `ThrowIf` ?](#q2)
3. [`Section` et `Note` ne font pas pareil : on fait ça en entreprise ?](#q3)
4. [Comment on écrit une règle qui n'a pas de `ThrowIf` tout fait ?](#q4)
5. [Pourquoi `Sur20` n'a pas de `set` ?](#q5)
6. [Une `Note` contient une `Section` : ça s'appelle comment ?](#q6)
7. [C'est quoi `ToShortDateString()` et `:N1` ?](#q7)

---

<a id="q1"></a>
## Q1. Pourquoi des `ThrowIf...` ici, alors que `Section` utilise `if` + `throw` ?

Pour vous montrer **l'autre façon** de vérifier les règles.

- Dans `Section` → `if (...)` puis `throw new ArgumentNullException(..., "mon message");`
- Dans `Note` → les **raccourcis tout prêts** de C# : `ArgumentNullException.ThrowIfNull(...)`, `ArgumentOutOfRangeException.ThrowIfGreaterThan(...)`...
  (on les a vus dans `Demo09.Exception`, step `05.LesRaccourcisThrowIf.cs`)

```csharp
// à la façon de Section :
if (section == null)
    throw new ArgumentNullException(nameof(section), "la section est obligatoire");

// à la façon de Note :
ArgumentNullException.ThrowIfNull(section);
```

👉 Les deux font **exactement la même chose** : si la règle n'est pas respectée → exception → la note n'est jamais créée.

---

<a id="q2"></a>
## Q2. Quels sont les avantages et les inconvénients des `ThrowIf` ?

### ✅ Avantages

1. Une ligne au lieu de deux → plus court à lire.
2. Le message est écrit tout seul par C#, avec le nom du paramètre et la valeur reçue.
3. Ils lancent directement la bonne exception (`ArgumentNullException`, `ArgumentOutOfRangeException`...).

### ❌ Inconvénients

1. Le message est écrit par C#... **en anglais**, et on ne peut pas le changer.
   Exemple : `valeur ('25') must be less than or equal to '20'.`
   Pour un développeur, ça va. Pour la secrétaire de l'école qui lit le message à l'écran : non.
2. Il n'y en a pas pour toutes les règles.
   « La date ne peut pas être dans le futur » → pas de `ThrowIfDansLeFutur()` → on doit ruser (voir [Q4](#q4)).
   Et pour une règle vraiment métier (ex : un élève doit avoir 10/20), on revient de toute façon au `if` + `throw`.

---

<a id="q3"></a>
## Q3. `Section` et `Note` ne font pas pareil : on fait ça en entreprise ?

> ⚠️ **TRÈS IMPORTANT**

**Non.** Dans un vrai projet, on n'a **jamais** deux façons de faire différentes comme ici entre `Section` et `Note`.

L'équipe se met d'accord au début sur des règles communes (on appelle ça des **standards**, ou des **conventions de code**),
et **tout le monde** les respecte, dans **toutes** les classes.

Pourquoi ? Si chacun fait à sa sauce, le code devient illisible : on ne sait jamais à quoi s'attendre en ouvrant un fichier.
Et quand un nouveau arrive dans l'équipe, il doit apprendre 3 façons de faire au lieu d'une.

Ici, je mélange **uniquement pour l'exemple**, pour que vous connaissiez les deux.
Pour **tout le reste** du labo, je fais la version que j'ai le plus vue en entreprise :
`if (...)` puis `throw new ...("notre message en français")`.

---

<a id="q4"></a>
## Q4. Comment on écrit une règle qui n'a pas de `ThrowIf` tout fait ?

On **ruse** : on reformule la règle pour qu'elle colle à un `ThrowIf` qui existe.

| La règle | Le problème | La ruse |
|---|---|---|
| La date ne peut pas être dans le futur | pas de `ThrowIfDansLeFutur()` | « la date ne peut pas être **plus grande** qu'aujourd'hui » → `ThrowIfGreaterThan(dateExamen, DateTime.Today)` |
| `sur` doit être plus grand que 0 | — | `ThrowIfNegativeOrZero(sur)`. Une note sur 0, ça n'existe pas, et diviser par 0 → crash dans `Sur20` |
| La valeur doit être entre 0 et `sur` | pas de `ThrowIfPasEntre()` | **deux règles, deux lignes** : `ThrowIfNegative(valeur)` puis `ThrowIfGreaterThan(valeur, sur)` |

---

<a id="q5"></a>
## Q5. Pourquoi `Sur20` n'a pas de `set` ?

C'est une **propriété calculée** : elle n'est **stockée nulle part**, elle est recalculée à chaque lecture.

```csharp
public double Sur20 => Valeur / Sur * 20;   // 7/10 → 7 / 10 * 20 = 14
```

Un `set` n'aurait aucun sens : on ne peut pas « ranger » un résultat qui dépend de `Valeur` et `Sur`.
Comme `Age` dans `Demo06.Polymorphisme`.

---

<a id="q6"></a>
## Q6. Une `Note` contient une `Section` : ça s'appelle comment ?

De la **composition** : une note de Potions → une note **A** une section.
(Comme une maison **A** un animal, dans la partie 3.)

Ce n'est **pas** de l'héritage : une note n'**EST** pas une section.

---

<a id="q7"></a>
## Q7. C'est quoi `ToShortDateString()` et `:N1` ?

```
14/10/2026 | Potions | Philtre de sommeil : 15/20 (15,0/20)
```

- `ToShortDateString()` → la date **sans l'heure**.
- `{Sur20:N1}` → un nombre avec **un seul chiffre** après la virgule.
