# 📚 Documentations — toutes les questions du corrigé

> Dans le code, chaque **❓** pose une question et dit où trouver la réponse :
>
> ```csharp
> // ❓ Pourquoi static ? → 📖 Documentations/Section.md, Q4
> ```
>
> Une question vous intéresse ? Ouvrez le fichier, cliquez sur la question dans son sommaire.
> Elle ne vous intéresse pas ? Passez votre chemin, le code se lit très bien sans. 😉

## 🗺️ Par où commencer ?

Les 5 questions qui expliquent **toute la logique** du corrigé :

1. [Pourquoi un constructeur `private` et une méthode `Creer()` ?](Section.md#q1)
2. [Pourquoi les classes abstraites n'ont pas de `Creer()` ?](Magie.md#q1)
3. [Les 3 façons de protéger une propriété](Ecole.md#q2)
4. [Pourquoi `InsertNom()` retourne quelque chose, alors que dans le cours non ?](Magie.md#q4)
5. [Pourquoi un seul `try / catch` dans tout le programme ?](Program.md#q1)
6. [Pourquoi le projet est rangé par métier (*vertical slice*) ?](ORGANISATION.md#q2)

---

## 🗂️ Le rangement du projet

| Fichier | Les questions |
|---|---|
| [ORGANISATION.md](ORGANISATION.md) | [Q1](ORGANISATION.md#q1) C'est quoi le *vertical slice* ? · [Q2](ORGANISATION.md#q2) Pourquoi ce corrigé est rangé comme ça ? · [Q3](ORGANISATION.md#q3) Les avantages ? · [Q4](ORGANISATION.md#q4) Les inconvénients ? · [Q5](ORGANISATION.md#q5) C'est utilisé en entreprise ? · [Q6](ORGANISATION.md#q6) Pas de dossier `Exceptions` : on les met où ? · [Q7](ORGANISATION.md#q7) Et un `Entities` dans chaque dossier métier ? · [Q8](ORGANISATION.md#q8) Un fichier partagé : on le met où ? · [Q9](ORGANISATION.md#q9) Pourquoi au pluriel ? |

---

## Partie 1 — Les sections et les notes

| Fichier | Les questions |
|---|---|
| [Section.md](Section.md) | [Q1](Section.md#q1) Pourquoi un constructeur `private` et une méthode `Creer()` ? · [Q2](Section.md#q2) Avantages et inconvénients de `Creer()` ? · [Q3](Section.md#q3) Lequel en entreprise ? · [Q4](Section.md#q4) Pourquoi `static` ? · [Q5](Section.md#q5) Pourquoi `override` sur `ToString()` ? |
| [Note.md](Note.md) | [Q1](Note.md#q1) Pourquoi des `ThrowIf` ? · [Q2](Note.md#q2) Avantages et inconvénients des `ThrowIf` ? · [Q3](Note.md#q3) Deux façons de faire : on fait ça en entreprise ? · [Q4](Note.md#q4) Une règle sans `ThrowIf` tout fait ? · [Q5](Note.md#q5) Pourquoi `Sur20` n'a pas de `set` ? · [Q6](Note.md#q6) Une note contient une section : ça s'appelle comment ? · [Q7](Note.md#q7) `ToShortDateString()` et `:N1` ? |

## Partie 2 — La magie

| Fichier | Les questions |
|---|---|
| [Magie.md](Magie.md) | [Q1](Magie.md#q1) Pourquoi pas de `Creer()` ? · [Q2](Magie.md#q2) Pourquoi `protected` et pas `private` ? · [Q3](Magie.md#q3) Pourquoi vérifier dans `Magie` et pas dans `Sort.Creer()` ? · [Q4](Magie.md#q4) Pourquoi `InsertNom()` retourne quelque chose ? · [Q5](Magie.md#q5) Pourquoi `private` ? · [Q6](Magie.md#q6) C'est quoi `Libelle` ? · [Q7](Magie.md#q7) ⚠️ Le piège du constructeur |
| [Sort.md](Sort.md) | [Q1](Sort.md#q1) Pourquoi un `Creer()` alors que `Magie` n'en a pas ? · [Q2](Sort.md#q2) Pourquoi `Creer()` ne vérifie pas le nom ? · [Q3](Sort.md#q3) Que fait `: base(...)` ? · [Q4](Sort.md#q4) Pourquoi `Libelle => "le sort"` ? · [Q5](Sort.md#q5) `base.ToString()` et `\"` ? |
| [Potion.md](Potion.md) | [Q1](Potion.md#q1) Abstraite, enfant d'une abstraite ? · [Q2](Potion.md#q2) Pourquoi pas de `Creer()` ? · [Q3](Potion.md#q3) Pourquoi pas de `Libelle` ? · [Q4](Potion.md#q4) Pourquoi `InsertRecette()` retourne la recette ? |
| [Elixir.md](Elixir.md) | [Q1](Elixir.md#q1) Le parent d'abord, puis les interfaces ? · [Q2](Elixir.md#q2) Pourquoi `public` alors que l'interface n'en a pas ? · [Q3](Elixir.md#q3) C'est quoi `NotImplementedException` ? · [Q4](Elixir.md#q4) Pourquoi pas `Libelle` dans `Creer()` ? |
| [Fiole.md](Fiole.md) | [Q1](Fiole.md#q1) Elle ressemble à `Elixir` : on ne pourrait pas mettre le code en commun ? |
| [Philtre.md](Philtre.md) | [Q1](Philtre.md#q1) Une classe peut signer 3 interfaces ? · [Q2](Philtre.md#q2) Un seul `Malus` pour boire et lancer ? |
| [IBuvable.md](IBuvable.md) | [Q1](IBuvable.md#q1) Pourquoi une interface et pas une classe ? · [Q2](IBuvable.md#q2) Le `I` et le *-able* ? · [Q3](IBuvable.md#q3) Pas de `public`, pas de code ? · [Q4](IBuvable.md#q4) Pourquoi retourner un `string` ? · [Q5](IBuvable.md#q5) Visual Studio a écrit `class` ? |
| [IJetable.md](IJetable.md) | [Q1](IJetable.md#q1) Pourquoi `IBuvable` et `IJetable` sont séparées ? |
| [IBienfaisante.md](IBienfaisante.md) | [Q1](IBienfaisante.md#q1) Une propriété dans une interface ? · [Q2](IBienfaisante.md#q2) `{ get; }` comme dans une classe ? |
| [IMalfaisante.md](IMalfaisante.md) | [Q1](IMalfaisante.md#q1) Pourquoi la fiole et le philtre signent le même contrat ? |

## Partie 3 — Les maisons

| Fichier | Les questions |
|---|---|
| [Animal.md](Animal.md) | [Q1](Animal.md#q1) Pourquoi `Animal` n'est pas abstraite ? |
| [Couleur.md](Couleur.md) | [Q1](Couleur.md#q1) C'est quoi une `enum` ? · [Q2](Couleur.md#q2) Comment en créer une ? · [Q3](Couleur.md#q3) Qu'est-ce qui s'affiche ? |
| [Maison.md](Maison.md) | [Q1](Maison.md#q1) Héritage ou composition ? · [Q2](Maison.md#q2) Une `enum` peut contenir une valeur qui n'existe pas ? · [Q3](Maison.md#q3) Pourquoi pas `ThrowIfNull` ? |

## Partie 4 — Les personnes

| Fichier | Les questions |
|---|---|
| [Personne.md](Personne.md) | [Q1](Personne.md#q1) Pourquoi abstraite ? · [Q2](Personne.md#q2) `Matricule` par un `return`, `Nom` par un `private set` ? · [Q3](Personne.md#q3) Pourquoi le matricule en majuscules ? · [Q4](Personne.md#q4) Pourquoi la liste est `private` et `ToArray()` ? · [Q5](Personne.md#q5) Pourquoi l'âge n'est pas stocké ? · [Q6](Personne.md#q6) Pourquoi `CalculerAnneesEntre()` est `protected` ? · [Q7](Personne.md#q7) `Role` et `PourcentageMagieMinimum` en `abstract` ? · [Q8](Personne.md#q8) `InvalidOperationException` ou `ArgumentException` ? |
| [Eleve.md](Eleve.md) | [Q1](Eleve.md#q1) L'âge vérifié dans le constructeur et pas dans `Creer()` ? · [Q2](Eleve.md#q2) `Annee` en `private set`, `Maison` sans set ? · [Q3](Eleve.md#q3) Pourquoi `InsertAnnee()` ne retourne rien ? · [Q4](Eleve.md#q4) Pourquoi `private static` ? · [Q5](Eleve.md#q5) Pourquoi les `Sur20` ? · [Q6](Eleve.md#q6) Pourquoi l'élève reçoit son pourcentage ? · [Q7](Eleve.md#q7) Pourquoi trois exceptions différentes ? |
| [IEvaluable.md](IEvaluable.md) | [Q1](IEvaluable.md#q1) Deux `CalculerMoyenne()` avec le même nom ? · [Q2](IEvaluable.md#q2) Pourquoi `Eleve` signe, et pas `Personne` ? |
| [Professeur.md](Professeur.md) | [Q1](Professeur.md#q1) Pourquoi abstraite ? · [Q2](Professeur.md#q2) Pourquoi pas `IExaminateur` ? · [Q3](Professeur.md#q3) La règle des 18 ans ? · [Q4](Professeur.md#q4) Pourquoi `Role` est redéfini ici ? |
| [IExaminateur.md](IExaminateur.md) | [Q1](IExaminateur.md#q1) Pourquoi une propriété `Section` ? · [Q2](IExaminateur.md#q2) Pourquoi un paramètre `IEvaluable` ? |
| [Enseignant.md](Enseignant.md) | [Q1](Enseignant.md#q1) `Creer()` ne vérifie rien : à quoi il sert ? · [Q2](Enseignant.md#q2) `Section` remplit le contrat toute seule ? · [Q3](Enseignant.md#q3) Pourquoi la section de l'enseignant ? |
| [Directeur.md](Directeur.md) | [Q1](Directeur.md#q1) Pourquoi pas enfant d'`Enseignant` ? · [Q2](Directeur.md#q2) Pourquoi `sealed` ? · [Q3](Directeur.md#q3) Les 10 ans dans le constructeur ? · [Q4](Directeur.md#q4) Pourquoi `base.Role` ? · [Q5](Directeur.md#q5) 70 alors que `Professeur` dit 50 ? |

## Les exceptions

| Fichier | Les questions |
|---|---|
| [EcoleException.md](EcoleException.md) | [Q1](EcoleException.md#q1) Pourquoi nos propres exceptions ? · [Q2](EcoleException.md#q2) À quoi sert une exception « maman » ? · [Q3](EcoleException.md#q3) Pourquoi pas de `Creer()` ? |
| [PassageRefuseException.md](PassageRefuseException.md) | [Q1](PassageRefuseException.md#q1) Pourquoi des propriétés ? · [Q2](PassageRefuseException.md#q2) Pourquoi le message dans `: base(...)` ? |
| [ConnaissancesInsuffisantesException.md](ConnaissancesInsuffisantesException.md) | [Q1](ConnaissancesInsuffisantesException.md#q1) Pourquoi la personne entière ? · [Q2](ConnaissancesInsuffisantesException.md#q2) C'est quoi `:N0` ? |
| [ExperienceInsuffisanteException.md](ExperienceInsuffisanteException.md) | [Q1](ExperienceInsuffisanteException.md#q1) Pourquoi pas une `ArgumentException` ? |
| [MatriculeDejaUtiliseException.md](MatriculeDejaUtiliseException.md) | [Q1](MatriculeDejaUtiliseException.md#q1) Pourquoi c'est l'école qui la lance ? |
| [PersonneIntrouvableException.md](PersonneIntrouvableException.md) | [Q1](PersonneIntrouvableException.md#q1) Pourquoi pas retourner `null` ? |

## Partie 5 — L'école

| Fichier | Les questions |
|---|---|
| [Ecole.md](Ecole.md) | [Q1](Ecole.md#q1) Pourquoi les listes sont `private` ? · [Q2](Ecole.md#q2) La vérification dans le `set` avec `field` (et les 3 façons) · [Q3](Ecole.md#q3) Le constructeur peut encore lancer des exceptions ? · [Q4](Ecole.md#q4) Pourquoi recopier le grimoire ? · [Q5](Ecole.md#q5) Pourquoi l'école vérifie le matricule et la magie ? · [Q6](Ecole.md#q6) `100.0` et pas `100` ? · [Q7](Ecole.md#q7) C'est quoi l'indexeur ? · [Q8](Ecole.md#q8) `is not` avec une variable ? |

## Partie 6 — L'application

| Fichier | Les questions |
|---|---|
| [Donnees.md](Donnees.md) | [Q1](Donnees.md#q1) Pourquoi une classe `static` ? · [Q2](Donnees.md#q2) C'est quoi `params` ? · [Q3](Donnees.md#q3) Pourquoi l'ordre compte ? · [Q4](Donnees.md#q4) Ça plante au lancement ? |
| [Program.md](Program.md) | [Q1](Program.md#q1) Un seul `try / catch` ? · [Q2](Program.md#q2) L'ordre des `catch` ? · [Q3](Program.md#q3) Pas de `try / catch` dans `InscrireEleve()` ? · [Q4](Program.md#q4) Le format et les règles ? · [Q5](Program.md#q5) Pourquoi `static` et tout en bas ? · [Q6](Program.md#q6) `Connait()` avant `Apprendre()` ? · [Q7](Program.md#q7) `is ... && is ...` ? · [Q8](Program.md#q8) Pourquoi `i + 1` ? |
