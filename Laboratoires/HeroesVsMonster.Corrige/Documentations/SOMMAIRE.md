# 📚 Documentations — toutes les questions du corrigé

> Dans le code, chaque **❓** pose une question et dit où trouver la réponse :
>
> ```csharp
> // ❓ Pourquoi Maximum + 1 ? → 📖 Documentations/De.md, Q3
> ```
>
> Une question vous intéresse ? Ouvrez le fichier, cliquez sur la question dans son sommaire.
> Elle ne vous intéresse pas ? Passez votre chemin, le code se lit très bien sans. 😉

## 🗺️ Par où commencer ?

Les 6 questions qui expliquent **toute la logique** du corrigé :

1. [Pourquoi un constructeur `private` et une méthode `Creer()` ?](De.md#q1)
2. [Pourquoi une caractéristique « de base » ET une caractéristique calculée ?](Personnage.md#q3)
3. [`virtual` ou `abstract` : quelle différence ?](Personnage.md#q4)
4. [Comment le héros sait si le monstre a de l'or ou du cuir ?](Heros.md#q3)
5. [Chaque règle dans la classe qui a les informations](Heros.md#q5)
6. [Pourquoi le projet est rangé par métier (*vertical slice*) ?](ORGANISATION.md#q2)

---

## 🗂️ Le rangement du projet

| Fichier | Les questions |
|---|---|
| [ORGANISATION.md](ORGANISATION.md) | [Q1](ORGANISATION.md#q1) C'est quoi le *vertical slice* ? · [Q2](ORGANISATION.md#q2) Pourquoi ce corrigé est rangé comme ça ? · [Q3](ORGANISATION.md#q3) Les avantages ? · [Q4](ORGANISATION.md#q4) Les inconvénients ? · [Q5](ORGANISATION.md#q5) C'est utilisé en entreprise ? · [Q6](ORGANISATION.md#q6) Pas de dossier `Interfaces` : on les met où ? · [Q7](ORGANISATION.md#q7) Et un `Entities` dans chaque dossier métier ? · [Q8](ORGANISATION.md#q8) Un fichier partagé : on le met où ? · [Q9](ORGANISATION.md#q9) Dossier `Heros` et classe `Heros` ? |

## 🎲 Des

| Fichier | Les questions |
|---|---|
| [De.md](De.md) | [Q1](De.md#q1) Constructeur `private` et `Creer()` ? · [Q2](De.md#q2) Pourquoi `Random.Shared` ? · [Q3](De.md#q3) Pourquoi `Maximum + 1` ? |

## 🧙 Personnages

| Fichier | Les questions |
|---|---|
| [Personnage.md](Personnage.md) | [Q1](Personnage.md#q1) Pourquoi abstraite ? · [Q2](Personnage.md#q2) Force et endurance pas en paramètre ? · [Q3](Personnage.md#q3) Base ET calculée ? · [Q4](Personnage.md#q4) `virtual` ou `abstract` ? · [Q5](Personnage.md#q5) `PointsDeVie` en `private set` ? · [Q6](Personnage.md#q6) ⚠️ Le piège du constructeur · [Q7](Personnage.md#q7) `Nom` virtual ? · [Q8](Personnage.md#q8) Les 3 meilleurs dés sur 4 ? · [Q9](Personnage.md#q9) Pourquoi `protected` ? · [Q10](Personnage.md#q10) `private` sur un autre objet ? |
| [Heros.md](Heros.md) | [Q1](Heros.md#q1) Redéfinir `Nom` avec sa propre valeur ? · [Q2](Heros.md#q2) `Or` et `Cuir` en `private set` ? · [Q3](Heros.md#q3) Or ou cuir : comment savoir ? · [Q4](Heros.md#q4) Comment le héros se soigne ? · [Q5](Heros.md#q5) Une case à la fois, mais pas les bords ? |
| [Humain.md](Humain.md) | [Q1](Humain.md#q1) Comment le bonus s'ajoute ? · [Q2](Humain.md#q2) `Creer()` ne vérifie rien ? |
| [Nain.md](Nain.md) | [Q1](Nain.md#q1) Pourquoi pas de `BonusForce` ? |
| [Monstre.md](Monstre.md) | [Q1](Monstre.md#q1) Abstraite, alors qu'elle n'ajoute presque rien ? · [Q2](Monstre.md#q2) Qui vérifie le dépouillement ? · [Q3](Monstre.md#q3) `Apparaitre()` plutôt qu'un `set` ? |
| [IPorteurDOr.md](IPorteurDOr.md) | [Q1](IPorteurDOr.md#q1) Une interface plutôt qu'une propriété dans `Monstre` ? |
| [IDepecable.md](IDepecable.md) | [Q1](IDepecable.md#q1) Pourquoi deux interfaces séparées ? |
| [Loup.md](Loup.md) | [Q1](Loup.md#q1) Le cuir tiré dans le constructeur ? · [Q2](Loup.md#q2) Pas de bonus : on n'écrit rien ? |
| [Orque.md](Orque.md) | [Q1](Orque.md#q1) Le même code que le dragonnet pour l'or ? |
| [Dragonnet.md](Dragonnet.md) | [Q1](Dragonnet.md#q1) Deux interfaces ? |
| [Bestiaire.md](Bestiaire.md) | [Q1](Bestiaire.md#q1) Pourquoi `static`, et pas dans `Monstre` ? · [Q2](Bestiaire.md#q2) Retourner un `Monstre` ? |

## ⚔️ Combats

| Fichier | Les questions |
|---|---|
| [Combat.md](Combat.md) | [Q1](Combat.md#q1) Composition ? · [Q2](Combat.md#q2) Retourner un texte ? · [Q3](Combat.md#q3) Le héros frappe en premier ? · [Q4](Combat.md#q4) Le butin et le repos ici ? |

## 🌲 Forets

| Fichier | Les questions |
|---|---|
| [Foret.md](Foret.md) | [Q1](Foret.md#q1) Pourquoi `const` ? · [Q2](Foret.md#q2) Espacés de 2 cases ? · [Q3](Foret.md#q3) Un maximum d'essais ? · [Q4](Foret.md#q4) `CalculerX()` et `CalculerY()` ? · [Q5](Foret.md#q5) `PeutDeplacerHeros()` ? · [Q6](Foret.md#q6) Retourner un `Combat` ? · [Q7](Foret.md#q7) La forêt ne dessine pas ? |
| [Direction.md](Direction.md) | [Q1](Direction.md#q1) Une `enum` plutôt qu'un `string` ? |

## 🖥️ L'application

| Fichier | Les questions |
|---|---|
| [Program.md](Program.md) | [Q1](Program.md#q1) Un seul `try / catch` ? · [Q2](Program.md#q2) Le type `Heros` ? · [Q3](Program.md#q3) La boucle du combat ici ? · [Q4](Program.md#q4) Le format et les règles ? · [Q5](Program.md#q5) Pourquoi 8, 2, 4, 6 ? |
