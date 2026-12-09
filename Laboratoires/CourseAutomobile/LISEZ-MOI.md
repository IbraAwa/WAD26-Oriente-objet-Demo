# Exercice supplémentaire : Course automobile

## ⚠️ Avant de commencer : crée TA propre solution

**Le mieux, c'est de créer une nouvelle solution avec un projet console qui s'appelle `CourseAutomobile`,
et de NE PAS travailler dans le projet `CourseAutomobile` qui se trouve dans ce dossier.**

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
3. Nom du projet : **`CourseAutomobile`**. Emplacement : un dossier à toi, **en dehors** du dossier du cours.
4. Framework : **.NET 10**. Laisse **décochée** la case « Ne pas utiliser d'instructions de niveau supérieur »
   (comme dans les démos : on écrit directement dans `Program.cs`). Puis *Créer*.
5. Double-clic sur le projet pour ouvrir le `.csproj` et remplace `<Nullable>enable</Nullable>`
   par `<Nullable>disable</Nullable>`, comme dans tous les projets du cours
   (sinon tu auras plein d'avertissements jaunes sur tes `string`).

### Tu n'as que .NET 9 (Visual Studio 2022) ?

Si **.NET 10** n'apparaît pas dans la liste du point 4, choisis **.NET 9**, puis :

1. Double-clic sur le projet `CourseAutomobile` dans l'*Explorateur de solutions* : le fichier `.csproj` s'ouvre.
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

> C'est aussi ce qu'il faut faire si tu utilises le projet `CourseAutomobile` de ce dossier avec .NET 9 :
> il est en `net10.0`, donc sans ces changements il ne compilera pas chez toi.

### Et le projet `CourseAutomobile` de ce dossier, il sert à quoi ?

Il est là **uniquement pour ceux qui ne savent pas encore créer un projet en C#**, pour qu'ils puissent quand même
commencer à coder. C'est une roue de secours : si tu sais créer ton projet, utilise le tien.

---

Réalisez une **simulation de course automobile**.

## Énoncé

Plusieurs voitures font une course sur un circuit : elles parcourent un **nombre de tours donné**.

- Le circuit a une **distance par tour**, exprimée en **km**.
- Chaque voiture a une **vitesse minimale** et une **vitesse maximale**. Elles servent à tirer **au hasard**
  la vitesse de la voiture à chaque tour (entre la vitesse minimale et la vitesse maximale).
- Avec la vitesse de la voiture et la distance du circuit, on calcule le **temps** que la voiture a mis
  pour faire son tour.
- La voiture qui a le **temps total le plus bas** (la somme de tous ses temps au tour) gagne la course.

> **Rappel :** temps = distance ÷ vitesse. Avec une distance en **km** et une vitesse en **km/h**,
> le temps est en **heures** (multiplie par 60 pour l'avoir en minutes, par 3600 pour l'avoir en secondes).

## Programme principal

Pour faire cet exercice, ton programme principal devrait ressembler à ceci (à quelques détails près) :

1. Initialiser le nombre de tours et la distance par tour.
2. Créer les voitures.
3. Faire le nombre de tours donné pour toutes les voitures, en affichant le temps au tour de chaque voiture.
4. Trouver la voiture qui a le temps total le plus bas et afficher son **Modèle**, sa **Marque**
   et son **temps total**.
