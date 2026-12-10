# Section.cs — les questions

> 📄 Le code : [Sections/Section.cs](../Sections/Section.cs) · 📘 LISEZ-MOI : § 2 (sections et notes)
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Pourquoi un constructeur `private` et une méthode `Creer()`, alors qu'en démo le constructeur est `public` ?](#q1)
2. [Quels sont les avantages et les inconvénients de `Creer()` ?](#q2)
3. [Lequel on voit le plus en entreprise ? Et pourquoi l'exo fait autrement que la démo ?](#q3)
4. [Pourquoi `Creer()` est `static` ?](#q4)
5. [Pourquoi `override` sur `ToString()` ? Et c'est quoi `$"..."` ?](#q5)

---

<a id="q1"></a>
## Q1. Pourquoi un constructeur `private` et une méthode `Creer()`, alors qu'en démo le constructeur est `public` ?

**Rappel de la démo** (`Demo09.Exception`, `Models/Personne.cs`) :

- le constructeur est **public** ;
- il appelle des méthodes **private** qui protègent le métier (`InsertPrenom`, `InsertAge`, `InsertEmail`) ;
- on crée la personne avec `new Personne("Ibrahim", 30, "ibra@mail.be")` ;
- si une règle n'est pas respectée → exception → l'objet n'est jamais créé.

**Ici, c'est l'inverse** :

- le constructeur est **private** → personne de l'extérieur ne peut faire `new Section(...)` ;
- la seule porte d'entrée, c'est la méthode **`public static Creer()`** ;
- `Creer()` vérifie les règles, et **seulement si tout est bon**, elle appelle le constructeur ;
- on crée la section avec `Section.Creer("Magie", "les tours de magie faciles")`.

```csharp
new Section("Magie", "...");     // ❌ erreur CS0122 : inaccessible en raison de son niveau de protection
Section.Creer("Magie", "...");   // ✅
```

On appelle ça une **méthode de fabrique** (*factory method* en anglais) :
la classe fabrique elle-même ses objets, comme une usine. Tu commandes, elle vérifie, elle te livre.

👉 Dans les deux cas, le résultat est le même : **une `Section` qui existe est forcément valide**.
La différence, c'est **qui** vérifie et **comment** on crée l'objet.

---

<a id="q2"></a>
## Q2. Quels sont les avantages et les inconvénients de `Creer()` ?

### ✅ Avantages

1. **Le nom parle.** `Section.Creer(...)` : on comprend directement ce que ça fait.
   Et on peut en faire plusieurs avec des noms différents : `CreerVide()`, `CreerDepuisFichier()`...
   Avec des constructeurs, impossible d'en avoir deux avec les mêmes paramètres `(string, string)`.
2. **On vérifie AVANT de créer l'objet.**
   Avec le constructeur public, l'objet est déjà en train de se construire quand on vérifie.
   Ici, on vérifie d'abord, et le `new` n'arrive qu'à la fin, quand tout est bon.
3. **Une méthode peut renvoyer ce qu'elle veut.**
   Un constructeur est obligé de renvoyer l'objet ou de lancer une exception, c'est tout.
   `Creer()` pourrait demain renvoyer `null`, ou un message d'erreur au lieu d'une exception.
4. **Une méthode peut être `async`** (`CreerAsync`) : par exemple pour vérifier en base de données que le nom n'existe pas déjà.
   Un constructeur ne peut **jamais** être `async`.
5. **Plus tard, avec Entity Framework** (la base de données), il aura son constructeur à lui,
   et nous on garde `Creer()` pour notre code : chacun sa porte.

### ❌ Inconvénients

1. Plus de code à écrire, et ça surprend au début : « pourquoi je ne peux pas faire `new` ? »
2. Il ne faut pas oublier le `static` sur `Creer()` (voir [Q4](#q4)).
3. Constructeur `private` → **aucune classe ne peut hériter de `Section`**.
   Rappelez-vous l'effet escalier (`Demo10.Constructeur`) : l'enfant **doit** appeler le constructeur du parent avec `base(...)`.
   S'il est `private`, l'enfant n'y a pas accès → erreur.
   Si on veut un enfant un jour → on met le constructeur en `protected` (c'est ce que fait [Magie](Magie.md#q2)).
4. Plus d'initialiseur d'objet `new Section { ... }` (de toute façon, sans `set`, c'était déjà fini).

---

<a id="q3"></a>
## Q3. Lequel on voit le plus en entreprise ? Et pourquoi l'exo fait autrement que la démo ?

| | Où on le voit |
|---|---|
| Constructeur `public` | dans les livres, les tutos, les petits projets |
| Constructeur `private` + `Creer()` | très courant dans les vrais projets pros, surtout ceux qui sont bien organisés (on parle d'architecture « Clean » ou « DDD », vous verrez plus tard) |

En entreprise, vous la verrez souvent écrite en anglais : `Create()`. C'est la même chose.

**Pourquoi je vous montre ça dans l'exo alors qu'en démo on a fait autrement ?**

La démo, c'est pour comprendre le principe : la classe protège ses données.
Mais dans ma carrière, c'est le constructeur `private` + `Creer()` que j'ai vu le plus souvent dans les projets.
Je fais cet exo le plus proche possible de la réalité du terrain, pas juste de la théorie de l'école.
Comme ça, le jour où vous arrivez en entreprise et que vous voyez `Section.Create(...)`, vous êtes déjà prêts.

---

<a id="q4"></a>
## Q4. Pourquoi `Creer()` est `static` ?

Une méthode normale s'appelle **sur un objet** : `maSection.Creer(...)`.
Mais on n'a pas encore d'objet : c'est justement ce qu'on veut créer !

`static` → la méthode appartient à la **classe** → on l'appelle avec `Section.Creer(...)`.

Sans `static` → il faut déjà une `Section` pour appeler `Creer()`... mais on ne peut pas en créer.
C'est le serpent qui se mord la queue. 🐍

---

<a id="q5"></a>
## Q5. Pourquoi `override` sur `ToString()` ? Et c'est quoi `$"..."` ?

`override` → on **remplace** le `ToString()` hérité de `object` (toutes les classes en héritent).
Sans ça, `Console.WriteLine(maSection)` affiche juste `MagicDur.Sections.Section`.

`$"..."` → **interpolation de chaîne** : ce qui est entre `{}` est remplacé par la valeur.

```
Section : Potions
   -> Préparer philtres, onguents et élixirs
```
