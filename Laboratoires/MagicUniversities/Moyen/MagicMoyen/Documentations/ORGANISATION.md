# Le rangement du projet — les questions

> 📁 Les dossiers : `Sections`, `Magies`, `Maisons`, `Personnes`, `Ecoles` · 📘 LISEZ-MOI : étape 0

## Sommaire

1. [C'est quoi le rangement en « vertical slice » ?](#q1)
2. [Pourquoi ce corrigé est rangé comme ça ?](#q2)
3. [Quels sont les avantages ?](#q3)
4. [Quels sont les inconvénients ?](#q4)
5. [Est-ce que c'est beaucoup utilisé en entreprise ?](#q5)
6. [Il n'y a pas de dossier `Exceptions` ni `Interfaces` : on les met où ?](#q6)
7. [Et si on mettait un dossier `Entities` ou `Exceptions` dans chaque dossier métier ?](#q7)
8. [Un fichier utilisé par deux parties de l'école : on le met où ?](#q8)
9. [Pourquoi les dossiers sont au pluriel (`Ecoles` et pas `Ecole`) ?](#q9)

---

<a id="q1"></a>
## Q1. C'est quoi le rangement en « vertical slice » ?

On range le code **par fonctionnalité** : chaque dossier porte le nom d'une **partie du métier** (ici, une partie de l'école),
et contient **tout** ce qui la concerne : classes, interfaces, enum, exceptions.

```
MagicMoyen/
├── Sections/          Section, Note
├── Magies/            Magie, Sort
│   └── Potions/       Potion, Elixir, Fiole, Philtre, IBuvable, IJetable, IBienfaisante, IMalfaisante
├── Maisons/           Animal, Couleur, Maison
├── Personnes/         Personne, ConnaissancesInsuffisantesException
│   ├── Eleves/        Eleve, IEvaluable, PassageRefuseException
│   └── Professeurs/   Professeur, Enseignant, Directeur, IExaminateur, ExperienceInsuffisanteException
├── Ecoles/            Ecole, EcoleException, MatriculeDejaUtiliseException, PersonneIntrouvableException
├── Donnees.cs
└── Program.cs
```

On l'appelle aussi *package by feature*, *feature folders* ou *vertical slice* (une « tranche verticale » : une fonctionnalité de haut en bas).

Le contraire, c'est le rangement **par couche technique** (*package by layer*) du niveau Facile :

| | Par couche technique (Facile) | Par fonctionnalité (ce projet) |
|---|---|---|
| Les dossiers | `Entities`, `Enums`, `Interfaces`, `Exceptions` | `Sections`, `Magies`, `Maisons`, `Personnes`, `Ecoles` |
| La question qu'on se pose | « ce fichier, c'est **quoi** ? » | « ce fichier, il **parle de quoi** ? » |
| Où est `IBuvable` ? | `Interfaces/`, avec toutes les interfaces | `Magies/Potions/`, à côté des potions |
| Où est `PassageRefuseException` ? | `Exceptions/`, avec toutes les exceptions | `Personnes/Eleves/`, à côté de l'élève |

---

<a id="q2"></a>
## Q2. Pourquoi ce corrigé est rangé comme ça ?

Parce que **c'est ma façon préférée de ranger un projet**, et c'est comme ça que je code.

Quand j'ouvre un projet, je veux voir **de quoi il parle**, pas de quoi il est fait.
`Entities`, `Interfaces`, `Exceptions`, on les retrouve dans **tous** les projets du monde : ça ne m'apprend rien.
`Magies`, `Maisons`, `Personnes`, ça me dit tout de suite que c'est une école de magie, et où aller pour changer quelque chose.

⚠️ Le LISEZ-MOI vous demande de ranger dans `Models`, `Interfaces` et `Exceptions` : c'est **voulu**, vous apprenez d'abord le rangement technique.
Le corrigé vous montre **l'autre façon**, pour que vous puissiez comparer : les deux sont justes.

---

<a id="q3"></a>
## Q3. Quels sont les avantages ?

**✅ Avantages**

- **Tout est au même endroit.** Pour ajouter un *baume*, on ne touche qu'**un seul dossier** : `Magies/Potions`. En rangement technique, il faudrait passer par `Entities` **et** `Interfaces`.
- **Le projet raconte le métier.** Les noms des dossiers disent ce que fait le programme (on parle de *screaming architecture* : l'architecture qui « crie » de quoi elle parle).
- **On comprend à quoi sert chaque fichier.** `IEvaluable` est à côté de `Eleve` : on voit tout de suite qui la signe. `PassageRefuseException` est à côté de `Eleve` : on voit tout de suite qui la lance.
- **Supprimer une fonctionnalité = supprimer un dossier.** Rien ne reste oublié ailleurs.
- **Le travail en équipe est plus simple.** Chacun travaille dans **son** dossier : moins de conflits quand on fusionne le code.
- **Le projet grandit bien.** 200 fichiers dans `Entities`, c'est illisible. 200 fichiers répartis dans 15 dossiers métier, on s'y retrouve.

---

<a id="q4"></a>
## Q4. Quels sont les inconvénients ?

**❌ Inconvénients**

- **Il faut réfléchir à la bonne place.** Un fichier utilisé par deux parties de l'école n'a pas de place évidente ([Q8](#q8)). En rangement technique, la question ne se pose jamais : une exception va dans `Exceptions`, point.
- **Les fichiers d'un même genre sont dispersés.** Pour voir **toutes** les exceptions du projet, il faut ouvrir plusieurs dossiers.
  (Astuce : dans Visual Studio, `Ctrl + T` puis `Exception` les retrouve toutes.)
- **Ce n'est pas ce que montrent la plupart des tutos.** Les débutants connaissent surtout `Models` / `Controllers` / `Views`.
- **Dans un tout petit projet, la différence se voit à peine.** Avec 5 fichiers, n'importe quel rangement fonctionne.
- **Un dossier métier peut devenir gros.** Il faut alors le découper en sous-dossiers : c'est ce qu'on a fait avec `Personnes/Eleves` et `Personnes/Professeurs`.

---

<a id="q5"></a>
## Q5. Est-ce que c'est beaucoup utilisé en entreprise ?

**Oui, et de plus en plus.** Mais vous croiserez **les deux**.

- Le rangement **technique** reste très courant : dans les tutos, les petits projets, et beaucoup de projets plus anciens. C'est souvent ce que les modèles de projet de Visual Studio montrent en premier (`Models`, `Controllers`, `Views` en ASP.NET MVC).
- Le rangement **par fonctionnalité** est de plus en plus choisi pour les projets qui grossissent :
  - en .NET, l'architecture *Vertical Slice* (popularisée par Jimmy Bogard, l'auteur des bibliothèques MediatR et AutoMapper) et les *feature folders* en ASP.NET Core ;
  - en front-end, le guide de style officiel d'Angular conseille de ranger les dossiers par fonctionnalité.
- Souvent, les deux sont **combinés** : de gros projets techniques séparés (par exemple `Domain`, `Infrastructure`), puis un rangement par fonctionnalité à l'intérieur.

> 📌 Arrivés en entreprise, vous suivrez le rangement **de l'équipe**. L'important, c'est de savoir lire les deux et de comprendre pourquoi on choisit l'un ou l'autre.

---

<a id="q6"></a>
## Q6. Il n'y a pas de dossier `Exceptions` ni `Interfaces` : on les met où ?

**À côté de la classe qui les utilise.**

| Fichier | Rangé avec... | Parce que... |
|---|---|---|
| `IBuvable`, `IJetable`, `IBienfaisante`, `IMalfaisante` | les potions (`Magies/Potions`) | seules les potions les signent |
| `IEvaluable`, `PassageRefuseException` | l'élève (`Personnes/Eleves`) | l'élève signe l'une et lance l'autre |
| `IExaminateur`, `ExperienceInsuffisanteException` | les professeurs (`Personnes/Professeurs`) | l'enseignant signe l'une, le directeur lance l'autre |
| `MatriculeDejaUtiliseException`, `PersonneIntrouvableException` | l'école (`Ecoles`) | c'est l'école qui les lance |

On n'a pas besoin d'un dossier pour savoir ce qu'est un fichier : **son nom le dit déjà**.
Une interface commence par `I`, une exception finit par `Exception`.

---

<a id="q7"></a>
## Q7. Et si on mettait un dossier `Entities` ou `Exceptions` dans chaque dossier métier ?

Ça existe, et ce n'est pas faux : `Magies/Entities`, `Magies/Interfaces`, `Personnes/Exceptions`...
C'est un **mélange** : d'abord par fonctionnalité, puis par technique (*package by feature, then by layer*).

Je ne le fais pas, pour trois raisons :

1. **Les noms disent déjà le genre** ([Q6](#q6)) : un sous-dossier `Exceptions` pour ranger des fichiers qui finissent déjà par `Exception`, c'est répéter la même info.
2. **Beaucoup de dossiers pour un seul fichier** : `Maisons/Enums` ne contiendrait que `Couleur`.
3. **On retombe dans le rangement technique**, juste un étage plus bas. Et on finit vite avec des `Helpers`, `Utils`, `Services` dans chaque dossier.

> 📌 Si votre équipe range comme ça, suivez-la : c'est une façon de faire défendable. Mais le dossier **métier** doit rester le dossier **principal**.

---

<a id="q8"></a>
## Q8. Un fichier utilisé par deux parties de l'école : on le met où ?

On se demande : **de quoi parle-t-il ?**

- `ConnaissancesInsuffisantesException` est lancée par l'**élève** (passage d'année) **et** par l'**école** (inscription, engagement).
  Elle parle des **connaissances d'une personne** → `Personnes/`, au-dessus de `Eleves` et `Professeurs`, car elle concerne les deux.
- `EcoleException`, la mère de toutes nos exceptions, est utilisée **partout**.
  Elle représente « une règle de l'école dit non » → `Ecoles/`.

> 📌 Dans un gros projet, ce qui est partagé par **toutes** les fonctionnalités va souvent dans un dossier à part : `Commun` (en anglais `Shared` ou `Common`).
> Ici, avec une seule exception partagée, ce n'était pas la peine.

---

<a id="q9"></a>
## Q9. Pourquoi les dossiers sont au pluriel (`Ecoles` et pas `Ecole`) ?

Le `namespace` suit le dossier. Avec un dossier `Ecole`, on aurait `namespace MagicMoyen.Ecole` **et** une classe `Ecole` dedans.

C# ne sait plus si `Ecole` est le namespace ou la classe → **erreur CS0118** (« 'Ecole' est un espace de noms mais est utilisé comme un type »).

Au pluriel, plus de confusion : `MagicMoyen.Ecoles.Ecole`.
