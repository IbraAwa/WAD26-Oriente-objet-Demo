# Exercice récapitulatif : Heroes Vs Monsters

## ⚠️ Avant de commencer : crée TA propre solution

**Le mieux, c'est de créer une nouvelle solution avec un projet console qui s'appelle `HeroesVsMonster`,
et de NE PAS travailler dans le projet `HeroesVsMonster` qui se trouve dans ce dossier.**

### Pourquoi ?

- **Savoir créer un projet, ça fait partie de l'exercice.** En entreprise ou à l'examen, personne ne te donnera
  un projet tout prêt : tu pars toujours d'une solution vide.
- **Ton code est à toi, pas dans mon dossier.** Ce dossier, c'est le mien : je le mets à jour (nouvelles démos,
  nouveaux exercices). Si tu codes dedans, quand tu récupères ma nouvelle version, tes fichiers peuvent
  entrer en conflit avec les miens, voire être écrasés => tu perds ton travail.
- **Une solution propre = tu vois seulement TES fichiers.** Ici il y a plus de 100 projets (démos, exercices) :
  la compilation est plus lente et c'est facile de lancer le mauvais projet de démarrage.
- **Tu peux le mettre sur ton propre GitHub.** Un vrai projet complet, à toi, que tu peux montrer.

### Créer la solution (Visual Studio)

