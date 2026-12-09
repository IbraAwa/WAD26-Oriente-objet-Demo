# LABO — L'école de magie

**Niveau :** Moyen (consigne par consigne, mais c'est à toi de choisir **comment** faire)
**Durée estimée :** 2 journées

## 📖 L'histoire

Une **école de magie** fondée en **1312** veut enfin quitter les parchemins pour un programme console. **C'est toi qui lui donnes son nom !**
(Dans ce document, l'exemple s'appelle *Académie d'Astralys* : chez toi, ce sera le nom que tu as choisi.)

L'école a un **directeur**, des **enseignants** et des **élèves**, répartis dans des **maisons** qui ont chacune un emblème, une couleur et un animal.
Chaque professeur s'occupe d'une **section** (Potions, Sortilèges...). Les élèves passent des **examens** : chaque **note** est liée à une section,
a un sujet, une date, et elle est notée **sur** un certain nombre de points (sur 10, sur 20, sur 50...).

L'école garde un **grimoire** : tous les **sorts** et toutes les **potions** qu'on y enseigne. Certaines potions se **boivent**, d'autres se **lancent**,
certaines font les deux ; certaines **donnent** quelque chose, d'autres en **retirent**. Chaque personne connaît une partie du grimoire, et il faut en connaître **assez** :

| Qui | Doit connaître au moins... du grimoire |
|---|---|
| Élève de 1re / 2e / 3e / 4e / 5e / 6e / 7e année | 0 % / 5 % / 10 % / 20 % / 35 % / 45 % / 50 % |
| Enseignant | 50 % |
| Directeur | 70 % |

Pour passer dans l'année supérieure, un élève doit avoir au moins **10/20** de moyenne **et** connaître assez du grimoire pour sa **nouvelle** année.

🎯 La grande idée de ce labo : **chaque classe protège ses propres données**. Un objet invalide ne doit **jamais** pouvoir exister,
et une donnée ne doit **jamais** pouvoir être modifiée par quelqu'un qui n'en a pas le droit.

## 📏 Comment lire les consignes

Dans le niveau Facile, on te disait quel mot-clé utiliser. Ici, on te dit **ce que la classe doit garantir** : à toi de trouver l'outil.

| Quand la consigne dit... | ... pose-toi la question |
|---|---|
| « ne change **jamais** après la création » | qui a le droit d'écrire dans cette propriété, et **où** ? |
| « change, mais **seulement** par la classe elle-même » | comment lire de partout, mais écrire seulement de l'intérieur ? |
| « est **calculé(e)** » | faut-il vraiment stocker cette valeur ? |
| « n'existe jamais toute seule » | peut-on faire `new` sur cette classe ? |
| « chaque enfant est **obligé** de l'écrire » | qu'est-ce qui force un enfant à écrire un membre ? |
| « **sait** faire quelque chose » / « **peut** être... » | est-ce une « sorte de » (héritage) ou une **capacité** (contrat) ? |
| « **a** un ... » | héritage ou composition ? |
| « est refusé » | quelle exception ? Une de C# ou une des nôtres ? |
| « l'extérieur peut **lire**, mais pas **modifier** » | que renvoyer pour que l'extérieur ne touche pas la vraie liste ? |
| « seuls les enfants en ont besoin » | quelle visibilité ? |

**Les messages d'erreur sont libres**, mais **clairs et en français** : ils seront lus par la secrétaire.

- Fais les étapes **dans l'ordre**. Chaque étape se termine par **« ✅ Vérifie »**.
- **Une classe = un fichier.** Range-les dans 3 dossiers : `Models`, `Interfaces` et `Exceptions`.
- Les âges et les années des exemples sont calculés au **9 décembre 2026**.
- Respecte les **noms** donnés (classes, propriétés, méthodes) : l'application de la partie 6 en a besoin.

| Partie | Contenu | Temps indicatif |
|---|---|---|
| 1 | Les sections et les notes | 45 min |
| 2 | La magie : sorts et potions | 1 h 15 |
| 3 | Les maisons | 30 min |
| 4 | Les personnes | 3 h 30 |
| 5 | L'école | 2 h 30 |
| 6 | L'application console | 3 h 30 |

---

## Étape 0 — Créer ta solution

Crée une **nouvelle solution** en dehors du dossier du cours, avec un projet **Application console** nommé **`MagicUniversities`**
(.NET 10, sans cocher « Ne pas utiliser d'instructions de niveau supérieur »). Dans le `.csproj`, mets `<Nullable>disable</Nullable>`.
Crée les dossiers `Models`, `Interfaces` et `Exceptions`.

**Tu n'as que .NET 9 ?** Choisis .NET 9, puis dans le `.csproj` : `<TargetFramework>net9.0</TargetFramework>`
et ajoute `<LangVersion>preview</LangVersion>` (sinon le mot-clé `field` ne compile pas).

---

# PARTIE 1 — Les sections et les notes

## Étape 1 — `Section`

Une section a un **`Nom`** et une **`Description`**, obligatoires, qui ne changent **jamais**. Les espaces inutiles sont retirés.
Affichage : `Potions : Préparer philtres, onguents et élixirs`

✅ **Vérifie :** une section sans nom est refusée. Une méthode qui modifierait le `Nom` ne compile pas.

---

## Étape 2 — `Note`

Une note a une **`Section`**, une **`DateExamen`**, un **`Sujet`**, une **`Valeur`** et un **`Sur`** (`double`). **Rien** ne change après la création.
- La section est obligatoire, la date pas dans le futur, le sujet obligatoire, `Sur` plus grand que 0, `Valeur` entre 0 et `Sur`.
- **`Sur20`** est calculé (7/10 → 14).
- Affichage : `14/10/2026 | Potions | Philtre de sommeil : 15/20 (15,0/20)`

✅ **Vérifie :** 7/10 a un `Sur20` de 14. 25/20, un sujet vide, `Sur` = 0 et une date dans le futur sont refusés, chacun avec son message.

🏁 **Fin de la partie 1.** Garde les sections *Potions* et *Sortilèges*.

---

# PARTIE 2 — La magie

## Étape 3 — `Magie`, `Sort` et `Potion`

- Une **`Magie`** a un **`Nom`** et une **`Description`** (obligatoires, ne changent jamais). Une magie **n'existe jamais toute seule** : c'est un sort ou une potion.
- Un **`Sort`** est une magie avec une **`Incantation`** (obligatoire).
- Une **`Potion`** est une magie avec une **`Recette`** (obligatoire). Une potion **n'existe jamais toute seule** non plus : c'est un élixir, une fiole ou un philtre (étape 5).
- L'affichage de chaque enfant **réutilise** celui de `Magie` :
  ```
  [Sort] Lévitation : Fait flotter un objet dans les airs - incantation : "Aerolevis"
  [Potion] Élixir de soin : Referme les blessures en un instant - recette : Racine de mandragore, eau de source, plume de phénix
  ```

✅ **Vérifie :** `new Magie(...)` et `new Potion(...)` ne compilent pas. Un sort sans incantation est refusé.

---

## Étape 4 — Ce que les potions savent faire

Comme dans *Minecraft*, une potion peut avoir une ou plusieurs de ces **capacités** :

| Capacité | Nom | Ce qu'il faut |
|---|---|---|
| se boire | `IBuvable` | `Boire()` retourne une phrase |
| se lancer | `IJetable` | `Lancer()` retourne une phrase |
| donner quelque chose | `IBienfaisante` | un `Bonus` (texte, ex : `+4 points de vie`) |
| retirer quelque chose | `IMalfaisante` | un `Malus` (texte, ex : `-6 points de vie`) |

✅ **Vérifie :** le programme compile.

---

## Étape 5 — `Elixir`, `Fiole` et `Philtre`

| Classe | Ce qu'elle est | Phrases |
|---|---|---|
| `Elixir` | une potion qui se boit et donne quelque chose | `Tu bois Élixir de soin : +4 points de vie !` |
| `Fiole` | une potion qui se lance et retire quelque chose | `Tu lances Fiole explosive : -6 points de vie pour ta cible !` |
| `Philtre` | une potion qui se boit **ou** se lance, et retire quelque chose | `Tu bois Philtre de sommeil... endormi pendant une heure pour toi !` et `Tu lances Philtre de sommeil : endormi pendant une heure pour ta cible !` |

Le bonus / malus est obligatoire et ne change jamais.

✅ **Vérifie :** range un sort, un élixir, une fiole et un philtre (voir les 4 premières lignes du grimoire de l'annexe : n° 1, 6, 8, 9) dans **une seule liste**.
Parcours-la : affiche chaque magie, puis, **seulement** si elle se boit, le résultat de `Boire()`, et **seulement** si elle se lance, le résultat de `Lancer()`.
Le sort n'affiche rien de plus, le philtre affiche 2 phrases.

🏁 **Fin de la partie 2.** Garde ta liste de 4 magies.

---

# PARTIE 3 — Les maisons

## Étape 6 — `Animal`, `Couleur` et `Maison`

- Un **`Animal`** a un **`Nom`** et une **`Description`** (obligatoires). Affichage : `Phénix, l'oiseau de feu qui renaît de ses cendres`.
  On crée vraiment des animaux (`Phénix`, `Cerf`...) : à toi de juger si cette classe doit être abstraite, et de savoir le justifier.
- Une **`Couleur`** est une valeur parmi une liste fixe : `Rouge`, `Vert`, `Bleu`, `Violet`, `Jaune`, `Noir`, `Blanc`.
- Une **`Maison`** a un **`Nom`**, un **`Embleme`** (texte), une **`Couleur`** et **a un** **`Animal`** à son effigie. Rien ne change après la création ; nom, emblème et animal sont obligatoires.
  Affichage : `Braise (Rouge) - emblème : Une plume de feu sur un bouclier - animal : Phénix, l'oiseau de feu qui renaît de ses cendres`

✅ **Vérifie :** la maison *Braise* s'affiche comme ci-dessus. Une maison sans animal est refusée.

🏁 **Fin de la partie 3.** Garde la maison *Braise*.

---

# PARTIE 4 — Les personnes

## Étape 7 — `Personne`

Ce qu'un élève et un professeur ont en commun. Une personne **n'existe jamais toute seule**.

| Membre | Règles |
|---|---|
| `Matricule` | obligatoire, ne change jamais, toujours en **majuscules** (`e-001` devient `E-001`) |
| `Nom`, `Prenom` | obligatoires, sans espaces inutiles ; seule la classe peut les modifier, et chaque vérification est dans **sa propre méthode** (`InsertNom`, `InsertPrenom`) que personne d'autre ne peut appeler |
| `DateNaissance` | pas dans le futur, ne change jamais |
| `Age` | **calculé** (années complètes : si l'anniversaire n'est pas encore passé, on retire 1) |
| `Role` | le rôle dans l'école ; **chaque enfant est obligé** de l'écrire |
| `PourcentageMagieMinimum` | le pourcentage du grimoire à connaître ; **chaque enfant est obligé** de l'écrire |
| les magies connues | une liste que personne d'autre ne peut modifier ; `Apprendre(magie)` (refusé si déjà connue : action impossible), `Connait(magie)`, et pour lire : `NombreDeMagies` et `Magies` |

- Le calcul « années complètes entre deux dates » servira aussi aux professeurs : écris-le **une fois**, dans `CalculerAnneesEntre(debut, fin)`, que **seuls les enfants** peuvent utiliser.
- Affichage : `[E-001] Lina Corbin, 13 ans - élève de 2e année, maison Braise`

✅ **Vérifie :** le programme compile, et `new Personne(...)` ne compile pas.

---

## Étape 8 — `Eleve`

Un **`Eleve`** est une personne avec une **`Annee`** (de 1 à 7) et une **`Maison`**.
- L'année **change** (étape 11), mais **seulement** par la classe ; sa vérification est dans sa propre méthode privée. La maison est obligatoire et ne change jamais.
- Un élève a **au moins 11 ans**.
- Son rôle : `élève de 1re année, maison Braise`, `élève de 2e année, maison Braise`...
- Son pourcentage minimum dépend de son année (le tableau de l'histoire). Ce calcul servira **aussi** pour l'année suivante (étape 11) : écris-le une fois.

✅ **Vérifie :**
- Lina (`e-001`, nom `  Corbin `, née le 15/04/2013, 2e année, Braise) s'affiche comme ci-dessus ; son minimum est **5 %**.
- Né le `DateTime.Today.AddYears(-12).AddDays(1)` → **11** ans ; le `DateTime.Today.AddYears(-12).AddDays(-1)` → **12** ans.
- Un élève de 10 ans, en 8e année ou sans nom est refusé. Apprendre deux fois la même magie est refusé.
- `lina.Annee = 5;` et `lina.InsertNom("Dupont");` ne compilent pas.

---

## Étape 9 — Les notes de l'élève

1. Crée un contrat **`IEvaluable`** : « je peux recevoir une note (`AjouterNote`), calculer ma moyenne générale (`CalculerMoyenne()`) et ma moyenne dans une section (`CalculerMoyenne(section)`) ». Moyennes sur 20, et 0 sans note.
2. L'élève signe ce contrat. Ses notes sont dans une liste que personne d'autre ne peut modifier ; on peut lire `NombreDeNotes` et `Notes`.

✅ **Vérifie :** Lina reçoit 15/20 en Potions, 7/10 en Potions et 12/20 en Sortilèges → moyenne **13,7**, Potions **14,5**, Sortilèges **12,0**, **3** notes.

---

## Étape 10 — Les exceptions de l'école

Une donnée mal remplie et une **règle de l'école** qui refuse, ce n'est pas la même chose.
1. **`EcoleException`** : la mère de toutes les exceptions de l'école.
2. **`PassageRefuseException`** : retient le `Matricule` et la `Moyenne`. Message : `Passage refusé pour E-002 : 8,3/20 de moyenne, il faut au moins 10/20.`
3. **`ConnaissancesInsuffisantesException`** : retient le `Matricule`, le `Pourcentage` connu et le `Minimum`. Message : `Lina Corbin connaît 15 % des sorts et potions de l'école, il en faut au moins 20 %.`

✅ **Vérifie :** le programme compile.

---

## Étape 11 — Passer dans l'année supérieure

L'élève ne connaît pas le grimoire de l'école : le pourcentage qu'il connaît lui sera **donné** par l'école. `PasserAnneeSuivante(pourcentageConnu)` refuse :
1. un élève de 7e année (action impossible) ;
2. une moyenne sous 10/20 ;
3. un pourcentage plus petit que le minimum de la **nouvelle** année.

Sinon, l'année augmente. Ne recopie pas la vérification de l'année.

✅ **Vérifie :** Lina passe en 3e avec 15 %, mais pas en 4e avec 15 % (il faut 20 %). Hugo (`E-002`, Marchal, 03/09/2012, 3e année, Braise, aucune note) est refusé. Zoé (`E-005`, Lambert, 24/12/2010, 7e année, Braise) aussi. Attrape chaque cas avec **son propre** `catch`.

---

## Étape 12 — Les professeurs

Dans l'école, il y a deux sortes de professeurs, et un professeur est **toujours** l'un des deux :
- **`Professeur`** : une personne avec une **`DateDebutCarriere`** et une **`Section`** (ne changent jamais ; section obligatoire ; carrière pas dans le futur ; **au moins 18 ans** au début de carrière), et des **`AnneesDeProfessorat`** calculées.
  Son rôle : `professeur (Potions) depuis 22 an(s)`. Il doit connaître **50 %** du grimoire.
- **`Enseignant`** : un professeur qui donne cours et **sait évaluer** un élève.
- **`Directeur`** : un professeur qui dirige l'école (voir étape 14).

Crée le contrat **`IExaminateur`** : « j'ai une `Section` et je sais évaluer n'importe quoi d'évaluable » : `Evaluer(evalue, dateExamen, sujet, valeur, sur)` crée la note **dans sa section**, la donne à `evalue` et la retourne.

✅ **Vérifie :**
- Clémence Ferrand (`P-002`, 21/06/1979, carrière depuis le 01/09/2004, Potions) est une **enseignante** : `[P-002] Clémence Ferrand, 47 ans - professeur (Potions) depuis 22 an(s)`
- Quelqu'un né en 1995 qui aurait commencé en 2010 est refusé.
- Clémence évalue Hugo (14/10/2026, `Philtre de sommeil`, 8/20) → Hugo a 1 note.
- `new Professeur(...)` ne compile pas.

---

## Étape 13 — `ExperienceInsuffisanteException`

Une nouvelle exception de l'école, qui retient le nombre d'`Annees` et le `Minimum`. Message : `Il faut au moins 10 ans de professorat pour devenir directeur (6 an(s) seulement).`

---

## Étape 14 — `Directeur`

Un directeur **est** un professeur, mais un professeur n'est pas forcément directeur.
- Un **`Directeur`** a une **`DateNomination`** (pas dans le futur, ne change jamais) et des **`AnneesDeDirection`** (calculées).
- Il faut **au moins 10 ans de professorat** au jour de la nomination.
- Il doit connaître **70 %** du grimoire.
- **Le directeur ne sait pas évaluer un élève.**
- **Personne** ne peut hériter d'un directeur.
- Son rôle **réutilise** celui du professeur : `directeur depuis 15 an(s), professeur (Sortilèges) depuis 40 an(s)`.

✅ **Vérifie :**
- Edmond Valombre (`P-001`, 12/03/1962, carrière depuis le 01/09/1986, Sortilèges, nommé le 01/09/2011) :
  `[P-001] Edmond Valombre, 64 ans - directeur depuis 15 an(s), professeur (Sortilèges) depuis 40 an(s)`
- Une carrière depuis le 01/09/2005 et une nomination le 01/09/2011 → refusé.
- `edmond.Evaluer(...)` **ne compile pas**, et un test de capacité sur Edmond (« sait-il évaluer ? ») répond **non**.
- Dans une variable de type `Personne` qui contient Edmond, le minimum de magie vaut bien **70**.

🏁 **Fin de la partie 4.** Garde : les 4 magies, les sections Potions et Sortilèges, la maison Braise, Lina, Hugo, Clémence et Edmond.

---

# PARTIE 5 — L'école

## Étape 15 — `Ecole`

Une **`Ecole`** a un **`Nom`**, une **`AnneeFondation`**, un **`Directeur`**, et son **`Anciennete`** (calculée).
- **Une école ouvre toujours avec son grimoire et son directeur** : elle les reçoit à sa création.
- L'année de fondation n'est pas dans le futur. L'année et le directeur ne changent jamais.
- Le nom est obligatoire ; il peut changer avec **`Renommer(nouveauNom)`**, et sa vérification est écrite **dans la propriété elle-même** (avec `field`).
- L'école range son grimoire, ses maisons, ses sections, ses professeurs et ses élèves dans des listes que **personne d'autre** ne peut modifier.
  Attention : la liste du grimoire reçue à la création appartient à celui qui l'a créée. Que se passe-t-il s'il la modifie après ?

✅ **Vérifie :** **ton** école (le nom que tu veux), fondée en 1312, existe depuis **714** ans. `Renommer(" ")` est refusé.

---

## Étape 16 — Remplir l'école

| Méthode | Refusée si... |
|---|---|
| `AjouterMagie(magie)` | une magie du même nom existe déjà (sans tenir compte des majuscules) |
| `AjouterMaison(maison)` | une maison du même nom existe déjà |
| `AjouterSection(section)` | une section du même nom existe déjà |
| `EngagerProfesseur(professeur)` | sa section n'est pas une section de l'école |
| `InscrireEleve(eleve)` | sa maison n'est pas une maison de l'école |

- Un **matricule est unique dans toute l'école** (élèves et professeurs). C'est l'école qui vérifie : nouvelle exception **`MatriculeDejaUtiliseException`** (qui retient le matricule), vérification écrite une fois.
- **`CalculerPourcentageConnu(personne)`** : le pourcentage du grimoire que connaît une personne (100 si le grimoire est vide).
- Pour être engagé ou inscrit, il faut connaître **au moins** son pourcentage minimum. L'école ne doit **pas** avoir besoin de savoir si c'est un élève, un enseignant ou le directeur.
- À sa création, l'école ajoute **elle-même** les magies du grimoire, la section du directeur, et engage le directeur.

✅ **Vérifie** (grimoire de 4 magies : 1 magie = 25 %) :
- Edmond qui ne connaît que 2 magies sur 4 : l'école ne peut pas être créée (50 % < 70 %). Avec 3 magies, oui.
- Clémence avant d'avoir ajouté Potions : refusée ; avec une seule magie : refusée ; avec deux : engagée.
- `POTIONS` en double, un deuxième `E-001`, un élève `p-002` : refusés.
- Lina (qui connaît *Lévitation*) est inscrite ; son pourcentage connu vaut **25**.

---

## Étape 17 — Lire l'école, trouver quelqu'un

- **`NombreEleves`**, **`NombreProfesseurs`** (calculés), et **`Grimoire`**, **`Maisons`**, **`Sections`**, **`Professeurs`**, **`Eleves`** pour lire sans pouvoir modifier.
- **`CompterEleves(maison)`** : le nombre d'élèves d'une maison.
- **`ecole["E-001"]`** retrouve une personne (sans tenir compte des majuscules), en lecture seulement. Inconnu → nouvelle exception **`PersonneIntrouvableException`** (qui retient le matricule).

✅ **Vérifie :** les professeurs sont Edmond (en premier) puis Clémence. `ecole["e-001"]` affiche Lina, `ecole["E-999"]` est refusé.

---

## Étape 18 — Notes, passage et statistiques

- **`EncoderNote(matriculeProfesseur, matriculeEleve, dateExamen, sujet, valeur, sur)`** : la première personne doit **savoir évaluer**, la deuxième être un **élève** (sinon action impossible). Retourne la note.
- **`FairePasserAnneeSuivante(matricule)`** : seulement pour un élève ; l'école lui donne le pourcentage qu'il connaît. Retourne l'élève.
- **`TrouverMeilleurEleve()`** (parmi ceux qui ont des notes, rien sinon), **`TrouverProfesseurLePlusExperimente()`**, **`CalculerMoyenne(section)`** (toutes les notes de la section, 0 si aucune).

✅ **Vérifie :** `P-002` → `E-001` fonctionne. `P-001` (le directeur) est refusé : `Edmond Valombre ne fait pas passer d'examens : impossible de donner une note.`

🏁 **Fin de la partie 5.**

---

# PARTIE 6 — L'application console

## Étape 19 — Les données de départ

Une classe **`Donnees`** qu'on n'instancie jamais, avec **`CreerEcole()`** qui retourne l'école de l'**annexe** (avec le nom que tu as choisi).
Chaque personne apprend ses magies **avant** d'entrer dans l'école. Les notes passent par `EncoderNote`.

✅ **Vérifie :** 5 professeurs, 5 élèves, 10 magies. Si le programme plante au démarrage, c'est une de tes règles qui refuse une donnée : lis le message !

---

## Étape 20 — Les saisies et le menu

- Des méthodes de saisie (texte non vide, entier entre deux bornes, décimal, date) qui redemandent tant que le **format** est mauvais.
- Le menu :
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
- Les erreurs sont attrapées à **un seul endroit**, autour de toutes les actions : `[RÈGLE DE L'ÉCOLE] ...`, `[IMPOSSIBLE] ...` ou `[DONNÉE INVALIDE] ...` selon le type. Attention à l'ordre de tes `catch`.

✅ **Vérifie :** aucune saisie ne fait planter le programme ; le menu revient après chaque choix ; 0 quitte (`Au revoir et que la magie soit avec toi !`).

---

## Étape 21 — Voir l'école (choix 1 à 6)

```
Académie d'Astralys, fondée en 1312 (il y a 714 ans)
Direction  : Edmond Valombre, depuis 15 an(s)
Maisons    : 4
Professeurs: 5
Élèves     : 5
Sections   : 5
Grimoire   : 10 sorts et potions
```
- Maisons, sections et grimoire : numérotés à partir de 1. Chaque maison affiche son nombre d'élèves.
- Professeurs et élèves : suivis de ` | magie : 70 %`.
- Sous chaque potion du grimoire, ce qu'elle sait faire : `buvable | donne : +4 points de vie`, `jetable | retire : -6 points de vie`, `buvable jetable | retire : endormi pendant une heure`.

✅ **Vérifie :**
```
[P-001] Edmond Valombre, 64 ans - directeur depuis 15 an(s), professeur (Sortilèges) depuis 40 an(s) | magie : 70 %
[P-005] Victor Delorme, 43 ans - professeur (Sortilèges) depuis 18 an(s) | magie : 60 %
[E-004] Tim Garnier, 15 ans - élève de 4e année, maison Sylve | magie : 20 %
[E-005] Zoé Lambert, 15 ans - élève de 5e année, maison Braise | magie : 40 %
1. Braise (Rouge) - emblème : Une plume de feu sur un bouclier - animal : Phénix, l'oiseau de feu qui renaît de ses cendres (2 élève(s))
```

---

## Étape 22 — Inscrire, engager, encoder, apprendre, utiliser (choix 7 à 11)

- **7** : matricule, prénom, nom, naissance, année, maison (dans la liste), puis les magies qu'il connaît (numéros jusqu'à 0) → `Bienvenue à Jade Morel dans la maison Braise ! Matricule : E-006`
- **8** : pareil pour un enseignant (carrière, section) → `Ilan Roche rejoint l'équipe en Créatures magiques !`
- **9** : enseignant, élève, date, sujet, sur combien, note → `Note encodée : 20/11/2026 | Botanique magique | Herbier : 20/25 (16,0/20)`
- **10** : matricule + une magie du grimoire → `Tim Garnier connaît maintenant Lumière (30 % du grimoire).`
- **11** : une magie du grimoire ; si ce n'est pas une potion → `Lévitation n'est pas une potion.` ; si on peut la boire **et** la lancer, on demande quoi faire ; sinon on fait la seule action possible.

Pas de `try/catch` dans ces méthodes : les erreurs remontent jusqu'au menu.

✅ **Vérifie :**
- Jade en **3e** année sans magie → `[RÈGLE DE L'ÉCOLE] Jade Morel connaît 0 % des sorts et potions de l'école, il en faut au moins 10 %.` ; en 1re → acceptée.
- Ilan (`P-006`, 12/05/1995, carrière 01/09/2020) avec 4 magies → refusé (40 %) ; avec 5 → engagé.
- Une note donnée par `P-001` → `[IMPOSSIBLE] Edmond Valombre ne fait pas passer d'examens : impossible de donner une note.`
- Lina qui réapprend *Lévitation* → `[IMPOSSIBLE] Lina Corbin connaît déjà Lévitation.`
- Le philtre de sommeil, lancé → `Tu lances Philtre de sommeil : endormi pendant une heure pour ta cible !`

---

## Étape 23 — Bulletin, passage et statistiques (choix 12 à 14)

**12 — Bulletin** (seulement pour un élève) :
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

**13 — Passage** : Hugo (`E-002`, 8,3/20) est refusé. Tim (`E-004`, 15,5/20 mais 20 % du grimoire) est refusé : `[RÈGLE DE L'ÉCOLE] Tim Garnier connaît 20 % des sorts et potions de l'école, il en faut au moins 35 %.`
Après avoir appris *Lumière* et *Silence* (40 %) : `Bravo Tim ! Tu passes en 5e année.`

**14 — Statistiques** (avec les données de départ) :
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

🎉 **Si tout fonctionne : le labo est terminé !** Essaie de casser ton programme : il ne doit **jamais** planter.

---

## 🚀 Pour aller plus loin

1. Un **`Baume`** : une potion qui se lance et fait du bien. Ton menu doit le gérer sans rien changer.
2. Un **philtre de rage** qui donne **et** retire quelque chose.
3. Surcharge `>` et `<` sur `Note` (comparaison sur 20).
4. La **coupe des maisons** : chaque note au-dessus de 15/20 rapporte 10 points à la maison de l'élève.
5. Les **diplômés**, **changer** de directeur.
6. Une interface `IAncien` (`Anciennete`) signée par `Ecole` **et** `Professeur`, qui n'ont aucun lien de parenté.

---

## 📎 Annexe — Les données de départ

**L'école :** le nom que **tu** as choisi, fondée en **1312**.

**Le grimoire** (dans cet ordre)

| N° | Type | Nom | Description | Incantation / recette | Bonus / malus |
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
