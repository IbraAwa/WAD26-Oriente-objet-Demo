# LABO — L'école de magie

**Niveau :** Facile (guidé consigne par consigne)
**Durée estimée :** 2 journées

## 📖 L'histoire

Une **école de magie** fondée en **1312** veut enfin quitter les parchemins pour un programme console. **C'est toi qui lui donnes son nom !**
(Dans ce document, l'exemple s'appelle *Académie d'Astralys* : partout où tu le vois, chez toi ce sera le nom que tu as choisi.)

L'école a un **directeur**, des **enseignants** et des **élèves**, répartis dans des **maisons** qui ont chacune un emblème, une couleur et un animal.
Chaque professeur s'occupe d'une **section** (Potions, Sortilèges, Astronomie...). Les élèves passent des **examens** : chaque **note** est liée à une section,
a un sujet, une date, et elle est notée **sur** un certain nombre de points (sur 10, sur 20, sur 50...).

L'école garde aussi un **grimoire** : tous les **sorts** et toutes les **potions** qu'on y enseigne. Certaines potions se **boivent**, d'autres se **lancent**,
certaines font les deux ; certaines **donnent** quelque chose (des points de vie, de la force), d'autres en **retirent**.
Chaque personne de l'école connaît une partie du grimoire, et il faut en connaître **assez** pour y entrer :

| Qui | Doit connaître au moins... du grimoire |
|---|---|
| Élève de 1re année | 0 % |
| Élève de 2e année | 5 % |
| Élève de 3e année | 10 % |
| Élève de 4e année | 20 % |
| Élève de 5e année | 35 % |
| Élève de 6e année | 45 % |
| Élève de 7e année | 50 % |
| Enseignant | 50 % |
| Directeur | 70 % |

Pour passer dans l'année supérieure, un élève doit avoir au moins **10/20** de moyenne **et** connaître assez du grimoire pour sa **nouvelle** année.

🎯 La grande idée de ce labo : **chaque classe protège ses propres données**.
Un élève de 6 ans, une note de 25/20, un directeur qui ne connaît rien à la magie : **impossible de les créer**.
Si quelqu'un essaie, la classe lance une **exception** et l'objet n'existe jamais. Exactement comme `Personne` dans la démo `Demo09.Exception`.

## 🧰 Ce que tu vas pratiquer

| Notion | Où ? | Démo |
|---|---|---|
| Classe, propriétés, constructeur | partout | `Demo02`, `Demo10` |
| `{ get; }` (pas de set) et `{ get; private set; }` | presque toutes les propriétés | `Demo02` (`VoiturePrivate`) |
| Propriété calculée (`get` sans variable) | `Age`, `AnneesDeProfessorat`, `Anciennete`... | `Demo06` (`Person.Age`) |
| `field` dans un `set` | le nom de l'école | `Demo02` (step 06) |
| `enum` | la couleur d'une maison | cours d'introduction |
| Composition (une classe **a** un objet d'une autre classe) | une maison **a** un animal | `Demo08` (step 10) |
| Méthodes `private` (`InsertNom`...) | `Personne`, `Eleve`, `Ecole` | `Demo09` (`Personne`) |
| `protected` | constructeurs des classes abstraites, calcul des années | `Demo01` (step 04) |
| Héritage et `: base(...)` sur 3 niveaux | `Magie` → `Potion` → `Elixir`, `Personne` → `Professeur` → `Directeur` | `Demo05`, `Demo10` |
| Classe et propriété `abstract`, `override` en cascade, `base.` | `Magie`, `Potion`, `Personne`, `Professeur` | `Demo07` |
| `sealed` | `Directeur` | `Demo05` (step 08) |
| `override ToString()` | presque partout | `Demo05`, `Demo06` |
| Interfaces : plusieurs par classe, en paramètre, `is` | `IBuvable`, `IJetable`, `IBienfaisante`, `IMalfaisante`, `IEvaluable`, `IExaminateur` | `Demo08` |
| Indexeur | `ecole["E-001"]` | `Demo03` |
| Exceptions : `throw`, `ThrowIf...`, `try/catch`, plusieurs `catch` | partout | `Demo09` |
| Exceptions personnalisées | `EcoleException` et ses enfants | `Demo` (`BibliothequeException`) |

## 📏 Règles du jeu

- Fais les étapes **dans l'ordre**. Chaque étape se termine par **« ✅ Vérifie »** : lance le programme (**F5**) et compare.
- **Une classe = un fichier.** Range-les dans 3 dossiers : `Models`, `Interfaces` et `Exceptions`.
- Pendant les parties 1 à 5, tu écris du **code de test** dans `Program.cs` pour vérifier tes classes. On te dira quoi garder d'une partie à l'autre.
- Les **âges** et les **années** des exemples sont calculés au **9 décembre 2026**. Si tu fais le labo plus tard, tes chiffres seront un peu plus grands : c'est normal !
- Quand on te demande de **provoquer une erreur** : écris la ligne, note le code de l'erreur (`CSxxxx`) en commentaire, puis mets la ligne en commentaire (**Ctrl+K puis Ctrl+C**).
- Ne passe à la partie suivante que si la précédente fonctionne parfaitement.

| Partie | Contenu | Temps indicatif |
|---|---|---|
| 1 | Les sections et les notes | 1 h |
| 2 | La magie : sorts et potions | 1 h 30 |
| 3 | Les maisons | 30 min |
| 4 | Les personnes : élèves, enseignants, directeur | 4 h |
| 5 | L'école | 3 h |
| 6 | L'application console | 4 h |

---

## Étape 0 — Créer ta solution

**Crée une nouvelle solution, à toi, en dehors du dossier du cours.** Savoir partir de zéro fait partie de l'exercice.

1. *Fichier* > *Nouveau* > *Projet…* > **Application console** (C#) > *Suivant*.
2. Nom du projet : **`MagicUniversities`**. Emplacement : un dossier à toi.
3. Framework : **.NET 10**. Laisse **décochée** la case « Ne pas utiliser d'instructions de niveau supérieur ». *Créer*.
4. Double-clic sur le projet pour ouvrir le `.csproj` et remplace `<Nullable>enable</Nullable>` par `<Nullable>disable</Nullable>`.
5. Clic droit sur le projet > *Ajouter* > *Nouveau dossier* : crée les dossiers **`Models`**, **`Interfaces`** et **`Exceptions`**.

### Tu n'as que .NET 9 (Visual Studio 2022) ?

Choisis **.NET 9** au point 3, puis dans le `.csproj` : vérifie que `<TargetFramework>` vaut **`net9.0`**
et ajoute **`<LangVersion>preview</LangVersion>`**. Sans cette ligne, le mot-clé `field` (étape 23) ne compile pas.

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net9.0</TargetFramework>
    <LangVersion>preview</LangVersion>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
  </PropertyGroup>

</Project>
```

💡 Quand tu crées une classe dans un dossier, Visual Studio met un `namespace` en haut du fichier (par exemple `MagicUniversities.Models`).
Pour l'utiliser ailleurs, ajoute le `using` correspondant (par exemple `using MagicUniversities.Models;`). Visual Studio te le propose avec **Ctrl+.**

✅ **Vérifie :** le programme affiche `Hello, World!`.

---

# PARTIE 1 — Les sections et les notes

## Étape 1 — La classe `Section`

🎯 Une section, c'est une matière enseignée à l'école : *Potions*, *Sortilèges*...
Une fois créée, une section **ne change plus** : on ne doit **jamais** pouvoir modifier son nom ou sa description.

1. Dans le dossier `Models`, ajoute une classe **`Section`** (clic droit sur le dossier > *Ajouter* > *Classe*).
2. Déclare 2 propriétés **sans set** (juste `{ get; }`) :

| Propriété | Type | Exemple |
|---|---|---|
| `Nom` | `string` | Potions |
| `Description` | `string` | Préparer philtres, onguents et élixirs |

3. Crée un **constructeur** qui reçoit le nom et la description.
4. Dans le constructeur, **avant** de remplir les propriétés, vérifie les données :
   - si le nom est vide (ou ne contient que des espaces), lance une `ArgumentException` avec le message `Le nom de la section est obligatoire.`
   - même chose pour la description : `La description de la section est obligatoire.`
   💡 `string.IsNullOrWhiteSpace(...)` puis `throw new ArgumentException("...");`
   💡 Pourquoi pas `ArgumentException.ThrowIfNullOrWhiteSpace` ? Parce que son message est écrit par C#, **en anglais**. Ici, le message sera lu par la secrétaire : on écrit le nôtre.
5. Remplis les propriétés avec `.Trim()` pour retirer les espaces inutiles au début et à la fin.
6. Redéfinis `ToString()` (`public override string ToString()`) pour qu'elle retourne `Potions : Préparer philtres, onguents et élixirs`.
7. 🧪 **Expérience :** ajoute dans `Section` une méthode `public void Renommer(string nom)` qui fait `Nom = nom;`.
   Visual Studio refuse : note le code de l'erreur en commentaire, puis **supprime** la méthode.
   Retiens : **sans set, le seul endroit où on peut remplir une propriété, c'est le constructeur.**

✅ **Vérifie :** dans `Program.cs`, crée une section *Potions* et affiche-la avec `Console.WriteLine(potions);`
```
Potions : Préparer philtres, onguents et élixirs
```

---

## Étape 2 — La classe `Note`

🎯 Une note, c'est le résultat d'un examen. Elle non plus **ne change plus** après sa création : on ne triche pas sur une note !

1. Dans `Models`, ajoute une classe **`Note`** avec 5 propriétés **sans set** :

| Propriété | Type | Exemple |
|---|---|---|
| `Section` | `Section` | la section Potions |
| `DateExamen` | `DateTime` | 14/10/2026 |
| `Sujet` | `string` | Philtre de sommeil |
| `Valeur` | `double` | 15 |
| `Sur` | `double` | 20 |

2. Ajoute une **propriété calculée** `Sur20` (`double`) : elle n'a **pas** de set, et son `get` retourne la note ramenée sur 20 (`Valeur / Sur * 20`).
   Exemple : 7/10 → 14.
   💡 Comme `Age` dans `Demo06.Polymorphisme/Models/Person.cs` : la valeur n'est stockée nulle part, elle est **calculée** à chaque lecture.
3. Crée un constructeur qui reçoit, dans cet ordre : `section`, `dateExamen`, `sujet`, `valeur`, `sur`.
4. Dans le constructeur, vérifie **dans cet ordre** :

| Règle | Comment |
|---|---|
| La section ne peut pas être `null`. | `ArgumentNullException.ThrowIfNull(section);` (ici, le message en anglais suffit : c'est une erreur du programmeur, pas de la secrétaire) |
| La date ne peut pas être dans le futur. | `ArgumentException` : `La date de l'examen ne peut pas être dans le futur.` 💡 `DateTime.Today` |
| Le sujet est obligatoire. | `ArgumentException` : `Le sujet de l'examen est obligatoire.` |
| `sur` doit être plus grand que 0. | `ArgumentException` : `Une note doit être sur un nombre plus grand que 0.` |
| La valeur doit être entre 0 et `sur`. | `ArgumentException` : `La note doit être entre 0 et 20.` (avec la vraie valeur de `sur`) |

5. Si tout est bon, remplis les propriétés.
6. Redéfinis `ToString()` :
   ```
   14/10/2026 | Potions | Philtre de sommeil : 15/20 (15,0/20)
   ```
   💡 La date courte : `DateExamen.ToShortDateString()`. Un nombre avec 1 chiffre après la virgule : `{Sur20:N1}`.

✅ **Vérifie :** le programme compile.

---

## Étape 3 — Tester les notes

Dans `Program.cs` :

1. Crée une note de *Potions* : 14/10/2026, `Philtre de sommeil`, 15 sur 20. Affiche-la.
2. Crée une note de 7 sur 10 et affiche son `Sur20` : `Sur 20 : 14`.
3. Dans un `try`, essaie de créer une note de **25 sur 20**. Dans le `catch (ArgumentException ex)`, affiche `Erreur : ` suivi de `ex.Message`.

✅ **Vérifie :**
```
14/10/2026 | Potions | Philtre de sommeil : 15/20 (15,0/20)
Sur 20 : 14
Erreur : La note doit être entre 0 et 20.
```
Essaie aussi un sujet vide, `sur` = 0 et une date dans le futur : chacun doit afficher son propre message.

🏁 **Fin de la partie 1.** Garde la section *Potions*, et crée aussi la section **Sortilèges** (`Lancer, contrer et briser les sorts`) : tu en auras besoin plus tard. Le reste des tests, tu peux l'effacer.

---

# PARTIE 2 — La magie : sorts et potions

## Étape 4 — La classe abstraite `Magie`

🎯 Un sort et une potion ont des choses en commun : un **nom** et une **description**. On écrit ça **une fois**, dans une classe parent.
Mais une « magie » toute seule, ça n'existe pas : c'est **soit** un sort, **soit** une potion. La classe sera donc **abstraite**.

1. Dans `Models`, ajoute une classe **`Magie`** et rends-la abstraite (`abstract class`).
2. Déclare 2 propriétés **sans set** : `Nom` et `Description` (`string`).
3. Crée un constructeur **`protected`** qui reçoit le nom et la description.
   💡 Pourquoi `protected` ? On ne peut pas faire `new Magie(...)` (elle est abstraite). Les **seuls** qui appelleront ce constructeur, ce sont les enfants, avec `: base(...)`.
4. Vérifie les deux textes (obligatoires) : `Le nom de la magie est obligatoire.` et `La description de la magie est obligatoire.` Remplis-les avec `.Trim()`.
5. Redéfinis `ToString()` : `Lévitation : Fait flotter un objet dans les airs`.

✅ **Vérifie :** le programme compile. 🧪 `new Magie("x", "y")` ne compile pas : note le code de l'erreur.

---

## Étape 5 — La classe `Sort`

1. Dans `Models`, ajoute une classe **`Sort`** qui hérite de `Magie`.
2. Ajoute une propriété sans set `Incantation` (`string`) : les mots magiques à prononcer.
3. Crée le constructeur : `nom`, `description`, `incantation`. Les deux premiers vont au parent avec `: base(nom, description)`.
4. L'incantation est obligatoire : `L'incantation du sort est obligatoire.`
5. Redéfinis `ToString()` en **réutilisant** celle du parent (`base.ToString()`) :
   ```
   [Sort] Lévitation : Fait flotter un objet dans les airs - incantation : "Aerolevis"
   ```
   💡 Pour écrire un guillemet `"` dans un texte : `\"`.

✅ **Vérifie :** crée le sort *Lévitation* (`Fait flotter un objet dans les airs`, `Aerolevis`) et affiche-le. Un sort sans incantation est refusé.

---

## Étape 6 — La classe abstraite `Potion`

🎯 Une potion a une **recette**. Mais il n'existe pas de potion « tout court » : il existe des **élixirs**, des **fioles**, des **philtres** (étape 8).
`Potion` est donc **elle aussi abstraite**, alors qu'elle est l'enfant de `Magie`. Une classe abstraite peut hériter d'une autre classe abstraite !

1. Dans `Models`, ajoute une classe **abstraite** **`Potion`** qui hérite de `Magie`.
2. Ajoute une propriété sans set `Recette` (`string`), obligatoire : `La recette de la potion est obligatoire.`
3. Crée un constructeur **`protected`** : `nom`, `description`, `recette`.
4. Redéfinis `ToString()` avec `base.ToString()` :
   ```
   [Potion] Élixir de soin : Referme les blessures en un instant - recette : Racine de mandragore, eau de source, plume de phénix
   ```

✅ **Vérifie :** le programme compile.

---

## Étape 7 — Les 4 interfaces des potions

🎯 Comme dans *Minecraft* : certaines potions se **boivent**, d'autres se **lancent**, certaines font les deux.
Certaines **donnent** quelque chose, d'autres en **retirent**. Ce ne sont pas des « sortes » de potions (on ne peut hériter que d'**une** classe),
ce sont des **capacités** qu'une potion a ou n'a pas : ce sont des **interfaces**. Et une classe peut en signer **plusieurs**.

Dans le dossier `Interfaces`, ajoute 4 interfaces (clic droit > *Ajouter* > *Nouvel élément* > *Interface*) :

| Interface | Contenu | Ça veut dire... |
|---|---|---|
| `IBuvable` | `string Boire();` | on peut la boire |
| `IJetable` | `string Lancer();` | on peut la lancer sur quelqu'un |
| `IBienfaisante` | `string Bonus { get; }` | elle **donne** quelque chose (ex : `+4 points de vie`) |
| `IMalfaisante` | `string Malus { get; }` | elle **retire** quelque chose (ex : `-6 points de vie`) |

💡 Une interface ne contient **pas de code** : juste la signature et un `;` (`Demo08`, step 02).

✅ **Vérifie :** le programme compile.

---

## Étape 8 — Les élixirs, les fioles et les philtres

Dans `Models`, ajoute 3 classes qui héritent de `Potion`, et qui signent chacune **plusieurs** interfaces :

| Classe | Hérite de | Signe | Ce qu'elle est |
|---|---|---|---|
| `Elixir` | `Potion` | `IBuvable`, `IBienfaisante` | se boit et fait du bien |
| `Fiole` | `Potion` | `IJetable`, `IMalfaisante` | se lance et fait du mal |
| `Philtre` | `Potion` | `IBuvable`, `IJetable`, `IMalfaisante` | se boit **ou** se lance, et retire quelque chose |

💡 La syntaxe : `class Philtre : Potion, IBuvable, IJetable, IMalfaisante` (la classe parent **d'abord**, puis les interfaces).

Pour chaque classe :
1. une propriété sans set `Bonus` (élixir) ou `Malus` (fiole, philtre) : c'est elle qui remplit le contrat `IBienfaisante` / `IMalfaisante` ;
2. un constructeur : `nom`, `description`, `recette`, puis `bonus` ou `malus`. Les 3 premiers vont au parent.
   Le bonus / malus est obligatoire : `Un élixir doit donner quelque chose.`, `Une fiole doit retirer quelque chose.`, `Un philtre doit retirer quelque chose.`
3. les méthodes du contrat, qui **retournent** une phrase :

| Classe | Méthode | Retourne |
|---|---|---|
| `Elixir` | `Boire()` | `Tu bois Élixir de soin : +4 points de vie !` |
| `Fiole` | `Lancer()` | `Tu lances Fiole explosive : -6 points de vie pour ta cible !` |
| `Philtre` | `Boire()` | `Tu bois Philtre de sommeil... endormi pendant une heure pour toi !` |
| `Philtre` | `Lancer()` | `Tu lances Philtre de sommeil : endormi pendant une heure pour ta cible !` |

✅ **Vérifie :** le programme compile. Si Visual Studio souligne en rouge le nom de la classe, c'est qu'il manque une méthode ou une propriété du contrat.

---

## Étape 9 — Tester la magie

Dans `Program.cs`, crée ces 4 magies :

| Classe | Nom | Description | Incantation / recette | Bonus / malus |
|---|---|---|---|---|
| `Sort` | Lévitation | Fait flotter un objet dans les airs | Aerolevis | — |
| `Elixir` | Élixir de soin | Referme les blessures en un instant | Racine de mandragore, eau de source, plume de phénix | +4 points de vie |
| `Fiole` | Fiole explosive | Explose en mille éclats au contact | Poudre de feu, soufre, écaille de dragon | -6 points de vie |
| `Philtre` | Philtre de sommeil | Endort pendant une heure | Lavande, pavot, larme de lune | endormi pendant une heure |

1. Range-les dans une **`List<Magie>`** nommée `grimoire` (un sort et des potions dans la **même** liste : ils **sont tous des** `Magie`).
2. Avec un `foreach`, affiche chaque magie. Puis, **seulement si c'est une potion**, affiche ce qu'on peut en faire :
   - `if (magie is IBuvable buvable)` → affiche `buvable.Boire()` ;
   - `if (magie is IJetable jetable)` → affiche `jetable.Lancer()`.
   💡 `is` avec une variable : on teste **et** on récupère l'objet « vu comme » l'interface, en une ligne (`Demo08`, step 08).

✅ **Vérifie :**
```
[Sort] Lévitation : Fait flotter un objet dans les airs - incantation : "Aerolevis"
[Potion] Élixir de soin : Referme les blessures en un instant - recette : Racine de mandragore, eau de source, plume de phénix
Tu bois Élixir de soin : +4 points de vie !
[Potion] Fiole explosive : Explose en mille éclats au contact - recette : Poudre de feu, soufre, écaille de dragon
Tu lances Fiole explosive : -6 points de vie pour ta cible !
[Potion] Philtre de sommeil : Endort pendant une heure - recette : Lavande, pavot, larme de lune
Tu bois Philtre de sommeil... endormi pendant une heure pour toi !
Tu lances Philtre de sommeil : endormi pendant une heure pour ta cible !
```
Le sort n'est ni buvable ni jetable : rien ne s'affiche en dessous. Le philtre est les deux : 2 lignes.

🏁 **Fin de la partie 2.** Garde ta liste `grimoire` et ses 4 magies.

---

# PARTIE 3 — Les maisons

## Étape 10 — La classe `Animal`

🎯 Chaque maison a un animal à son effigie : un phénix, un cerf...
💡 Pourquoi `Animal` n'est **pas** abstraite ? Une classe est abstraite quand on ne crée **jamais** d'objet « tout court » avec elle (comme `Magie`).
Ici, on **crée vraiment** des animaux (`new Animal("Phénix", ...)`), et un phénix n'a rien de plus qu'un cerf : un nom et une description. Pas besoin d'enfants, donc pas besoin d'abstraction.

1. Dans `Models`, ajoute une classe **`Animal`** avec 2 propriétés sans set : `Nom` et `Description` (obligatoires : `Le nom de l'animal est obligatoire.`, `La description de l'animal est obligatoire.`).
2. Redéfinis `ToString()` : `Phénix, l'oiseau de feu qui renaît de ses cendres`.

✅ **Vérifie :** le programme compile.

---

## Étape 11 — L'énumération `Couleur` et la classe `Maison`

1. Dans `Models`, ajoute une `enum` **`Couleur`** avec 7 valeurs : `Rouge`, `Vert`, `Bleu`, `Violet`, `Jaune`, `Noir`, `Blanc`.
   💡 Ajoute une classe, puis remplace `class` par `enum`.
2. Ajoute une classe **`Maison`** avec 4 propriétés sans set :

| Propriété | Type | Exemple |
|---|---|---|
| `Nom` | `string` | Braise |
| `Embleme` | `string` | Une plume de feu sur un bouclier |
| `Couleur` | `Couleur` (ton enum) | Rouge |
| `Animal` | `Animal` | le phénix |

3. Crée le constructeur avec ces 4 paramètres. Vérifie : nom obligatoire (`Le nom de la maison est obligatoire.`), emblème obligatoire (`L'emblème de la maison est obligatoire.`), animal pas `null` (`ThrowIfNull`).
4. Redéfinis `ToString()` :
   ```
   Braise (Rouge) - emblème : Une plume de feu sur un bouclier - animal : Phénix, l'oiseau de feu qui renaît de ses cendres
   ```

💡 **Héritage ou composition ?** Une maison **n'est pas** un animal (pas de `Maison : Animal`) : elle **a** un animal. C'est de la **composition** : une propriété dont le type est une autre classe.
Pour s'en souvenir : « **est un** » → héritage, « **a un** » → composition. Un élève **est une** personne ; une maison **a un** animal ; une note **a une** section.

✅ **Vérifie :** crée la maison *Braise* (Rouge, `Une plume de feu sur un bouclier`, avec le phénix) et affiche-la. Une maison sans animal (`null`) est refusée.

🏁 **Fin de la partie 3.** Garde la maison *Braise*.

---

# PARTIE 4 — Les personnes

## Étape 12 — La classe abstraite `Personne`

🎯 Un élève et un professeur ont beaucoup en commun : un matricule, un nom, un prénom, une date de naissance, un âge, et les sorts et potions qu'ils connaissent.
Une « personne » toute seule n'existe pas dans l'école : la classe sera **abstraite**.

1. Dans `Models`, ajoute une classe abstraite **`Personne`**.
2. Déclare 4 propriétés :

| Propriété | Type | Set | Pourquoi ? |
|---|---|---|---|
| `Matricule` | `string` | **aucun** (`{ get; }`) | un matricule ne change jamais |
| `Nom` | `string` | `private set` | rempli par la méthode `InsertNom` |
| `Prenom` | `string` | `private set` | rempli par la méthode `InsertPrenom` |
| `DateNaissance` | `DateTime` | **aucun** | on ne change pas de date de naissance |

3. Crée 2 méthodes **`private`** :
   - `InsertNom(string nom)` : si le nom est vide → `ArgumentException` `Le nom est obligatoire.` Sinon, `Nom = nom.Trim();`
   - `InsertPrenom(string prenom)` : pareil, avec `Le prénom est obligatoire.`
   💡 C'est exactement `InsertPrenom` de `Demo09.Exception/Models/Personne.cs`. Pourquoi `private` ? C'est la cuisine interne de la classe.
4. Crée un constructeur **`protected`** qui reçoit `matricule`, `nom`, `prenom`, `dateNaissance` :
   - si le matricule est vide → `Le matricule est obligatoire.`
   - si la date de naissance est dans le futur → `La date de naissance ne peut pas être dans le futur.`
   - `Matricule` = le matricule avec `.Trim().ToUpper()` (ainsi `e-001` devient `E-001`) ;
   - appelle `InsertNom` et `InsertPrenom`, puis remplis `DateNaissance`.
5. **Les sorts et potions connus** :
   1. ajoute un champ **`private`** `List<Magie> _magies`, initialisé avec une liste vide ;
   2. une méthode `bool Connait(Magie magie)` qui retourne `true` si la magie est dans la liste (💡 `Contains`) ;
   3. une méthode `void Apprendre(Magie magie)` : `ThrowIfNull`, puis si la personne la connaît déjà → `InvalidOperationException` `Edmond Valombre connaît déjà Lévitation.` Sinon, ajoute-la ;
   4. deux propriétés calculées pour **lire** sans pouvoir **modifier** : `NombreDeMagies` (`int`) et `Magies` (`Magie[]`, qui retourne `_magies.ToArray()`).
   💡 `ToArray()` fabrique une **copie** : si quelqu'un modifie le tableau reçu, la vraie liste ne bouge pas.

✅ **Vérifie :** le programme compile.

---

## Étape 13 — L'âge : une propriété calculée et une méthode `protected`

🎯 L'âge ne doit **jamais** être stocké : il change tous les ans ! On le **calcule**. Et on aura besoin du **même calcul** pour les années de professorat et de direction.

1. Dans `Personne`, crée une méthode **`protected`** `int CalculerAnneesEntre(DateTime debut, DateTime fin)` qui retourne le nombre d'années **complètes** :
   1. `int annees = fin.Year - debut.Year;`
   2. si l'anniversaire n'est pas encore passé (`fin < debut.AddYears(annees)`), retire 1 ;
   3. retourne `annees`.
   💡 Pourquoi `protected` ? `Professeur` et `Directeur` en auront besoin (ce sont des enfants), mais `Program.cs` n'a rien à en faire.
2. Ajoute une propriété calculée `Age` (`int`, juste un `get`) : `CalculerAnneesEntre(DateNaissance, DateTime.Today)`.

✅ **Vérifie :** le programme compile.

---

## Étape 14 — Ce que chaque enfant doit écrire : 2 propriétés abstraites, et `ToString`

1. Dans `Personne`, déclare 2 propriétés **abstraites** (pas de corps : ce sont les enfants qui les écriront) :
   - `public abstract string Role { get; }` : le rôle dans l'école (*élève de 2e année*, *directeur*...) ;
   - `public abstract int PourcentageMagieMinimum { get; }` : le pourcentage du grimoire qu'il faut connaître (le tableau de l'histoire).
2. Redéfinis `ToString()` : `[E-001] Lina Corbin, 13 ans - élève de 2e année, maison Braise`, c'est-à-dire `[Matricule] Prenom Nom, Age ans - Role`.
   💡 `ToString` utilise `Role` sans savoir **quel** enfant elle a devant elle : c'est le polymorphisme.

✅ **Vérifie :** le programme compile.

---

## Étape 15 — La classe `Eleve`

1. Dans `Models`, ajoute une classe **`Eleve`** qui hérite de `Personne`.
2. Ajoute 2 propriétés :
   - `Annee` (`int`, **`private set`**) : de 1 à 7. 💡 Pourquoi `private set` ? L'année **change** (étape 19), mais **seulement** par une méthode de la classe.
   - `Maison` (`Maison`, **sans set**) : un élève ne change jamais de maison.
3. Crée une méthode **`private`** `InsertAnnee(int annee)` : si l'année n'est pas entre 1 et 7 → `L'année doit être entre 1 et 7.` Sinon, remplis `Annee`.
4. Crée le constructeur : `matricule`, `nom`, `prenom`, `dateNaissance`, `annee`, `maison`. Les 4 premiers vont au parent avec `: base(...)`.
   - la maison n'est pas `null` (`ThrowIfNull`) ;
   - si `Age` est plus petit que **11** → `ArgumentException` `Un élève doit avoir au moins 11 ans (6 an(s)).` (avec le vrai âge) ;
     💡 On peut déjà utiliser `Age` ici, parce que `: base(...)` s'exécute **avant** : la partie `Personne` est déjà construite (`Demo10`).
   - appelle `InsertAnnee(annee)` et remplis `Maison`.
5. Redéfinis `Role` : `élève de 1re année, maison Braise` si `Annee` vaut 1, sinon `élève de 2e année, maison Braise`...
6. Le pourcentage minimum dépend de l'année :
   1. crée une méthode **`private static`** `int PourcentagePourLAnnee(int annee)` qui retourne le pourcentage du tableau de l'histoire (un `switch` : 1 → 0, 2 → 5, 3 → 10, 4 → 20, 5 → 35, 6 → 45, 7 → 50) ;
      💡 `static` parce qu'elle n'utilise aucune donnée de l'élève : elle reçoit l'année en paramètre. On en aura besoin pour l'année **actuelle** et pour l'année **suivante** (étape 19).
   2. redéfinis `PourcentageMagieMinimum` : il retourne `PourcentagePourLAnnee(Annee)`.

✅ **Vérifie :** dans `Program.cs` :
1. Crée Lina : matricule `e-001`, nom `  Corbin ` (avec des espaces), prénom `Lina`, née le 15/04/2013, en 2e année, maison Braise. Affiche-la, puis son `PourcentageMagieMinimum` :
   ```
   [E-001] Lina Corbin, 13 ans - élève de 2e année, maison Braise
   Minimum : 5 %
   ```
2. Un élève né le `DateTime.Today.AddYears(-12).AddDays(1)` (anniversaire **demain**) a **11** ans ; né le `DateTime.Today.AddYears(-12).AddDays(-1)`, il en a **12**.
3. Dans des `try/catch` : un élève de 10 ans, un élève en 8e année, un nom vide → chacun son message.
4. Lina apprend *Lévitation* : son `NombreDeMagies` vaut 1. Elle essaie de l'apprendre une 2e fois → `Lina Corbin connaît déjà Lévitation.`
5. 🧪 **Provoque 3 erreurs** (puis mets-les en commentaire) : `new Personne(...)`, `lina.Annee = 5;`, `lina.InsertNom("Dupont");`

---

## Étape 16 — L'interface `IEvaluable`

🎯 Un contrat : « tout ce qui est `IEvaluable` peut recevoir des notes et calculer sa moyenne ».

1. Dans `Interfaces`, ajoute l'interface **`IEvaluable`** avec 3 méthodes :
   - `void AjouterNote(Note note);`
   - `double CalculerMoyenne();` → la moyenne générale, sur 20 ;
   - `double CalculerMoyenne(Section section);` → la moyenne dans **une** section, sur 20.
   💡 Même nom, paramètres différents : c'est une **surcharge**, comme les constructeurs de `Demo10`.

✅ **Vérifie :** le programme compile.

---

## Étape 17 — Les notes de l'élève

1. Fais signer le contrat : `class Eleve : Personne, IEvaluable`.
2. Ajoute un champ **`private`** `List<Note> _notes` (liste vide au départ).
   💡 Si la liste était publique, n'importe qui pourrait faire `lina.Notes.Clear()` sans passer par nos vérifications. Comme `Agence` dans `Demo09`.
3. `AjouterNote` : `ThrowIfNull`, puis ajoute la note.
4. 2 propriétés calculées : `NombreDeNotes` (`int`) et `Notes` (`Note[]`, avec `ToArray()`).
5. `CalculerMoyenne()` : 0 s'il n'y a aucune note, sinon la moyenne des `Sur20`.
   💡 On fait la moyenne des notes **sur 20**, parce qu'un 7/10 et un 15/20 ne se comparent pas autrement.
6. `CalculerMoyenne(Section section)` : pareil, avec seulement les notes de cette section (0 si aucune).

✅ **Vérifie :** ajoute à Lina 15/20 en Potions (14/10/2026, `Philtre de sommeil`), 7/10 en Potions (21/10/2026, `Philtre de rire`) et 12/20 en Sortilèges (21/10/2026, `Sort de lévitation`) :
```
Moyenne : 13,7
Potions : 14,5
Sortilèges : 12,0
Nombre de notes : 3
```

---

## Étape 18 — Les exceptions de l'école

🎯 `ArgumentException` veut dire « la donnée est mal remplie ». Mais un élève qui a 8/20 et veut passer dans l'année supérieure, ce n'est pas une donnée mal remplie :
c'est une **règle de l'école** qui dit non. On crée nos **propres** exceptions, avec un nom qui parle.

1. Dans `Exceptions`, ajoute **`EcoleException`** qui hérite de `Exception`, avec un constructeur qui reçoit un `message` et le passe au parent (`: base(message)`).
   C'est la « maman » de toutes les exceptions de l'école (comme `BibliothequeException` dans le projet `Demo`).
2. Ajoute **`PassageRefuseException`** (enfant de **`EcoleException`**) :
   - 2 propriétés sans set : `Matricule` (`string`) et `Moyenne` (`double`) ;
   - un constructeur qui les reçoit, les remplit, et donne au parent le message `Passage refusé pour E-002 : 8,3/20 de moyenne, il faut au moins 10/20.`
   💡 Le message se construit directement dans le `: base($"...")`, comme `LivreIndisponibleException` dans le projet `Demo`.
3. Ajoute **`ConnaissancesInsuffisantesException`** (enfant de `EcoleException`) :
   - 3 propriétés sans set : `Matricule` (`string`), `Pourcentage` (`double`) et `Minimum` (`int`) ;
   - un constructeur qui reçoit **la personne**, le pourcentage et le minimum. Message :
     `Lina Corbin connaît 15 % des sorts et potions de l'école, il en faut au moins 20 %.`
     💡 `{pourcentage:N0}` affiche le nombre sans chiffre après la virgule.

✅ **Vérifie :** le programme compile.

---

## Étape 19 — Passer dans l'année supérieure

🎯 L'élève connaît sa moyenne et son année. Mais le **pourcentage du grimoire** qu'il connaît, il ne peut pas le calculer : il ne connaît pas le grimoire de l'école !
C'est donc l'école qui le lui **donnera** en paramètre (étape 29).

1. Dans `Eleve`, crée `PasserAnneeSuivante(double pourcentageConnu)` qui vérifie, **dans cet ordre** :
   1. déjà en **7e année** → `InvalidOperationException` : `Zoé Lambert est déjà en 7e année.`
      💡 `InvalidOperationException` = « tu ne peux pas faire ça **maintenant**, dans l'état où est l'objet ».
   2. moyenne générale **sous 10** → `PassageRefuseException` ;
   3. `pourcentageConnu` plus petit que le minimum de l'**année suivante** (`PourcentagePourLAnnee(Annee + 1)`) → `ConnaissancesInsuffisantesException` ;
   4. sinon, l'année augmente de 1. 💡 Réutilise `InsertAnnee(Annee + 1)`.

✅ **Vérifie :**
- `lina.PasserAnneeSuivante(15)` (13,7 de moyenne, 15 % ≥ 10 %) → Lina est en **3e** année.
- Encore une fois avec 15 % : la 4e année demande 20 % → `Lina Corbin connaît 15 % des sorts et potions de l'école, il en faut au moins 20 %.`
- Hugo (`E-002`, Marchal, né le 03/09/2012, 3e année, maison Braise, **aucune note**) → `Passage refusé pour E-002 : 0,0/20 de moyenne, il faut au moins 10/20.`
- Zoé (`E-005`, Lambert, née le 24/12/2010, **7e** année, maison Braise) → `Zoé Lambert est déjà en 7e année.`
- Mets ces essais dans un `try` avec **3 `catch`** : `PassageRefuseException`, `ConnaissancesInsuffisantesException` et `InvalidOperationException`.

---

## Étape 20 — La classe abstraite `Professeur`

🎯 Dans l'école, il y a deux sortes de professeurs : les **enseignants**, qui donnent cours et **évaluent** les élèves, et le **directeur**,
qui est un professeur lui aussi, mais qui **dirige** l'école et **ne donne plus d'évaluation**.
Un professeur est donc **toujours** l'un ou l'autre : `Professeur` sera **abstraite**, avec deux enfants : `Enseignant` et `Directeur`.

1. Dans `Models`, ajoute une classe **abstraite** **`Professeur`** qui hérite de `Personne`.
2. Ajoute 2 propriétés sans set : `DateDebutCarriere` (`DateTime`) et `Section` (`Section`).
3. Ajoute la propriété calculée `AnneesDeProfessorat` (`int`). 💡 Réutilise la méthode `protected` de l'étape 13 : c'est pour ça qu'elle est `protected` !
4. Crée un constructeur **`protected`** : `matricule`, `nom`, `prenom`, `dateNaissance`, `dateDebutCarriere`, `section`. Vérifie :
   - la section n'est pas `null` ;
   - le début de carrière n'est pas dans le futur → `La date de début de carrière ne peut pas être dans le futur.`
   - le professeur avait **au moins 18 ans** au début de sa carrière → `Un professeur doit avoir au moins 18 ans au début de sa carrière.`
     💡 Cette règle **dépend d'une autre donnée** (`DateNaissance`, déjà remplie par `: base(...)`). `DateNaissance.AddYears(18)` = le jour de ses 18 ans.
5. Redéfinis `Role` : `professeur (Potions) depuis 22 an(s)`.
6. Redéfinis `PourcentageMagieMinimum` : il retourne **50**.

⚠️ **`Professeur` ne signe AUCUNE interface d'évaluation.** On verra pourquoi à l'étape 22.

✅ **Vérifie :** le programme compile.

---

## Étape 21 — L'interface `IExaminateur` et la classe `Enseignant`

🎯 Un examinateur, c'est quelqu'un qui a une section et qui peut **évaluer**. Et qui peut-il évaluer ? N'importe quoi qui est `IEvaluable` !

1. Dans `Interfaces`, ajoute l'interface **`IExaminateur`** :
   - une propriété `Section Section { get; }` ;
   - une méthode `Note Evaluer(IEvaluable evalue, DateTime dateExamen, string sujet, double valeur, double sur);`
   💡 Le paramètre est de type **interface** (`Demo08`, step 09) : l'examinateur se fiche de savoir si c'est un élève, il veut juste quelque chose qui accepte des notes.
2. Dans `Models`, ajoute la classe **`Enseignant`** : `class Enseignant : Professeur, IExaminateur`.
   - son constructeur reçoit les 6 paramètres et les donne **tous** au parent (le corps du constructeur est vide) ;
   - la propriété `Section` existe déjà (héritée de `Professeur`) : elle remplit le contrat toute seule ;
   - écris `Evaluer` : `ThrowIfNull(evalue)`, crée la note **avec la section de l'enseignant** (un enseignant de Potions ne donne que des notes de Potions), donne-la à `evalue` avec `AjouterNote`, et retourne-la.
3. `Enseignant` ne redéfinit ni `Role` ni `PourcentageMagieMinimum` : il garde ceux de `Professeur`.

✅ **Vérifie :**
- Clémence Ferrand (`P-002`, née le 21/06/1979, carrière depuis le 01/09/2004, Potions) :
  ```
  [P-002] Clémence Ferrand, 47 ans - professeur (Potions) depuis 22 an(s)
  ```
- Un enseignant né le 12/05/1995 qui aurait commencé le 01/09/2010 → refusé (il avait 15 ans).
- Clémence évalue Hugo (14/10/2026, `Philtre de sommeil`, 8 sur 20). Affiche la note retournée et le nombre de notes de Hugo :
  ```
  14/10/2026 | Potions | Philtre de sommeil : 8/20 (8,0/20)
  Hugo a 1 note(s)
  ```

---

## Étape 22 — La classe `Directeur`

🎯 Un directeur **est** un professeur (il a une carrière et une section), mais un professeur n'est **pas forcément** directeur.
Et un directeur **ne donne plus d'évaluation** : il ne doit **pas** être `IExaminateur`.

💡 **Pourquoi `Professeur` ne signe pas `IExaminateur` ?** Un enfant **hérite de tout**, y compris des contrats signés par son parent.
Si `Professeur` avait signé `IExaminateur`, `Directeur` l'aurait été aussi, et on ne peut **pas** « dé-signer » un contrat dans un enfant.
C'est pour ça qu'on a fait signer le contrat **plus bas**, par `Enseignant` seulement. Retiens : **on signe une interface au niveau où TOUS les enfants peuvent la respecter.**

1. Dans `Exceptions`, ajoute **`ExperienceInsuffisanteException`** (enfant de `EcoleException`), avec 2 propriétés sans set `Annees` et `Minimum` (`int`).
   Message : `Il faut au moins 10 ans de professorat pour devenir directeur (6 an(s) seulement).`
2. Dans `Models`, ajoute la classe **`Directeur`** : elle hérite de **`Professeur`** (et **pas** d'`Enseignant` !), ne signe **aucune** interface, et elle est **`sealed`** : personne ne peut hériter d'un directeur.
3. Ajoute une propriété sans set `DateNomination` (`DateTime`) et une propriété calculée `AnneesDeDirection` (`int`).
4. Crée le constructeur : les 6 paramètres du professeur + `dateNomination`. Les 6 premiers vont au parent (`Professeur`), qui en donne 4 à `Personne` : l'escalier à 3 marches de `Demo10` !
   - la date de nomination n'est pas dans le futur → `La date de nomination ne peut pas être dans le futur.`
   - il faut au moins **10 ans** entre `DateDebutCarriere` et `dateNomination` → sinon `ExperienceInsuffisanteException`.
5. Redéfinis `Role` **en réutilisant celui du professeur** (`base.Role`) :
   ```
   directeur depuis 15 an(s), professeur (Sortilèges) depuis 40 an(s)
   ```
6. Redéfinis `PourcentageMagieMinimum` : **70**. 💡 `Professeur` l'avait déjà redéfini (50), `Directeur` le redéfinit **encore** : c'est la redéfinition en cascade (`Demo07`, EXO 04).
7. 🧪 **Provoque une erreur :** crée une classe `SousDirecteur : Directeur`. Note le code de l'erreur, puis supprime la classe.

✅ **Vérifie :**
- Edmond Valombre (`P-001`, né le 12/03/1962, carrière depuis le 01/09/1986, Sortilèges, nommé le 01/09/2011) :
  ```
  [P-001] Edmond Valombre, 64 ans - directeur depuis 15 an(s), professeur (Sortilèges) depuis 40 an(s)
  ```
- Une carrière depuis le 01/09/2005 et une nomination le 01/09/2011 → `Il faut au moins 10 ans de professorat pour devenir directeur (6 an(s) seulement).`
- Affiche `edmond is IExaminateur` → **`False`**. Affiche `clemence is IExaminateur` → **`True`**.
- 🧪 Essaie `edmond.Evaluer(...)` : ça ne compile pas, le directeur ne sait pas évaluer.
- **Polymorphisme :** `Personne personne = edmond;` puis affiche `personne.PourcentageMagieMinimum` → **70** (et pas 50) : c'est bien la version du **directeur**.

🏁 **Fin de la partie 4.** Garde : le grimoire (4 magies), les sections Potions et Sortilèges, la maison Braise, Lina, Hugo, Clémence et Edmond.

---

# PARTIE 5 — L'école

## Étape 23 — La classe `Ecole`

1. Dans `Models`, ajoute une classe **`Ecole`**.
2. Ajoute 5 champs **`private`**, chacun initialisé avec une liste vide :
   `_grimoire` (`List<Magie>`), `_maisons` (`List<Maison>`), `_sections` (`List<Section>`), `_professeurs` (`List<Professeur>`), `_eleves` (`List<Eleve>`).
   💡 `_professeurs` est une liste de `Professeur` : elle peut contenir des enseignants **et** le directeur, puisqu'ils **sont tous des** professeurs.
3. Ajoute la propriété `Nom` (`string`) avec un **`private set` qui vérifie** la valeur, grâce au mot-clé `field` :
   ```csharp
   public string Nom
   {
       get;
       private set
       {
           // si value est vide => ArgumentException "Le nom de l'école est obligatoire."
           // sinon => field = value.Trim();
       }
   }
   ```
   💡 C'est la « nouvelle méthode » de `Demo02` (step 06) : la vérification est **dans** le `set`, donc **toute** affectation de `Nom` est vérifiée.
4. Ajoute 2 propriétés sans set : `AnneeFondation` (`int`) et `Directeur` (`Directeur`).
5. Ajoute la propriété calculée `Anciennete` (`int`) : année actuelle - année de fondation.
6. Crée le constructeur : `nom`, `anneeFondation`, `grimoire` (`List<Magie>`), `directeur`. **Une école ouvre toujours avec son grimoire et son directeur.**
   - `grimoire` et `directeur` ne sont pas `null` ;
   - l'année de fondation n'est pas dans le futur → `L'année de fondation ne peut pas être dans le futur.`
   - remplis `Nom`, `AnneeFondation` et `Directeur` (on complètera le constructeur aux étapes 24 et 25).
7. Ajoute `Renommer(string nouveauNom)` qui fait simplement `Nom = nouveauNom;` (la vérification se fait toute seule dans le `set`).

✅ **Vérifie :** crée **ton** école (le nom que tu veux !), fondée en 1312, avec le grimoire et Edmond. Affiche :
```
Académie d'Astralys existe depuis 714 ans
```
Puis essaie `Renommer(" ")` dans un `try/catch` → `Le nom de l'école est obligatoire.`

---

## Étape 24 — Remplir l'école

🎯 Les listes sont `private` : le **seul** moyen d'y ajouter quelque chose, c'est de passer par les méthodes de l'école, qui vérifient tout.
Et certaines règles, **seule l'école peut les vérifier** : un élève connaît son matricule, mais pas ceux des autres !

1. Dans `Exceptions`, ajoute **`MatriculeDejaUtiliseException`** (enfant de `EcoleException`) avec une propriété `Matricule`.
   Message : `Le matricule E-001 est déjà utilisé dans l'école.`
2. Dans `Ecole`, une méthode **`private`** `VerifierMatriculeLibre(string matricule)` : parcourt les professeurs **et** les élèves, et lance `MatriculeDejaUtiliseException` si le matricule existe déjà.
3. Les méthodes d'ajout :

| Méthode | Vérifications (après `ThrowIfNull`) | Message |
|---|---|---|
| `AjouterMagie(Magie magie)` | pas deux magies du même nom (sans tenir compte des majuscules) | `ArgumentException` : `Lévitation est déjà dans le grimoire.` |
| `AjouterMaison(Maison maison)` | pas deux maisons du même nom | `ArgumentException` : `La maison Braise existe déjà.` |
| `AjouterSection(Section section)` | pas deux sections du même nom | `ArgumentException` : `La section Potions existe déjà.` |
| `EngagerProfesseur(Professeur professeur)` | sa section est dans `_sections` (💡 `Contains`), puis `VerifierMatriculeLibre` | `InvalidOperationException` : `La section Potions n'existe pas dans l'école.` |
| `InscrireEleve(Eleve eleve)` | sa maison est dans `_maisons`, puis `VerifierMatriculeLibre` | `InvalidOperationException` : `La maison Braise n'existe pas dans l'école.` |

4. Complète le **constructeur** de `Ecole` : après avoir rempli `Nom` et `AnneeFondation`,
   1. ajoute chaque magie du grimoire reçu avec `AjouterMagie` (un `foreach`) ;
      💡 Pourquoi ne pas faire simplement `_grimoire = grimoire;` ? Parce que celui qui a créé l'école garde la liste reçue : il pourrait encore y ajouter ce qu'il veut sans passer par nos vérifications ! On **recopie** dans notre propre liste.
   2. ajoute la section du directeur (`AjouterSection(directeur.Section)`) ;
   3. engage le directeur (`EngagerProfesseur(directeur)`) — un `Directeur` **est un** `Professeur` ;
   4. remplis `Directeur`.

✅ **Vérifie :**
- Engager Clémence (Potions) **avant** d'avoir ajouté la section Potions → `La section Potions n'existe pas dans l'école.` Ajoute la section, puis réessaie → OK.
- Ajouter une section `POTIONS` → `La section POTIONS existe déjà.`
- Inscrire Lina avant d'avoir ajouté la maison Braise → refusé. Ajoute Braise, puis inscris Lina → OK.
- Un autre élève `E-001` → `Le matricule E-001 est déjà utilisé dans l'école.` Un élève `p-002` → refusé aussi (c'est le matricule de Clémence).
- 🧪 `ecole._eleves.Add(...)` depuis `Program.cs` ne compile pas : la liste est privée.

---

## Étape 25 — Connaître assez de magie pour entrer

🎯 Combien du grimoire une personne connaît-elle ? La personne ne le sait pas : elle ne connaît pas le grimoire de l'école. **L'école**, si.
Et ce que chacun doit connaître, c'est la personne qui le dit, avec `PourcentageMagieMinimum` : l'école n'a même pas besoin de savoir si c'est un élève, un enseignant ou le directeur !

1. Dans `Ecole`, crée `double CalculerPourcentageConnu(Personne personne)` :
   - si le grimoire est vide, retourne 100 (il n'y a rien à savoir) ;
   - sinon, compte les magies du grimoire que la personne `Connait`, et retourne `connues * 100.0 / _grimoire.Count`.
   💡 `100.0` et pas `100` : sinon la division est **entière** et 1 * 100 / 3 donne 33 au lieu de 33,33.
2. Crée une méthode **`private`** `VerifierConnaissances(Personne personne)` : si le pourcentage connu est plus petit que `personne.PourcentageMagieMinimum` → `ConnaissancesInsuffisantesException`.
   💡 **Polymorphisme** : la même ligne demande 5 % pour Lina, 50 % pour Clémence et 70 % pour Edmond, sans aucun `if`.
3. Appelle `VerifierConnaissances` dans `EngagerProfesseur` et dans `InscrireEleve`, juste après `VerifierMatriculeLibre`.

⚠️ À partir de maintenant, tes tests des étapes 23 et 24 vont être **refusés** : Edmond et Clémence ne connaissent encore aucune magie. C'est normal, et c'est même la preuve que ta règle marche !
Ajoute les `Apprendre` ci-dessous **avant** de créer l'école et d'engager Clémence.

✅ **Vérifie** (avec le grimoire de 4 magies de l'étape 9 : 1 magie = 25 %) :
- Fais apprendre à Edmond seulement *Lévitation* et *Élixir de soin* → créer l'école est refusé : `Edmond Valombre connaît 50 % des sorts et potions de l'école, il en faut au moins 70 %.`
- Il apprend aussi *Philtre de sommeil* (75 %) → l'école se crée.
- Clémence n'apprend que *Fiole explosive* (25 %) → refusée (50 % minimum). Elle apprend aussi *Élixir de soin* → engagée.
- Lina (2e année, 5 % minimum) connaît *Lévitation* → inscrite. `CalculerPourcentageConnu(lina)` → 25.

---

## Étape 26 — Lire le contenu de l'école sans pouvoir le casser

1. 2 propriétés calculées : `NombreEleves` et `NombreProfesseurs` (`int`).
2. 5 propriétés calculées qui retournent une **copie** de chaque liste avec `ToArray()` : `Grimoire` (`Magie[]`), `Maisons` (`Maison[]`), `Sections` (`Section[]`), `Professeurs` (`Professeur[]`), `Eleves` (`Eleve[]`).
3. Une méthode `int CompterEleves(Maison maison)` : le nombre d'élèves de cette maison.

✅ **Vérifie :** un `foreach` sur `ecole.Professeurs` affiche Edmond (en premier, engagé par le constructeur) puis Clémence.

---

## Étape 27 — Trouver quelqu'un par son matricule : l'indexeur

🎯 On veut écrire `ecole["E-001"]` pour retrouver une personne, comme `garage["1-ABC-123"]` dans `Demo03`.

1. Dans `Exceptions`, ajoute **`PersonneIntrouvableException`** (enfant de `EcoleException`) avec une propriété `Matricule`.
   Message : `Aucune personne avec le matricule E-999 dans l'école.`
2. Dans `Ecole`, crée un **indexeur en lecture seule** (juste un `get`) qui reçoit un `string matricule` et retourne une **`Personne`** :
   ```csharp
   public Personne this[string matricule]
   {
       get
       {
           // ...
       }
   }
   ```
   1. mets le matricule cherché en majuscules (pour que `e-001` trouve `E-001`) ;
   2. cherche dans les professeurs, puis dans les élèves, et retourne la personne trouvée ;
   3. personne n'a ce matricule → `PersonneIntrouvableException`.
   💡 Le type de retour est `Personne` : l'indexeur peut retourner un élève, un enseignant **ou** le directeur.

✅ **Vérifie :** `Console.WriteLine(ecole["e-001"]);` affiche Lina. `ecole["E-999"]` dans un `try` → `Aucune personne avec le matricule E-999 dans l'école.`

---

## Étape 28 — Encoder une note

🎯 La secrétaire tape le matricule d'un professeur et celui d'un élève. L'école vérifie que le premier est bien un **examinateur** et le second bien un **élève**.

1. Crée `Note EncoderNote(string matriculeProfesseur, string matriculeEleve, DateTime dateExamen, string sujet, double valeur, double sur)` :
   1. retrouve la première personne avec l'indexeur (`this[matriculeProfesseur]`) ;
   2. si ce n'est **pas** un `IExaminateur` → `InvalidOperationException` : `Edmond Valombre ne fait pas passer d'examens : impossible de donner une note.`
   3. retrouve la deuxième ; si ce n'est **pas** un `Eleve` → `InvalidOperationException` : `Clémence Ferrand n'est pas un élève : impossible de lui donner une note.`
   4. demande à l'examinateur d'évaluer l'élève et retourne la note.
   💡 `is not` avec une variable : si ce n'est pas le bon type, on lance l'exception ; sinon, la variable est prête juste après :
   ```csharp
   if (personne is not IExaminateur examinateur)
   {
       throw new InvalidOperationException("...");
   }
   // ici on peut utiliser examinateur
   ```

✅ **Vérifie :**
- `ecole.EncoderNote("P-002", "E-001", new DateTime(2026, 10, 14), "Philtre de sommeil", 15, 20)` → OK.
- Avec `P-001` (le directeur) → `Edmond Valombre ne fait pas passer d'examens : impossible de donner une note.` C'est le contrat de l'étape 22 qui fait le travail !
- Les matricules inversés → `Lina Corbin ne fait pas passer d'examens : impossible de donner une note.`
- Un matricule inconnu → `PersonneIntrouvableException` (lancée par l'indexeur, sans rien écrire de plus !).

---

## Étape 29 — Faire passer un élève

Crée `Eleve FairePasserAnneeSuivante(string matricule)` :
1. retrouve la personne ; si ce n'est pas un `Eleve` → `InvalidOperationException` `Clémence Ferrand n'est pas un élève.`
2. appelle `eleve.PasserAnneeSuivante(...)` en lui **donnant** son pourcentage connu (`CalculerPourcentageConnu(eleve)`) ;
3. retourne l'élève.

💡 Chacun son travail : l'école fournit l'info qu'elle seule possède (le grimoire), l'élève applique ses propres règles (année, moyenne, minimum de l'année suivante).

✅ **Vérifie :** le programme compile. On teste avec les vraies données à l'étape 39.

---

## Étape 30 — Les statistiques de l'école

1. `Eleve TrouverMeilleurEleve()` : parmi les élèves **qui ont au moins une note**, celui qui a la meilleure moyenne (ou `null` si aucun n'a de note).
2. `Professeur TrouverProfesseurLePlusExperimente()` : le professeur qui a le plus d'années de professorat. 💡 Il y a toujours au moins le directeur : commence avec `_professeurs[0]`.
3. `double CalculerMoyenne(Section section)` : la moyenne (sur 20) de **toutes** les notes de cette section, tous élèves confondus (0 si aucune). 💡 Une boucle dans une boucle.

✅ **Vérifie :** le programme compile.

🏁 **Fin de la partie 5.** Ton école est complète et elle se protège toute seule. Efface tes tests : place à l'application !

---

# PARTIE 6 — L'application console

## Étape 31 — Les données de départ

🎯 On ne veut pas retaper toute l'école à chaque lancement. On la crée dans une méthode à part.

1. À la racine du projet, ajoute une classe **`static`** **`Donnees`** (`internal static class Donnees`).
2. Crée `public static Ecole CreerEcole()` qui crée et retourne l'école de l'**annexe** (en bas de ce document), **dans cet ordre** :
   1. les 10 magies du grimoire, rangées dans une `List<Magie>` ;
   2. les 5 sections ;
   3. le directeur, et les 7 magies qu'il connaît ;
   4. l'école (**avec le nom que tu as choisi**, fondée en 1312) ;
   5. les 4 autres sections, puis les 4 maisons ;
   6. chaque enseignant : crée-le, fais-lui apprendre ses magies, **puis** engage-le ;
   7. chaque élève : crée-le, fais-lui apprendre ses magies, **puis** inscris-le ;
   8. les notes, avec `ecole.EncoderNote(...)`.
   💡 Pour éviter 30 lignes `Apprendre`, écris dans `Donnees` une petite méthode `private static void Apprendre(Personne personne, params Magie[] magies)` qui fait un `foreach`. Avec `params`, on l'appelle avec autant de magies qu'on veut : `Apprendre(lina, levitation, lumiere);`
3. Dans `Program.cs`, efface tout et écris `Ecole ecole = Donnees.CreerEcole();`

💡 Si le programme plante au lancement, lis bien le message : c'est une de **tes** règles qui refuse une donnée (une faute dans une date, quelqu'un qui ne connaît pas assez de magie...). C'est la preuve que tes classes se protègent !

✅ **Vérifie :** `ecole.NombreProfesseurs`, `ecole.NombreEleves`, `ecole.Grimoire.Length` → `5`, `5` et `10`.

---

## Étape 32 — Les méthodes de saisie

🎯 Aucune saisie ne doit faire planter le programme. Écris ces méthodes **tout en bas de `Program.cs`**, avec `static` :

| Méthode | Ce qu'elle fait |
|---|---|
| `string DemanderTexte(string question)` | redemande tant que le texte est vide : `Ce champ est obligatoire, recommence : ` |
| `int DemanderEntier(string question, int min, int max)` | redemande tant que ce n'est pas un nombre entre `min` et `max` : `Tape un nombre entre 1 et 7 : ` |
| `double DemanderDouble(string question)` | redemande tant que ce n'est pas un nombre : `Tape un nombre (ex : 12,5) : ` |
| `DateTime DemanderDate(string question)` | redemande tant que ce n'est pas une date : `Date invalide, format jj/mm/aaaa : ` 💡 `DateTime.TryParse` |

💡 Ces méthodes vérifient seulement le **format**. Les **règles** (une note entre 0 et 20, un élève d'au moins 11 ans...), ce sont tes classes qui les vérifient. Chacun son travail !

✅ **Vérifie :** `DemanderEntier("Ton choix : ", 0, 14)` : tape `abc`, puis `42`, puis `3` → retourne 3.

---

## Étape 33 — Le menu, et un seul endroit pour attraper les erreurs

1. Crée `static void AfficherMenu(Ecole ecole)` (le nom de l'école en majuscules) :
   ```
   ===== ACADÉMIE D'ASTRALYS =====
   1. Présentation de l'école
   2. Les maisons
   3. Les professeurs
   4. Les élèves
   5. Les sections
   6. Le grimoire
   7. Inscrire un élève
   8. Engager un enseignant
   9. Encoder une note
   10. Apprendre un sort ou une potion
   11. Utiliser une potion
   12. Bulletin d'un élève
   13. Passage en année supérieure
   14. Statistiques
   0. Quitter
   ```
2. Dans le code principal, une boucle `do ... while` qui tourne **tant que le choix n'est pas 0** :
   1. `Console.Clear()`, le menu, le choix (entre 0 et 14) ;
   2. un `switch` : pour l'instant chaque `case` affiche `Pas encore fait...`, et le `case 0` affiche `Au revoir et que la magie soit avec toi !` ;
   3. si le choix n'est pas 0 : `Appuie sur une touche pour revenir au menu...` et `Console.ReadKey()`.
3. Mets le `switch` dans un **`try`**, avec **3 `catch`** :

| `catch` | Affiche | Quand ? |
|---|---|---|
| `EcoleException` | `[RÈGLE DE L'ÉCOLE] ` + le message | une règle de l'école refuse (matricule en double, pas assez de magie...) |
| `InvalidOperationException` | `[IMPOSSIBLE] ` + le message | une action impossible (le directeur qui veut noter...) |
| `ArgumentException` | `[DONNÉE INVALIDE] ` + le message | une donnée mal remplie (élève trop jeune, note de 25/20...) |

💡 **Toutes** les actions du menu sont protégées d'un coup : le programme affiche le message et revient au menu, il ne plante plus jamais.
💡 L'ordre des `catch` compte : les enfants **avant** les parents. Un `catch (Exception ex)` serait toujours le **dernier**.

✅ **Vérifie :** le menu s'affiche, chaque choix affiche `Pas encore fait...`, le choix 0 quitte.

---

## Étape 34 — Voir l'école (choix 1 à 6)

Une méthode `static void` par choix, qui reçoit l'école :

1. **`AfficherPresentation`** :
   ```
   Académie d'Astralys, fondée en 1312 (il y a 714 ans)
   Direction  : Edmond Valombre, depuis 15 an(s)
   Maisons    : 4
   Professeurs: 5
   Élèves     : 5
   Sections   : 5
   Grimoire   : 10 sorts et potions
   ```
2. **`AfficherMaisons`** : `===== MAISONS =====` puis les maisons **numérotées à partir de 1** (une boucle `for`), avec leur nombre d'élèves.
3. **`AfficherProfesseurs`** et **`AfficherEleves`** : chaque personne, suivie de ` | magie : 70 %` (le pourcentage connu, avec `:N0`).
4. **`AfficherSections`** : les sections numérotées.
5. **`AfficherGrimoire`** : les magies numérotées. Sous chaque **potion**, une ligne qui dit ce qu'on peut en faire. Écris pour ça une méthode `static string DecrirePotion(Potion potion)` qui construit le texte avec 4 `if ... is ...` :
   `buvable`, `jetable`, `| donne : ...` (avec le `Bonus`), `| retire : ...` (avec le `Malus`).

✅ **Vérifie :**
```
===== MAISONS =====
1. Braise (Rouge) - emblème : Une plume de feu sur un bouclier - animal : Phénix, l'oiseau de feu qui renaît de ses cendres (2 élève(s))
2. Sylve (Vert) - emblème : Un chêne aux racines d'argent - animal : Cerf, le gardien calme et fier des forêts (1 élève(s))
3. Abysse (Bleu) - emblème : Une vague qui brise un rocher - animal : Kraken, la pieuvre géante des profondeurs (1 élève(s))
4. Nocturne (Violet) - emblème : Une lune entourée d'étoiles - animal : Hibou, l'oiseau de nuit qui garde les secrets (1 élève(s))
```
```
===== PROFESSEURS =====
[P-001] Edmond Valombre, 64 ans - directeur depuis 15 an(s), professeur (Sortilèges) depuis 40 an(s) | magie : 70 %
[P-002] Clémence Ferrand, 47 ans - professeur (Potions) depuis 22 an(s) | magie : 50 %
[P-003] Basile Mousseron, 36 ans - professeur (Botanique magique) depuis 11 an(s) | magie : 50 %
[P-004] Selma Lunel, 41 ans - professeur (Astronomie) depuis 17 an(s) | magie : 50 %
[P-005] Victor Delorme, 43 ans - professeur (Sortilèges) depuis 18 an(s) | magie : 60 %
```
```
===== ÉLÈVES =====
[E-001] Lina Corbin, 13 ans - élève de 2e année, maison Braise | magie : 20 %
[E-002] Hugo Marchal, 14 ans - élève de 3e année, maison Abysse | magie : 10 %
[E-003] Nora Belkacem, 12 ans - élève de 1re année, maison Nocturne | magie : 0 %
[E-004] Tim Garnier, 15 ans - élève de 4e année, maison Sylve | magie : 20 %
[E-005] Zoé Lambert, 15 ans - élève de 5e année, maison Braise | magie : 40 %
```
```
===== GRIMOIRE =====
1. [Sort] Lévitation : Fait flotter un objet dans les airs - incantation : "Aerolevis"
...
6. [Potion] Élixir de soin : Referme les blessures en un instant - recette : Racine de mandragore, eau de source, plume de phénix
     buvable | donne : +4 points de vie
...
8. [Potion] Fiole explosive : Explose en mille éclats au contact - recette : Poudre de feu, soufre, écaille de dragon
     jetable | retire : -6 points de vie
9. [Potion] Philtre de sommeil : Endort pendant une heure - recette : Lavande, pavot, larme de lune
     buvable jetable | retire : endormi pendant une heure
...
```
💡 Zoé a 15 ans et pas 16 : son anniversaire (le 24 décembre) n'est pas encore passé. Ton calcul de l'âge est juste !

---

## Étape 35 — Les méthodes pour choisir

1. `static Section ChoisirSection(Ecole ecole)`, `static Maison ChoisirMaison(Ecole ecole)` et `static Magie ChoisirMagie(Ecole ecole)` :
   chacune affiche la liste numérotée (réutilise tes méthodes de l'étape 34), demande un numéro et retourne l'élément choisi. 💡 Le n°1 est à l'index 0 du tableau.
2. `static void ApprendreDesMagies(Ecole ecole, Personne personne)` : affiche le grimoire, puis demande
   `Numéro d'un sort ou d'une potion qu'il/elle connaît (0 pour terminer) : ` en boucle **tant que** le numéro n'est pas 0.
   Pour chaque numéro : si la personne la connaît déjà → `Désarmement : déjà connu.`, sinon elle l'apprend → `Désarmement : ajouté.`
   💡 On teste avec `Connait` **avant** d'appeler `Apprendre` : comme ça, une faute de frappe n'annule pas toute l'inscription.

✅ **Vérifie :** le programme compile.

---

## Étape 36 — Inscrire un élève et engager un enseignant (choix 7 et 8)

1. **`InscrireEleve`** : `===== INSCRIRE UN ÉLÈVE =====`, demande matricule (`Matricule (ex : E-006) : `), prénom, nom, date de naissance, année (1 à 7), puis la maison (`ChoisirMaison`).
   Crée l'élève, fais-lui choisir ce qu'il connaît (`ApprendreDesMagies`), inscris-le, puis affiche `Bienvenue à Jade Morel dans la maison Braise ! Matricule : E-006`.
   ⚠️ **Pas de `try/catch` ici !** Si l'élève est refusé, l'exception remonte toute seule jusqu'au menu (étape 33).
2. **`EngagerEnseignant`** : `===== ENGAGER UN ENSEIGNANT =====`, demande matricule, prénom, nom, date de naissance, début de carrière, la section (`ChoisirSection`),
   crée un **`Enseignant`**, `ApprendreDesMagies`, engage-le, puis affiche `Ilan Roche rejoint l'équipe en Créatures magiques !`

✅ **Vérifie :**
- Jade Morel, `E-001` → `[RÈGLE DE L'ÉCOLE] Le matricule E-001 est déjà utilisé dans l'école.`
- Jade Morel, `E-006`, née le 01/03/2020 → `[DONNÉE INVALIDE] Un élève doit avoir au moins 11 ans (6 an(s)).`
- Jade Morel, `E-006`, née le 01/03/2014, **3e** année, Braise, aucune magie (tape 0) → `[RÈGLE DE L'ÉCOLE] Jade Morel connaît 0 % des sorts et potions de l'école, il en faut au moins 10 %.`
- La même en **1re** année → `Bienvenue à Jade Morel dans la maison Braise ! Matricule : E-006`
- Ilan Roche, `P-006`, né le 12/05/1995, carrière depuis le 01/09/2020, section 5, magies 1, 2, 3, 4 puis 0 → `[RÈGLE DE L'ÉCOLE] Ilan Roche connaît 40 % des sorts et potions de l'école, il en faut au moins 50 %.`
- Le même avec les magies 1 à 5 → `Ilan Roche rejoint l'équipe en Créatures magiques !`

---

## Étape 37 — Encoder une note (choix 9)

**`EncoderNote`** : `===== ENCODER UNE NOTE =====`, demande le matricule de l'enseignant, celui de l'élève, la date, le sujet, **sur combien**, puis la note obtenue.
Appelle `ecole.EncoderNote(...)` et affiche `Note encodée : ` suivi de la note.

✅ **Vérifie :**
- `P-003`, `E-001`, 20/11/2026, `Herbier`, sur 25, note 20 → `Note encodée : 20/11/2026 | Botanique magique | Herbier : 20/25 (16,0/20)`
- `P-001` (le directeur) → `[IMPOSSIBLE] Edmond Valombre ne fait pas passer d'examens : impossible de donner une note.`
- `P-099` → `[RÈGLE DE L'ÉCOLE] Aucune personne avec le matricule P-099 dans l'école.`
- Une note de 25 sur 20 → `[DONNÉE INVALIDE] La note doit être entre 0 et 20.`

---

## Étape 38 — Apprendre et utiliser la magie (choix 10 et 11)

1. **`ApprendreMagie`** : demande un matricule, retrouve la personne (`ecole[matricule]`), choisis une magie (`ChoisirMagie`), la personne l'apprend, puis :
   `Tim Garnier connaît maintenant Lumière (30 % du grimoire).`
2. **`UtiliserPotion`** : choisis une magie, puis :
   - si ce n'est **pas** une `Potion` → `Lévitation n'est pas une potion.` (💡 `is not Potion potion`) ;
   - si elle est **buvable ET jetable** → demande `1. La boire   2. La lancer : ` et affiche le résultat de `Boire()` ou `Lancer()` ;
   - sinon, si elle est seulement buvable → affiche `Boire()` ; seulement jetable → affiche `Lancer()`.

✅ **Vérifie :**
- `E-004` apprend *Lumière* (n°3) → `Tim Garnier connaît maintenant Lumière (30 % du grimoire).`
- `E-001` apprend *Lévitation* (n°1) → `[IMPOSSIBLE] Lina Corbin connaît déjà Lévitation.`
- Utiliser n°6 → `Tu bois Élixir de soin : +4 points de vie !` ; n°8 → `Tu lances Fiole explosive : -6 points de vie pour ta cible !` ;
  n°9 puis 2 → `Tu lances Philtre de sommeil : endormi pendant une heure pour ta cible !` ; n°1 → `Lévitation n'est pas une potion.`

---

## Étape 39 — Le bulletin et le passage (choix 12 et 13)

1. **`AfficherBulletin`** :
   1. demande le matricule, retrouve la personne ; si ce n'est **pas** un élève → `Clémence Ferrand n'est pas un élève : pas de bulletin.`
   2. affiche `===== BULLETIN DE LINA CORBIN =====`, l'élève, et une ligne sur sa magie : `Sorts et potions : 2 (20 % du grimoire, minimum 5 %)` ;
   3. s'il n'a aucune note → `Aucune note pour le moment.` et `return;` ;
   4. sinon : une ligne `------------------------`, toutes ses notes, une ligne, la moyenne de chaque section **où il a des notes** (moyenne plus grande que 0), une ligne, sa moyenne générale.
2. **`PasserAnneeSuivante`** : demande le matricule, appelle `ecole.FairePasserAnneeSuivante(...)` et affiche `Bravo Tim ! Tu passes en 5e année.`

✅ **Vérifie :**
```
===== BULLETIN DE LINA CORBIN =====
[E-001] Lina Corbin, 13 ans - élève de 2e année, maison Braise
Sorts et potions : 2 (20 % du grimoire, minimum 5 %)
------------------------
14/10/2026 | Potions | Philtre de sommeil : 15/20 (15,0/20)
21/10/2026 | Sortilèges | Sort de lévitation : 7/10 (14,0/20)
04/11/2026 | Botanique magique | Rempoter une mandragore : 12/20 (12,0/20)
------------------------
Sortilèges : 14,0/20
Potions : 15,0/20
Botanique magique : 12,0/20
------------------------
Moyenne générale : 13,7/20
```
- Passage de `E-002` (Hugo) → `[RÈGLE DE L'ÉCOLE] Passage refusé pour E-002 : 8,3/20 de moyenne, il faut au moins 10/20.`
- Passage de `E-004` (Tim, 15,5/20 de moyenne mais 20 % du grimoire) → `[RÈGLE DE L'ÉCOLE] Tim Garnier connaît 20 % des sorts et potions de l'école, il en faut au moins 35 %.`
- Tim apprend *Lumière* (si ce n'est pas déjà fait à l'étape 38) puis *Silence* : 40 %. Il réessaie → `Bravo Tim ! Tu passes en 5e année.`
- Passage de `E-001` (Lina, 20 % ≥ 10 %) → `Bravo Lina ! Tu passes en 3e année.`

---

## Étape 40 — Les statistiques (choix 14)

**`AfficherStatistiques`** : la moyenne de chaque section (ou `aucune note`), une ligne, le meilleur élève (ou `aucun élève n'a de note.`), et le professeur le plus expérimenté.

✅ **Vérifie** (avec les données de départ, avant d'avoir encodé d'autres notes) :
```
===== STATISTIQUES =====
Sortilèges : 13,3/20 de moyenne
Potions : 12,0/20 de moyenne
Botanique magique : 15,0/20 de moyenne
Astronomie : 12,5/20 de moyenne
Créatures magiques : aucune note
------------------------
Meilleur élève : Nora Belkacem (17,0/20)
Professeur le plus expérimenté : Edmond Valombre (40 ans)
```

🎉 **Si tout fonctionne : le labo est terminé !**

Fais une dernière passe : essaie de **casser** ton programme (des lettres à la place des nombres, des dates impossibles, des matricules inconnus,
un élève de 3 ans, une note négative, le directeur qui veut noter, un enseignant qui ne connaît rien...). Il ne doit **jamais** planter.

---

## 🚀 Pour aller plus loin

1. **Une 4e sorte de potion.** Un `Baume` se **lance** et fait du **bien** (on soigne un ami de loin) : `IJetable` + `IBienfaisante`. Ajoute-en un au grimoire : ton menu le gère sans rien changer !
2. **Le philtre de rage.** Une potion qui **donne ET retire** (`+3 en force`, `-2 en sagesse`) : elle signe `IBienfaisante` **et** `IMalfaisante`.
3. **Comparer deux notes.** Surcharge `>` et `<` dans `Note` (comparaison des `Sur20`), comme `Demo04`. Affiche la meilleure note de chaque élève.
4. **La coupe des maisons.** Chaque note au-dessus de 15/20 rapporte 10 points à la maison de l'élève. Affiche le classement des maisons.
5. **Les diplômés.** Un élève de 7e année qui réussit quitte les élèves pour une liste `_diplomes`.
6. **Changer de directeur.** Même règle des 10 ans et des 70 %. Que devient l'ancien directeur ?
7. **Une interface sans lien de parenté.** L'école et le professeur ont tous les deux une ancienneté : une interface `IAncien` (`int Anciennete { get; }`) signée par `Ecole` et `Professeur`.

---

## 📎 Annexe — Les données de départ

**L'école :** le nom que **tu** as choisi, fondée en **1312**.

**Le grimoire** (dans cet ordre)

| N° | Classe | Nom | Description | Incantation / recette | Bonus / malus |
|---|---|---|---|---|---|
| 1 | `Sort` | Lévitation | Fait flotter un objet dans les airs | Aerolevis | — |
| 2 | `Sort` | Bouclier | Crée un mur invisible qui arrête les sorts | Protegis Murum | — |
| 3 | `Sort` | Lumière | Allume une petite flamme au bout de la baguette | Luxara | — |
| 4 | `Sort` | Désarmement | Fait sauter la baguette des mains de l'adversaire | Expulsar | — |
| 5 | `Sort` | Silence | Rend muet celui qui parle trop | Tacetis | — |
| 6 | `Elixir` | Élixir de soin | Referme les blessures en un instant | Racine de mandragore, eau de source, plume de phénix | +4 points de vie |
| 7 | `Elixir` | Élixir de vigueur | Donne une force de géant pendant une heure | Sang de troll, miel, poivre rouge | +2 en force |
| 8 | `Fiole` | Fiole explosive | Explose en mille éclats au contact | Poudre de feu, soufre, écaille de dragon | -6 points de vie |
| 9 | `Philtre` | Philtre de sommeil | Endort pendant une heure | Lavande, pavot, larme de lune | endormi pendant une heure |
| 10 | `Philtre` | Philtre de poison | Un poison lent qui affaiblit | Venin de vipère, belladone | -3 points de vie |

**Les sections** (Sortilèges est ajoutée par l'école elle-même avec le directeur, puis les 4 autres dans l'ordre)

| Nom | Description |
|---|---|
| Sortilèges | Lancer, contrer et briser les sorts |
| Potions | Préparer philtres, onguents et élixirs |
| Botanique magique | Cultiver les plantes aux pouvoirs étranges |
| Astronomie | Lire les présages dans les étoiles |
| Créatures magiques | Comprendre et soigner les créatures fantastiques |

**Les maisons**

| Nom | Emblème | Couleur | Animal | Description de l'animal |
|---|---|---|---|---|
| Braise | Une plume de feu sur un bouclier | Rouge | Phénix | l'oiseau de feu qui renaît de ses cendres |
| Sylve | Un chêne aux racines d'argent | Vert | Cerf | le gardien calme et fier des forêts |
| Abysse | Une vague qui brise un rocher | Bleu | Kraken | la pieuvre géante des profondeurs |
| Nocturne | Une lune entourée d'étoiles | Violet | Hibou | l'oiseau de nuit qui garde les secrets |

**Les professeurs** (les numéros de magies renvoient au grimoire)

| Classe | Matricule | Prénom | Nom | Naissance | Début de carrière | Section | Nommé le | Connaît |
|---|---|---|---|---|---|---|---|---|
| `Directeur` | P-001 | Edmond | Valombre | 12/03/1962 | 01/09/1986 | Sortilèges | 01/09/2011 | 1, 2, 3, 4, 5, 6, 9 |
| `Enseignant` | P-002 | Clémence | Ferrand | 21/06/1979 | 01/09/2004 | Potions | — | 6, 7, 8, 9, 10 |
| `Enseignant` | P-003 | Basile | Mousseron | 02/11/1990 | 01/09/2015 | Botanique magique | — | 3, 2, 6, 7, 10 |
| `Enseignant` | P-004 | Selma | Lunel | 30/01/1985 | 01/09/2009 | Astronomie | — | 3, 1, 5, 6, 9 |
| `Enseignant` | P-005 | Victor | Delorme | 08/04/1983 | 01/09/2008 | Sortilèges | — | 1, 2, 3, 4, 5, 8 |

**Les élèves**

| Matricule | Prénom | Nom | Naissance | Année | Maison | Connaît |
|---|---|---|---|---|---|---|
| E-001 | Lina | Corbin | 15/04/2013 | 2 | Braise | 1, 3 |
| E-002 | Hugo | Marchal | 03/09/2012 | 3 | Abysse | 3 |
| E-003 | Nora | Belkacem | 27/02/2014 | 1 | Nocturne | — |
| E-004 | Tim | Garnier | 19/07/2011 | 4 | Sylve | 2, 6 |
| E-005 | Zoé | Lambert | 24/12/2010 | 5 | Braise | 1, 2, 4, 7 |

**Les notes** (c'est l'enseignant de la section qui note : **jamais le directeur**)

| Enseignant | Élève | Date | Sujet | Note |
|---|---|---|---|---|
| P-002 | E-001 | 14/10/2026 | Philtre de sommeil | 15/20 |
| P-005 | E-001 | 21/10/2026 | Sort de lévitation | 7/10 |
| P-003 | E-001 | 04/11/2026 | Rempoter une mandragore | 12/20 |
| P-002 | E-002 | 14/10/2026 | Philtre de sommeil | 8/20 |
| P-005 | E-002 | 21/10/2026 | Sort de lévitation | 4/10 |
| P-004 | E-002 | 18/11/2026 | Carte du ciel | 9/20 |
| P-003 | E-003 | 04/11/2026 | Rempoter une mandragore | 18/20 |
| P-004 | E-003 | 18/11/2026 | Carte du ciel | 16/20 |
| P-002 | E-004 | 12/11/2026 | Élixir de vigueur | 13/20 |
| P-005 | E-004 | 25/11/2026 | Bouclier magique | 45/50 |

Zoé (`E-005`) n'a encore aucune note.