1. *Fichier* > *Nouveau* > *Projet…*
2. Choisis **Application console** (C#), puis *Suivant*.
3. Nom du projet : **`HeroesVsMonster`**. Emplacement : un dossier à toi, **en dehors** du dossier du cours.
4. Framework : **.NET 10**. Laisse **décochée** la case « Ne pas utiliser d'instructions de niveau supérieur »
   (comme dans les démos : on écrit directement dans `Program.cs`). Puis *Créer*.
5. Double-clic sur le projet pour ouvrir le `.csproj` et remplace `<Nullable>enable</Nullable>`
   par `<Nullable>disable</Nullable>`, comme dans tous les projets du cours
   (sinon tu auras plein d'avertissements jaunes sur tes `string`).

### Tu n'as que .NET 9 (Visual Studio 2022) ?

Si **.NET 10** n'apparaît pas dans la liste du point 4, choisis **.NET 9**, puis :

1. Double-clic sur le projet `HeroesVsMonster` dans l'*Explorateur de solutions* : le fichier `.csproj` s'ouvre.
2. Vérifie que `<TargetFramework>` vaut **`net9.0`** (si tu as `net10.0`, remplace-le par `net9.0`).
3. Ajoute la ligne **`<LangVersion>preview</LangVersion>`** dans le `<PropertyGroup>`.
   Elle active les nouveautés du C# qu'on utilise au cours (comme le mot-clé `field` dans les propriétés),
   qui ne sont pas encore « officielles » en .NET 9.
4. Enregistre (**Ctrl+S**). Visual Studio recharge le projet tout seul.

Ton `.csproj` doit ressembler à ça :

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

> C'est aussi ce qu'il faut faire si tu utilises le projet `HeroesVsMonster` de ce dossier avec .NET 9 :
> il est en `net10.0`, donc sans ces changements il ne compilera pas chez toi.

### Et le projet `HeroesVsMonster` de ce dossier, il sert à quoi ?

Il est là **uniquement pour ceux qui ne savent pas encore créer un projet en C#**, pour qu'ils puissent quand même
commencer à coder. C'est une roue de secours : si tu sais créer ton projet, utilise le tien.

---

Bienvenue dans la forêt de **« Shorewood »**, forêt enchantée du pays de **« Stormwall »**.

Dans cette forêt se livre un combat acharné entre les héros d'une part et les monstres d'autre part.

Notre rôle est de donner vie à cette forêt au travers d'un programme en console qui reprend tous les concepts orientés objet vus au cours.

## Le monde

Décrivons un peu ce monde. Nous retrouvons deux familles de personnages :

- **les héros** : Humain ou Nain ;
- **les monstres** : Loup, Orque ou Dragonnet.

### Caractéristiques

Chaque personnage possède différentes caractéristiques :

- Endurance (**End**)
- Force (**For**)
- Points de vie (**PV**)

La force et l'endurance sont calculées à la création du personnage : pour chacune d'elles, on lance **quatre dés à 6 faces** et on ne garde que **les 3 meilleurs**.

Les points de vie sont égaux à l'endurance, à laquelle on ajoute le modificateur[^1] basé sur l'endurance.

### L'action Frappe

Les personnages ont une action **Frappe**. Lorsqu'un personnage frappe un autre personnage, les dégâts sont déterminés par le jet d'**un dé à 4 faces**, auquel on ajoute le modificateur[^1] basé sur la force. Une fois calculés, les dégâts sont retirés des points de vie de la cible.

### Le butin et le repos

Les héros, en tuant les monstres, vont les dépouiller de leurs richesses (**Or** et/ou **Cuir**)[^2], qu'ils peuvent stocker sans limite.

Après chaque combat, les héros se reposent, restaurent leurs points de vie et affrontent le monstre suivant, jusqu'à leur mort[^3].

## Les héros

| Héros  | Bonus                          |
|--------|--------------------------------|
| Humain | +1 en Force et +1 en Endurance |
| Nain   | +2 en Endurance                |

## Les monstres

| Monstre   | Bonus           | Or  | Cuir (peut être dépecé) |
|-----------|-----------------|-----|-------------------------|
| Loup      | —               | Non | Oui                     |
| Orque     | +1 en Force     | Oui | Non                     |
| Dragonnet | +1 en Endurance | Oui | Oui                     |

## Contraintes

- La **force** et l'**endurance** sont des propriétés en **lecture seule**.
- La propriété **PV** est :
  - *(si les délégués ont été vus)* `private` aussi bien en lecture qu'en écriture ;
  - *(sinon)* en **lecture seule**.
- Les bonus d'endurance et de force donnés par les classes (Humain, Nain, Orque et Dragonnet) **ne doivent pas modifier la caractéristique de base** du personnage.
- La classe **Dé** contient deux propriétés en lecture seule, `Minimum` et `Maximum`, ainsi qu'une méthode `Lance` qui retourne un entier aléatoire[^4].
  En C#, évite les accents dans les noms : appelle ta classe `De`.

## Exercice supplémentaire

Prévoir une **zone de jeu de 15 sur 15** contenant une **dizaine de monstres**, espacés d'au moins **2 cases** (horizontalement et verticalement) les uns des autres.

Pour cela, ajouter aux personnages deux propriétés **X** et **Y** qui déterminent la position de chaque personnage sur le plateau. Leur position est connue dès la création.

- Les monstres sont **cachés** et n'apparaissent qu'une fois le combat commencé.
- Le combat commence **automatiquement** lorsque le héros se place à côté d'un monstre (horizontalement ou verticalement).
- Le héros s'affiche avec un **H**, les monstres avec un **L** pour loup, un **O** pour orque et un **D** pour dragonnet.
- Le jeu s'arrête lorsqu'il n'y a plus de monstres sur la carte ou que le héros meurt.

---

[^1]: Le modificateur ajoute un bonus ou un malus selon la valeur de la caractéristique : si elle est inférieure à 5, on ajoute **-1** ; sinon, si elle est inférieure à 10, on ajoute **0** ; sinon, si elle est inférieure à 15, on ajoute **+1** ; sinon, on ajoute **+2**.

[^2]: L'or et le cuir sont calculés à la création du monstre : l'or avec un **dé à 6 faces**, le cuir avec un **dé à 4 faces**.

[^3]: Un personnage meurt lorsque ses points de vie sont **<= 0**.

[^4]: La classe `Random` devrait vous aider.
