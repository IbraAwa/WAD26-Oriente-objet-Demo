# Le rangement du projet — les questions

> 📁 Les dossiers : `Des`, `Personnages`, `Combats`, `Forets` · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : le rangement est libre

## Sommaire

1. [C'est quoi le rangement en « vertical slice » ?](#q1)
2. [Pourquoi ce corrigé est rangé comme ça ?](#q2)
3. [Quels sont les avantages ?](#q3)
4. [Quels sont les inconvénients ?](#q4)
5. [Est-ce que c'est beaucoup utilisé en entreprise ?](#q5)
6. [Il n'y a pas de dossier `Interfaces` ni `Enums` : on les met où ?](#q6)
7. [Et si on mettait un dossier `Entities` ou `Interfaces` dans chaque dossier métier ?](#q7)
8. [Un fichier utilisé par deux parties du jeu : on le met où ?](#q8)
9. [Le dossier s'appelle `Heros`, la classe aussi : pas de conflit ?](#q9)

---

<a id="q1"></a>
## Q1. C'est quoi le rangement en « vertical slice » ?

On range le code **par fonctionnalité** : chaque dossier porte le nom d'une **partie du jeu**,
et contient **tout** ce qui la concerne : classes, interfaces, enum.

```
HeroesVsMonster.Corrige/
├── Des/                 De
├── Personnages/         Personnage
│   ├── Heros/           Heros, Humain, Nain
│   └── Monstres/        Monstre, Loup, Orque, Dragonnet, IPorteurDOr, IDepecable, Bestiaire
├── Combats/             Combat
├── Forets/              Foret, Direction
└── Program.cs
```

On l'appelle aussi *package by feature*, *feature folders* ou *vertical slice* (une « tranche verticale » : une fonctionnalité de haut en bas).

Le contraire, c'est le rangement **par couche technique** (*package by layer*) :

| | Par couche technique | Par fonctionnalité (ce projet) |
|---|---|---|
| Les dossiers | `Entities`, `Enums`, `Interfaces` | `Des`, `Personnages`, `Combats`, `Forets` |
| La question qu'on se pose | « ce fichier, c'est **quoi** ? » | « ce fichier, il **parle de quoi** ? » |
| Où est `IDepecable` ? | `Interfaces/`, avec toutes les interfaces | `Personnages/Monstres/`, à côté des monstres |
| Où est `Direction` ? | `Enums/`, avec toutes les enum | `Forets/`, à côté de la forêt |

---

<a id="q2"></a>
## Q2. Pourquoi ce corrigé est rangé comme ça ?

Parce que **c'est ma façon préférée de ranger un projet**, et c'est comme ça que je code.

Quand j'ouvre un projet, je veux voir **de quoi il parle**, pas de quoi il est fait.
`Entities`, `Interfaces`, `Enums`, on les retrouve dans **tous** les projets du monde : ça ne m'apprend rien.
`Personnages`, `Combats`, `Forets`, ça me dit tout de suite que c'est un jeu de combat dans une forêt, et où aller pour changer quelque chose.

Le LISEZ-MOI vous laisse **libre** de ranger votre code comme vous voulez : ce rangement-ci n'est pas obligatoire, c'est mon choix.

---

<a id="q3"></a>
## Q3. Quels sont les avantages ?

**✅ Avantages**

- **Tout est au même endroit.** Pour ajouter un *troll*, on ne touche qu'**un seul dossier** : `Personnages/Monstres` (la classe `Troll` et une ligne dans le `Bestiaire`).
- **Le projet raconte le métier.** Les noms des dossiers disent ce que fait le programme (on parle de *screaming architecture* : l'architecture qui « crie » de quoi elle parle).
- **On comprend à quoi sert chaque fichier.** `IDepecable` est à côté des monstres : on voit tout de suite qui la signe.
- **Supprimer une fonctionnalité = supprimer un dossier.** Plus de forêt ? On supprime `Forets/` (et son choix dans le menu).
- **Le travail en équipe est plus simple.** Chacun travaille dans **son** dossier : moins de conflits quand on fusionne le code.
- **Le projet grandit bien.** 200 fichiers dans `Entities`, c'est illisible. 200 fichiers répartis dans 15 dossiers métier, on s'y retrouve.

---

<a id="q4"></a>
## Q4. Quels sont les inconvénients ?

**❌ Inconvénients**

- **Il faut réfléchir à la bonne place.** Un fichier utilisé par deux parties du jeu n'a pas de place évidente ([Q8](#q8)). En rangement technique, la question ne se pose jamais.
- **Les fichiers d'un même genre sont dispersés.** Pour voir **toutes** les interfaces du projet, il faut ouvrir plusieurs dossiers.
  (Astuce : dans Visual Studio, `Ctrl + T` les retrouve toutes.)
- **Ce n'est pas ce que montrent la plupart des tutos.** Les débutants connaissent surtout `Models` / `Controllers` / `Views`.
- **Dans un tout petit projet, la différence se voit à peine.** `Des/` ne contient qu'un seul fichier.
- **Un dossier métier peut devenir gros.** Il faut alors le découper en sous-dossiers : c'est ce qu'on a fait avec `Personnages/Heros` et `Personnages/Monstres`.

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
## Q6. Il n'y a pas de dossier `Interfaces` ni `Enums` : on les met où ?

**À côté de la classe qui les utilise.**

| Fichier | Rangé avec... | Parce que... |
|---|---|---|
| `IPorteurDOr`, `IDepecable` | les monstres (`Personnages/Monstres`) | seuls les monstres les signent |
| `Direction` | la forêt (`Forets`) | c'est la forêt qui déplace le héros |
| `Bestiaire` | les monstres (`Personnages/Monstres`) | il crée des monstres |

On n'a pas besoin d'un dossier pour savoir ce qu'est un fichier : **son nom le dit déjà**.
Une interface commence par `I`, une exception finit par `Exception`.

---

<a id="q7"></a>
## Q7. Et si on mettait un dossier `Entities` ou `Interfaces` dans chaque dossier métier ?

Ça existe, et ce n'est pas faux : `Personnages/Entities`, `Personnages/Interfaces`, `Forets/Enums`...
C'est un **mélange** : d'abord par fonctionnalité, puis par technique (*package by feature, then by layer*).

Je ne le fais pas, pour trois raisons :

1. **Les noms disent déjà le genre** ([Q6](#q6)) : un sous-dossier `Interfaces` pour ranger des fichiers qui commencent déjà par `I`, c'est répéter la même info.
2. **Beaucoup de dossiers pour un seul fichier** : `Forets/Enums` ne contiendrait que `Direction`.
3. **On retombe dans le rangement technique**, juste un étage plus bas. Et on finit vite avec des `Helpers`, `Utils`, `Services` dans chaque dossier.

> 📌 Si votre équipe range comme ça, suivez-la : c'est une façon de faire défendable. Mais le dossier **métier** doit rester le dossier **principal**.

---

<a id="q8"></a>
## Q8. Un fichier utilisé par deux parties du jeu : on le met où ?

On se demande : **de quoi parle-t-il ?**

- `De` est utilisé par les personnages (caractéristiques, frappe, butin) **et** par la forêt (placement des monstres).
  Il ne parle ni de personnages ni de forêt : c'est un objet du jeu à part entière → son propre dossier `Des/`.
- `Bestiaire` est utilisé par `Program.cs` (combats en chaîne) **et** par la forêt.
  Il parle de **monstres** → `Personnages/Monstres/`.

> 📌 Dans un gros projet, ce qui est partagé par **toutes** les fonctionnalités va souvent dans un dossier à part : `Commun` (en anglais `Shared` ou `Common`).

---

<a id="q9"></a>
## Q9. Le dossier s'appelle `Heros`, la classe aussi : pas de conflit ?

Le `namespace` suit le dossier : la classe `Heros` est dans `namespace HeroesVsMonster.Personnages.Heros`.
Il y a donc un **namespace** `Heros` et une **classe** `Heros`.

Normalement, on évite ça en mettant les dossiers au **pluriel** (`Monstres` pour la classe `Monstre`).
Mais « héros » est **invariable** en français : le pluriel s'écrit pareil !

Ici, ça compile, parce qu'aucun fichier du namespace `HeroesVsMonster.Personnages` n'utilise la classe `Heros`.
Si un jour `Personnage.cs` ou `Monstre.cs` écrivait `Heros`, C# chercherait d'abord dans les namespaces voisins, trouverait le **namespace** `Heros`,
et refuserait : **erreur CS0118** (« 'Heros' est un espace de noms mais est utilisé comme un type »).

> 📌 Le jour où ça arrive, deux solutions : renommer le dossier (`Aventuriers`, par exemple), ou écrire le nom complet `Heros.Heros`.
