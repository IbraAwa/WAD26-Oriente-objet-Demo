# Ecole.cs — les questions

> 📄 Le code : [Ecoles/Ecole.cs](../Ecoles/Ecole.cs) · 📘 LISEZ-MOI : § 2 (l'école) et § 3 (École)
>
> Pourquoi un constructeur `private` et une méthode `Creer()` ? → [Section.md, Q1](Section.md#q1).

## Sommaire

1. [Pourquoi les 5 listes sont `private` ?](#q1)
2. [`Nom` : pourquoi la vérification est dans le `set`, avec `field` ?](#q2)
3. [Il y a un `Creer()`, mais le constructeur peut encore lancer des exceptions ?](#q3)
4. [Pourquoi recopier le grimoire, au lieu de faire `_grimoire = grimoire` ?](#q4)
5. [Pourquoi c'est l'école qui vérifie le matricule et les connaissances ?](#q5)
6. [Pourquoi `100.0`, et pas `100` ?](#q6)
7. [C'est quoi `this[string matricule]` ?](#q7)
8. [C'est quoi `is not ...` avec une variable ?](#q8)

---

<a id="q1"></a>
## Q1. Pourquoi les 5 listes sont `private` ?

Pour que le **seul** moyen d'y ajouter quelque chose soit de passer par les méthodes de l'école, **qui vérifient tout** :

| Pour ajouter... | On passe par... | Qui vérifie que... |
|---|---|---|
| une magie | `AjouterMagie()` | pas deux fois le même nom |
| un professeur | `EngagerProfesseur()` | sa section existe, son matricule est libre, il connaît assez de magie |
| un élève | `InscrireEleve()` | sa maison existe, son matricule est libre, il connaît assez de magie |

```csharp
ecole._eleves.Add(jade);   // ❌ ne compile pas : la liste est private
ecole.InscrireEleve(jade); // ✅ la seule porte, avec toutes les vérifications
```

Pour **lire**, les propriétés retournent une **copie** avec `ToArray()` : [Personne.md, Q4](Personne.md#q4).

💡 `_professeurs` est une `List<Professeur>` : elle contient les enseignants **et** le directeur, puisqu'ils **sont tous des** professeurs.

---

<a id="q2"></a>
## Q2. `Nom` : pourquoi la vérification est dans le `set`, avec `field` ?

Parce que le nom de l'école peut **changer** (`Renommer()`), et qu'il faut le vérifier **à chaque fois**.

En mettant la vérification **dans** le `set`, **toute** affectation de `Nom` est vérifiée, où qu'elle soit écrite :

```csharp
private set
{
    if (string.IsNullOrWhiteSpace(value))
        throw new ArgumentNullException(nameof(Nom), "le nom de l'école est obligatoire");

    field = value.Trim();   // field = la variable cachée derrière la propriété
}
```

`Renommer()` n'a plus qu'à faire `Nom = nouveauNom;` : impossible d'oublier la vérification.
C'est la « nouvelle méthode » de `Demo02` (step 06).

**Les 3 façons de protéger une propriété, dans ce corrigé :**

| La façon | Exemple | Quand l'utiliser |
|---|---|---|
| `{ get; }` + `Inserer` qui **retourne** | `Magie.Nom`, `Personne.Matricule` | la valeur ne change **jamais** |
| `{ get; private set; }` + `Inserer` qui **remplit** | `Personne.Nom`, `Eleve.Annee` | la valeur change, par une méthode qui vérifie |
| vérification **dans** le `set` avec `field` | `Ecole.Nom` | la valeur change, et **chaque** affectation doit être vérifiée |

---

<a id="q3"></a>
## Q3. Il y a un `Creer()`, mais le constructeur peut encore lancer des exceptions ?

Oui, et c'est voulu.

- **`Creer()`** vérifie les **paramètres** : le grimoire et le directeur ne sont pas `null`, l'année n'est pas dans le futur.
- **Le constructeur** remplit l'école avec `AjouterMagie()`, `AjouterSection()`, `EngagerProfesseur()`... qui vérifient **eux aussi** (pas de doublon, directeur qui connaît 70 % du grimoire...).

Pourquoi ne pas tout recopier dans `Creer()` ? Parce que ces méthodes ont besoin des **listes de l'école** (donc de l'objet), et qu'elles servent aussi **plus tard** (engager Clémence, ajouter une section...).
On **réutilise** les mêmes vérifications au lieu de les écrire deux fois.

Si le directeur ne connaît pas assez de magie, l'exception part de `EngagerProfesseur()`, pendant le constructeur → l'école n'existe jamais.

---

<a id="q4"></a>
## Q4. Pourquoi recopier le grimoire, au lieu de faire `_grimoire = grimoire` ?

Parce que celui qui a créé l'école **garde** la liste qu'il nous a donnée :

```csharp
List<Magie> grimoire = new List<Magie> { levitation, soin };
Ecole ecole = Ecole.Creer("Astralys", 1312, grimoire, edmond);

grimoire.Add(levitation);   // si l'école utilisait CETTE liste : un doublon, sans aucune vérification !
```

En **recopiant** une par une avec `AjouterMagie()` :

1. chaque magie est **vérifiée** (pas de doublon) ;
2. l'école a **sa propre** liste : ce que l'autre fait avec la sienne ne nous concerne plus.

---

<a id="q5"></a>
## Q5. Pourquoi c'est l'école qui vérifie le matricule et les connaissances ?

Parce que **seule l'école** a l'information :

| La règle | Pourquoi l'élève ne peut pas la vérifier |
|---|---|
| le matricule est libre | l'élève connaît **son** matricule, pas ceux des autres |
| il connaît assez du grimoire | l'élève ne connaît pas **le grimoire** de l'école |

Et pour savoir **combien** il faut connaître, l'école demande à la personne (`PourcentageMagieMinimum`), sans savoir si c'est un élève, un enseignant ou le directeur :

```csharp
if (pourcentage < personne.PourcentageMagieMinimum)
```

Une seule ligne demande 5 % pour Lina, 50 % pour Clémence et 70 % pour Edmond, **sans aucun `if`** : c'est le **polymorphisme**.

---

<a id="q6"></a>
## Q6. Pourquoi `100.0`, et pas `100` ?

Parce qu'entre deux `int`, la division est **entière** : C# coupe tout ce qui est après la virgule.

```csharp
1 * 100 / 3     // 33       ❌ division entière
1 * 100.0 / 3   // 33,33... ✅ un des deux est un double → division normale
```

Il suffit qu'**un** des nombres soit un `double` pour que tout le calcul le devienne.

---

<a id="q7"></a>
## Q7. C'est quoi `this[string matricule]` ?

Un **indexeur** : il permet d'écrire `ecole["E-001"]`, avec des crochets, comme pour un tableau. Comme `garage["1-ABC-123"]` dans `Demo03`.

```csharp
Personne lina = ecole["e-001"];   // les majuscules sont remises par l'indexeur
```

- **Juste un `get`** → on peut lire, mais pas écrire `ecole["E-001"] = ...`.
- **Il retourne une `Personne`** → ça peut être un élève, un enseignant **ou** le directeur.
- **Personne trouvée** → `PersonneIntrouvableException` ([PersonneIntrouvableException.md, Q1](PersonneIntrouvableException.md#q1)).

---

<a id="q8"></a>
## Q8. C'est quoi `is not ...` avec une variable ?

Un test **et** une conversion, en une ligne :

```csharp
if (personne is not IExaminateur examinateur)
    throw new InvalidOperationException("...");

// ici, on est SÛR que c'est un examinateur, et la variable est prête :
return examinateur.Evaluer(eleve, ...);
```

- Si ce n'est **pas** un `IExaminateur` → on lance l'exception (et on sort).
- Sinon → `examinateur` contient la personne, **vue comme** un `IExaminateur`.

Le directeur n'a pas signé le contrat → `is not IExaminateur` est vrai → *Edmond Valombre ne fait pas passer d'examens*.
C'est le **contrat** qui fait le travail : aucun `if (personne is Directeur)` nulle part.
