# LABO — L'école de magie

**Niveau :** Difficile (le cahier des charges, et c'est tout)
**Durée estimée :** 2 journées

## 📖 L'histoire

Une **école de magie** fondée en **1312** veut enfin quitter les parchemins pour un programme console. **C'est toi qui lui donnes son nom.**
(Dans ce document, l'exemple s'appelle *Académie d'Astralys* : chez toi, ce sera le nom que tu as choisi.)

L'école a un **directeur**, des **enseignants** et des **élèves**, répartis dans des **maisons**. Chaque professeur s'occupe d'une **section**.
Les élèves passent des **examens**, notés sur un nombre de points variable. L'école garde un **grimoire** de **sorts** et de **potions** :
certaines potions se boivent, d'autres se lancent, certaines font les deux ; certaines donnent quelque chose, d'autres en retirent.
Chacun connaît une partie du grimoire, et il faut en connaître assez pour entrer dans l'école ou passer dans l'année supérieure.

Le secrétariat veut pouvoir voir l'école, inscrire des élèves, engager des enseignants, encoder des notes, apprendre et utiliser la magie,
imprimer un bulletin, faire passer les élèves dans l'année supérieure et consulter des statistiques.

Personne ne te dit dans quel ordre avancer ni comment découper ton code : **lis tout le cahier des charges avant d'écrire une ligne**,
repère les classes, les capacités, les règles, et l'endroit où chaque règle doit vivre.

## 🛠️ Le projet

Une **nouvelle solution**, en dehors du dossier du cours, avec un projet **Application console** nommé **`MagicUniversities`**
(.NET 10, `<Nullable>disable</Nullable>`). Avec .NET 9 : `net9.0` et `<LangVersion>preview</LangVersion>` dans le `.csproj`.

---

## 1. Le principe à respecter

**Un objet invalide ne doit jamais pouvoir exister.** Chaque classe vérifie elle-même ses données au moment de sa création,
et refuse avec une **exception** tout ce qui ne respecte pas ses règles. Une donnée ne peut être modifiée **que** par la classe qui la possède,
et **seulement** si le métier le prévoit. Chaque règle va dans la classe qui a les informations pour la vérifier.

Les messages d'erreur sont en **français** : ils sont lus par la secrétaire.

---

## 2. Le monde

### Sections et notes
- Une **section** : un nom et une description.
- Une **note** : une section, une date d'examen, un sujet, une valeur, et sur combien elle est notée. On peut la connaître **ramenée sur 20**. Une note ne change jamais.

### La magie
- Une **magie** a un nom et une description. Elle n'existe jamais toute seule : c'est un **sort** ou une **potion**.
- Un **sort** a une incantation.
- Une **potion** a une recette. Il n'existe pas de potion « tout court », il en existe trois sortes :

| Sorte | Se boit | Se lance | Donne quelque chose | Retire quelque chose |
|---|---|---|---|---|
| Élixir | oui | | oui | |
| Fiole | | oui | | oui |
| Philtre | oui | oui | | oui |

  Boire ou lancer une potion produit une phrase : `Tu bois Élixir de soin : +4 points de vie !`, `Tu lances Fiole explosive : -6 points de vie pour ta cible !`,
  `Tu bois Philtre de sommeil... endormi pendant une heure pour toi !`. Une nouvelle sorte de potion (par exemple un *baume* qui se lance et fait du bien)
  doit pouvoir être ajoutée **sans modifier** le reste du programme.

### Les maisons
- Une **maison** a un nom, un emblème, une **couleur** (parmi Rouge, Vert, Bleu, Violet, Jaune, Noir, Blanc) et un **animal** à son effigie.
- Un **animal** a un nom et une description.

### Les personnes
- Une **personne** a un matricule, un nom, un prénom, une date de naissance, un âge, un rôle dans l'école, et les sorts et potions qu'elle connaît.
  Elle peut **apprendre** une magie. Une personne qui n'est ni élève ni professeur n'existe pas.
- Un **élève** est dans une année (de 1 à 7) et une maison. Il reçoit des notes, calcule sa moyenne générale et sa moyenne par section, et peut passer dans l'année supérieure.
- Un **professeur** a une date de début de carrière, des années de professorat et une section. Un professeur est **toujours** l'un des deux suivants :
  - un **enseignant**, qui donne cours et **évalue** les élèves ;
  - le **directeur**, qui a une date de nomination et des années de direction. Le directeur **est** un professeur, mais il **ne fait plus passer d'examens**.

### L'école
Une **école** a un nom, une année de fondation, son ancienneté, un directeur, un grimoire, des maisons, des sections, des professeurs et des élèves.
Elle permet d'ajouter une magie, une maison, une section, d'engager un professeur, d'inscrire un élève, de **retrouver une personne par son matricule** avec la syntaxe `ecole["E-001"]`,
de calculer **le pourcentage du grimoire** que connaît une personne, d'**encoder une note** à partir du matricule d'un enseignant et de celui d'un élève,
de faire passer un élève dans l'année supérieure, de compter les élèves d'une maison, et de donner des statistiques
(le meilleur élève, le professeur le plus expérimenté, la moyenne d'une section).

---

## 3. Les règles métier

| Qui | Règle |
|---|---|
| Tous | Les noms, descriptions, incantations, recettes, emblèmes, bonus et malus sont obligatoires (sans espaces inutiles). Une maison a toujours un animal. |
| Note | La section est obligatoire. L'examen n'est pas dans le futur. Le sujet est obligatoire. On est noté sur un nombre plus grand que 0, et la note est entre 0 et ce nombre. |
| Personne | Le matricule est obligatoire et toujours enregistré en majuscules (`e-001` devient `E-001`). La date de naissance n'est pas dans le futur. |
| Personne | On n'apprend pas deux fois la même magie. |
| Personne | L'âge, les années de professorat, les années de direction et l'ancienneté de l'école sont **calculés**, jamais stockés. Un âge compte les années **complètes**. |
| Élève | Au moins **11 ans**. Une année entre **1 et 7**. Une maison obligatoire, qui ne change jamais. |
| Élève | Une moyenne se calcule sur les notes **ramenées sur 20**. Sans note, la moyenne vaut 0. |
| Élève | On ne passe pas l'année supérieure quand on est en **7e année**, ni avec une moyenne générale **sous 10/20**, ni sans connaître le pourcentage du grimoire exigé pour la **nouvelle** année. |
| Professeur | La section est obligatoire. Le début de carrière n'est pas dans le futur, et le professeur avait au moins **18 ans** ce jour-là. |
| Enseignant | Il ne donne des notes **que dans sa section**. |
| Directeur | Il ne donne **aucune** note. Il faut au moins **10 ans de professorat** au jour de la nomination, qui n'est pas dans le futur. |
| Magie | Pour **entrer** dans l'école (inscription, engagement, et le directeur à l'ouverture), il faut connaître au moins : élève de 1re à 7e année **0 / 5 / 10 / 20 / 35 / 45 / 50 %** du grimoire ; enseignant **50 %** ; directeur **70 %**. Un grimoire vide compte comme connu à 100 %. |
| École | Une école ouvre **toujours** avec son grimoire et son directeur : elle ajoute elle-même les magies reçues, la section du directeur, et l'engage. Le nom est obligatoire ; l'école peut être renommée. La fondation n'est pas dans le futur. |
| École | Pas deux magies, deux maisons ou deux sections du même nom (sans tenir compte des majuscules). |
| École | On n'engage pas un professeur dont la section n'est pas dans l'école ; on n'inscrit pas un élève dont la maison n'est pas dans l'école. |
| École | Un matricule est **unique dans toute l'école**, élèves et professeurs confondus. |
| École | Pour encoder une note, le premier matricule doit être celui de quelqu'un qui **évalue**, le deuxième celui d'un **élève**. Un matricule inconnu est refusé. |

---

## 4. Les contraintes techniques

Ton code doit utiliser **au moins** :

- [ ] des propriétés **sans set** et des propriétés en **`private set`**, chacune choisie pour une bonne raison ;
- [ ] **aucun** `set` public sur une donnée métier ;
- [ ] des **propriétés calculées** ;
- [ ] au moins une propriété dont le `set` vérifie la valeur avec **`field`** ;
- [ ] des **méthodes privées** de vérification (par exemple `InsertNom`), réutilisées plutôt que copiées ;
- [ ] au moins un membre **`protected`**, là où seuls les enfants en ont besoin ;
- [ ] une **`enum`** ;
- [ ] de la **composition** (une classe qui **a** un objet d'une autre classe) **et** de l'**héritage**, chacun au bon endroit ;
- [ ] des classes **abstraites**, dont une qui hérite d'une autre classe abstraite ;
- [ ] des membres **abstraits** que chaque enfant est obligé d'écrire, et au moins une redéfinition **en cascade** (un petit-enfant qui redéfinit à nouveau) ;
- [ ] trois niveaux d'**héritage** avec `: base(...)`, et un `override` qui **réutilise la version du parent** ;
- [ ] une classe **`sealed`** ;
- [ ] des **interfaces** pour chaque **capacité** (se boire, se lancer, donner, retirer, être évalué, évaluer), dont une classe qui en signe **au moins trois** ;
- [ ] au moins une méthode qui reçoit un paramètre **de type interface**, et des tests de capacité avec **`is`** ;
- [ ] le directeur ne doit **pas** pouvoir évaluer : `directeur.Evaluer(...)` ne doit **pas compiler** ;
- [ ] un **indexeur** en lecture seule ;
- [ ] des listes **privées** : l'extérieur peut lire, jamais modifier les vraies listes (y compris la liste reçue à la création de l'école) ;
- [ ] des exceptions de C# **bien choisies** (donnée invalide ≠ action impossible dans l'état actuel) ;
- [ ] une exception personnalisée **mère**, et au moins **cinq** exceptions personnalisées qui en héritent et retiennent des informations utiles ;
- [ ] `ToString()` redéfini là où c'est utile.

---

## 5. L'application console

L'école de l'**annexe** est créée au démarrage (dans une classe à part, qu'on n'instancie jamais). Puis un menu revient tant qu'on ne quitte pas :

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

- Le programme ne plante **jamais** : ni sur une saisie mal tapée, ni sur une règle métier refusée.
- Les exceptions sont attrapées à **un seul endroit**, avec un message qui dit si c'est une **règle de l'école**, une **action impossible** ou une **donnée invalide**.
- Les saisies vérifient seulement le **format**. Les **règles** sont vérifiées par les classes.
- À l'inscription et à l'engagement, on choisit dans le grimoire ce que la personne connaît déjà.
- Utiliser une potion qui se boit **et** se lance demande ce qu'on veut en faire.

### Ce que l'application doit afficher

Les âges et les années sont calculés au **9 décembre 2026**.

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

---

## 6. Ta recette : le programme est fini quand...

- [ ] l'école de l'annexe se crée sans erreur au démarrage, avec **ton** nom ;
- [ ] les affichages ci-dessus sont identiques ;
- [ ] Zoé a 15 ans et pas 16 (son anniversaire, le 24 décembre, n'est pas encore passé) ;
- [ ] un élève né en 2020, un deuxième `E-001`, un élève `P-002` et un élève de 3e année qui ne connaît aucune magie sont refusés ;
- [ ] un enseignant qui aurait commencé sa carrière à 15 ans, ou qui ne connaît que 40 % du grimoire, est refusé ;
- [ ] un directeur avec 6 ans de professorat au jour de sa nomination, ou qui connaît moins de 70 % du grimoire, est refusé ;
- [ ] le directeur (`P-001`) ne peut pas donner de note ;
- [ ] une note de 25/20, une note dans le futur, une note donnée par un élève, à un professeur ou par un matricule inconnu sont refusées ;
- [ ] Hugo (`E-002`, 8,3/20) ne passe pas ; Tim (`E-004`, 15,5/20) ne passe pas avec 20 % du grimoire, mais passe en 5e année après avoir appris deux magies de plus ;
- [ ] on ne peut pas apprendre deux fois la même magie ; utiliser un sort comme une potion affiche un message ;
- [ ] depuis `Program.cs`, il est **impossible** de modifier une note, l'année d'un élève, le nom d'une personne, les magies connues ou les listes de l'école sans passer par les règles ;
- [ ] `new Personne(...)`, `new Professeur(...)`, `new Magie(...)` et `new Potion(...)` ne compilent pas, et aucune classe ne peut hériter du directeur ;
- [ ] tu as coché toutes les cases des contraintes techniques.

---

## 🚀 Pour aller plus loin

- Un **baume** (se lance, fait du bien) et un **philtre de rage** (donne et retire), sans toucher au menu.
- La **coupe des maisons** : des points pour chaque bonne note.
- Les **diplômés**, **renvoyer** un élève, **changer** de directeur.
- Comparer deux notes avec `>` et `<`.
- Une interface signée par deux classes **sans lien de parenté** (l'ancienneté de l'école et celle d'un professeur).

---

## 📎 Annexe — Les données de départ

**L'école :** le nom que **tu** as choisi, fondée en **1312**.

**Le grimoire** (dans cet ordre)

| N° | Sorte | Nom | Description | Incantation / recette | Bonus / malus |
|---|---|---|---|---|---|
| 1 | Sort | Lévitation | Fait flotter un objet dans les airs | Aerolevis | — |
| 2 | Sort | Bouclier | Crée un mur invisible qui arrête les sorts | Protegis Murum | — |
| 3 | Sort | Lumière | Allume une petite flamme au bout de la baguette | Luxara | — |
| 4 | Sort | Désarmement | Fait sauter la baguette des mains de l'adversaire | Expulsar | — |
| 5 | Sort | Silence | Rend muet celui qui parle trop | Tacetis | — |
| 6 | Élixir | Élixir de soin | Referme les blessures en un instant | Racine de mandragore, eau de source, plume de phénix | +4 points de vie |
| 7 | Élixir | Élixir de vigueur | Donne une force de géant pendant une heure | Sang de troll, miel, poivre rouge | +2 en force |
| 8 | Fiole | Fiole explosive | Explose en mille éclats au contact | Poudre de feu, soufre, écaille de dragon | -6 points de vie |
| 9 | Philtre | Philtre de sommeil | Endort pendant une heure | Lavande, pavot, larme de lune | endormi pendant une heure |
| 10 | Philtre | Philtre de poison | Un poison lent qui affaiblit | Venin de vipère, belladone | -3 points de vie |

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

| Rôle | Matricule | Prénom | Nom | Naissance | Début de carrière | Section | Nommé le | Connaît |
|---|---|---|---|---|---|---|---|---|
| Directeur | P-001 | Edmond | Valombre | 12/03/1962 | 01/09/1986 | Sortilèges | 01/09/2011 | 1, 2, 3, 4, 5, 6, 9 |
| Enseignante | P-002 | Clémence | Ferrand | 21/06/1979 | 01/09/2004 | Potions | — | 6, 7, 8, 9, 10 |
| Enseignant | P-003 | Basile | Mousseron | 02/11/1990 | 01/09/2015 | Botanique magique | — | 3, 2, 6, 7, 10 |
| Enseignante | P-004 | Selma | Lunel | 30/01/1985 | 01/09/2009 | Astronomie | — | 3, 1, 5, 6, 9 |
| Enseignant | P-005 | Victor | Delorme | 08/04/1983 | 01/09/2008 | Sortilèges | — | 1, 2, 3, 4, 5, 8 |

**Les élèves**

| Matricule | Prénom | Nom | Naissance | Année | Maison | Connaît |
|---|---|---|---|---|---|---|
| E-001 | Lina | Corbin | 15/04/2013 | 2 | Braise | 1, 3 |
| E-002 | Hugo | Marchal | 03/09/2012 | 3 | Abysse | 3 |
| E-003 | Nora | Belkacem | 27/02/2014 | 1 | Nocturne | — |
| E-004 | Tim | Garnier | 19/07/2011 | 4 | Sylve | 2, 6 |
| E-005 | Zoé | Lambert | 24/12/2010 | 5 | Braise | 1, 2, 4, 7 |

**Les notes**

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
