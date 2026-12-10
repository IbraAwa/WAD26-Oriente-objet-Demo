# Magie.cs — les questions

> 📄 Le code : [Magies/Magie.cs](../Magies/Magie.cs) · 📘 LISEZ-MOI : § 2 (la magie)
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

> 📌 **La règle à retenir**
>
> | La classe | Le constructeur | La vérification |
> |---|---|---|
> | **abstraite** (un parent qu'on ne crée jamais) : `Magie`, `Potion` | `protected` | des méthodes `private Inserer...()` appelées par le constructeur |
> | **concrète** (qu'on crée vraiment) : `Section`, `Note`, `Sort` | `private` | une méthode `public static Creer()` |

## Sommaire

1. [Pourquoi `Magie` n'a pas de méthode `Creer()` comme `Section` et `Note` ?](#q1)
2. [Pourquoi le constructeur est `protected` et pas `private` ?](#q2)
3. [Pourquoi vérifier le nom dans le constructeur de `Magie`, et pas dans `Sort.Creer()` ?](#q3)
4. [Pourquoi `InsererNom()` retourne quelque chose, alors que dans le cours `InsertPrenom()` ne retourne rien ?](#q4)
5. [Pourquoi `InsererNom()` est `private` ?](#q5)
6. [C'est quoi `Libelle`, et pourquoi `abstract` ?](#q6)
7. [⚠️ Le piège : lire `Libelle` dans le constructeur](#q7)

---

<a id="q1"></a>
## Q1. Pourquoi `Magie` n'a pas de méthode `Creer()` comme `Section` et `Note` ?

Parce que c'est **impossible**.

`Magie` est `abstract` → personne ne peut faire `new Magie(...)`, même pas `Magie` elle-même.
Donc un `Magie.Creer()` qui ferait `return new Magie(...)` → **erreur CS0144** (impossible de créer une instance d'une classe abstraite).

Et c'est logique : une « magie » toute seule, ça n'existe pas. C'est **soit** un `Sort`, **soit** une `Potion`.

---

<a id="q2"></a>
## Q2. Pourquoi le constructeur est `protected` et pas `private` ?

Rappelez-vous l'effet escalier (`Demo10.Constructeur`) : `Sort` fait `: base(nom, description)`.
**L'enfant doit pouvoir appeler le constructeur du parent.**

| | Qui peut appeler le constructeur ? | Résultat |
|---|---|---|
| `private` | seulement `Magie` | ❌ `Sort` ne compile plus |
| `protected` | seulement les **enfants** | ✅ exactement ce qu'on veut, personne d'autre |
| `public` | tout le monde | inutile : de toute façon personne ne peut faire `new Magie(...)` |

---

<a id="q3"></a>
## Q3. Pourquoi vérifier le nom dans le constructeur de `Magie`, et pas dans `Sort.Creer()` ?

Parce qu'il faudrait recopier les **mêmes** vérifications dans `Sort.Creer()`, `Elixir.Creer()`, `Fiole.Creer()`, `Philtre.Creer()`...
Et le jour où la règle change (ex : un nom de 3 lettres minimum) → 4 endroits à modifier, et on en oublie forcément un.

Le constructeur, lui, est appelé **quoi qu'il arrive**.
Grâce à l'effet escalier, n'importe quel enfant, **même un qu'on n'a pas encore écrit**, passe obligatoirement par là.
→ La règle est écrite **une fois**, à **un seul** endroit, et impossible de l'oublier.

**Ce qui se passe quand on écrit** `Sort.Creer("Lévitation", "Fait flotter un objet", "Aerolevis")` :

1. `Sort.Creer()` → vérifie l'incantation (c'est le seul à la connaître) ;
2. `new Sort(...)` → avant même d'exécuter son corps, il remonte au parent avec `: base(nom, description)` ;
3. `Magie(...)` → `InsererNom()` puis `InsererDescription()`. Si une règle casse : exception, l'objet n'existera jamais ;
4. on redescend dans le corps du constructeur de `Sort` → `Incantation = incantation`.

👉 Chaque classe vérifie **ce qui lui appartient**, ni plus ni moins.

C'est la façon de faire de `Demo09.Exception` (`Personne` : `InsertPrenom`, `InsertAge`, `InsertEmail`).

---

<a id="q4"></a>
## Q4. Pourquoi `InsererNom()` retourne quelque chose, alors que dans le cours `InsertPrenom()` ne retourne rien ?

À cause de la propriété : ici, `Nom` est en `{ get; }`, **sans set**.

Une propriété sans set ne peut être remplie **que dans le constructeur**.
Donc `InsererNom()` n'a **pas le droit** de faire `Nom = nom;` elle-même → **erreur CS0200** (la propriété est en lecture seule).

Elle **vérifie** et **renvoie** la valeur, et c'est le constructeur qui la range :

```csharp
// dans le cours (Demo09.Exception) : la méthode remplit elle-même
public string Prenom { get; private set; }
private void InsertPrenom(string prenom)
{
    // vérifications...
    Prenom = prenom;
}

// ici : la méthode vérifie et retourne, le constructeur range
public string Nom { get; }
protected Magie(string nom, string description)
{
    Nom = InsererNom(nom);
}
```

### ✅ Avantages de la version qui retourne (`{ get; }`)

1. La propriété est **vraiment** figée : **aucune** méthode de `Magie` ne pourra changer le nom plus tard.
2. En lisant le constructeur, on voit tout de suite **quelle méthode remplit quelle propriété**.
3. La méthode ne touche pas à l'objet : elle reçoit une valeur, elle en rend une. Plus simple à comprendre.

### ❌ Inconvénients

1. Il ne faut pas oublier de **ranger** ce qu'elle retourne.
   `InsererNom(nom);` tout seul compile, vérifie... et laisse `Nom` vide (`null`) ! Il faut bien écrire `Nom = InsererNom(nom);`.
2. Ce n'est pas la façon vue en démo : ça surprend au début.

### Et la version du cours (`{ get; private set; }` + `void`) ?

- ✅ La méthode fait tout (vérifier **et** remplir) : impossible d'oublier de ranger.
- ❌ N'importe quelle autre méthode de la classe pourra changer le nom plus tard. Ici, on n'en veut pas.

---

<a id="q5"></a>
## Q5. Pourquoi `InsererNom()` est `private` ?

C'est la **cuisine interne** de `Magie`.

- De l'extérieur, on n'a rien à faire avec `InsererNom()`.
- Et même `Sort` n'y a pas accès (`private`, pas `protected`) : il n'a pas à s'en occuper, `Magie` le fait pour lui.

---

<a id="q6"></a>
## Q6. C'est quoi `Libelle`, et pourquoi `abstract` ?

Un **libellé**, c'est un nom affiché à l'utilisateur.
Ici : comment on appelle cette magie dans une phrase → « le sort », « la fiole »...

**Pourquoi ?** Sans lui, le message d'erreur est vague : *le nom de la magie est obligatoire*.
L'utilisateur, lui, est en train de créer un **sort** : il veut lire *le sort doit avoir un nom*.
Le problème : `Magie` ne sait pas si elle construit un sort ou une fiole. **Seul l'enfant le sait.**

```csharp
// dans Magie : la question
protected abstract string Libelle { get; }

// dans Sort : la réponse
protected override string Libelle => "le sort";

// dans Magie, le message
throw new ArgumentNullException(nameof(nom), $"{Libelle} doit avoir un nom");
```

- **`abstract`** → `Magie` ne sait pas ce qu'elle est (c'est justement le principe d'une classe abstraite).
  Chaque enfant **concret** est **obligé** de répondre, sinon il ne compile pas (**erreur CS0534**).
  Une nouvelle sorte de magie qu'on ajoutera dans 6 mois ne pourra donc pas l'oublier.
- **`protected`** → seule la famille en a besoin (pour les messages), pas l'extérieur.
- **Le polymorphisme** : le message est écrit **une seule fois**, dans `Magie`, mais il dira « le sort » ou « la fiole » selon l'objet qu'on crée.

---

<a id="q7"></a>
## Q7. ⚠️ Le piège : lire `Libelle` dans le constructeur

On lit `Libelle` depuis le **constructeur** de `Magie` (via `InsererNom`).
À ce moment-là, rappelez-vous l'effet escalier : **le corps du constructeur de `Sort` ne s'est pas encore exécuté**.

C# appelle quand même la version de l'enfant (le `"le sort"` de `Sort`) → ça marche.
**Mais uniquement** parce que `Sort` renvoie un texte **fixe** : `=> "le sort";`

```csharp
protected override string Libelle => "le sort";                // ✅ texte fixe
protected override string Libelle => $"le sort {Incantation}"; // ❌ Incantation vaut encore null à ce moment-là !
```

> 📌 Un membre `abstract` / `virtual` appelé dans un constructeur doit renvoyer une valeur **fixe**,
> jamais une propriété remplie par le constructeur de l'enfant.

**L'autre solution, sans piège :** passer le libellé en paramètre → `: base(nom, description, "le sort")`.
Ça marche aussi, mais on perd l'obligation : rien n'empêche un enfant d'envoyer un texte vide.
