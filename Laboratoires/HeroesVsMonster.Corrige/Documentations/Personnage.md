# Personnage.cs — les questions

> 📄 Le code : [Personnages/Personnage.cs](../Personnages/Personnage.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Le monde, Caractéristiques, L'action Frappe, Contraintes
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Pourquoi `Personnage` est abstraite ?](#q1)
2. [Pourquoi la force et l'endurance ne sont pas reçues en paramètre ?](#q2)
3. [Pourquoi une caractéristique « de base » ET une caractéristique calculée ?](#q3)
4. [Pourquoi les bonus sont `virtual`, et pas `abstract` comme `Espece` ?](#q4)
5. [Pourquoi `PointsDeVie` a un `private set` ?](#q5)
6. [⚠️ On lit `Endurance` (et donc un bonus redéfini par l'enfant) dans le constructeur : c'est dangereux ?](#q6)
7. [`Nom` est `virtual` et retourne `Espece` : pourquoi ?](#q7)
8. [Garder les 3 meilleurs dés sur 4 : comment ?](#q8)
9. [Pourquoi `ChangerPosition()` est `protected` ?](#q9)
10. [`PerdrePointsDeVie()` est `private` : comment je peux l'appeler sur un AUTRE personnage ?](#q10)

---

<a id="q1"></a>
## Q1. Pourquoi `Personnage` est abstraite ?

Parce qu'un « personnage tout court », ça n'existe pas dans la forêt : c'est **toujours** un humain, un nain, un loup, un orque ou un dragonnet.

`abstract` empêche `new Personnage(...)`, et permet d'avoir des membres **abstraits** (`Espece`, `Symbole`)
que chaque enfant est **obligé** d'écrire.

Le constructeur est `protected` : seuls les enfants peuvent l'appeler, avec `: base(x, y)`.

---

<a id="q2"></a>
## Q2. Pourquoi la force et l'endurance ne sont pas reçues en paramètre ?

Parce que le LISEZ-MOI dit qu'elles sont **tirées aux dés à la création** du personnage.

Si on les recevait en paramètre, n'importe qui pourrait créer un nain avec 50 en force.
En les tirant **dans le constructeur**, on est sûr que **tout** personnage a des caractéristiques tirées selon la règle.

---

<a id="q3"></a>
## Q3. Pourquoi une caractéristique « de base » ET une caractéristique calculée ?

Le LISEZ-MOI dit : *les bonus ne doivent pas modifier la caractéristique de base*.

| Propriété | Ce qu'elle contient | Change ? |
|---|---|---|
| `EnduranceDeBase` | le tirage des dés | **jamais** (`{ get; }`) |
| `BonusEndurance` | le bonus de la race | dépend de l'enfant |
| `Endurance` | `EnduranceDeBase + BonusEndurance` | **calculée** (`=>`), jamais stockée |

Un nain qui a tiré 12 garde `EnduranceDeBase = 12` ; son `Endurance` vaut 14.
On peut **toujours** retrouver le tirage d'origine.

---

<a id="q4"></a>
## Q4. Pourquoi les bonus sont `virtual`, et pas `abstract` comme `Espece` ?

| | `abstract` | `virtual` |
|---|---|---|
| A une valeur par défaut ? | ❌ non | ✅ oui (ici : 0) |
| L'enfant est obligé de l'écrire ? | ✅ oui | ❌ non, seulement s'il veut changer |

- `Espece` : **chaque** personnage a une espèce différente, il n'y a pas de valeur par défaut sensée → `abstract`.
- `BonusForce` : **la plupart** des personnages n'en ont pas (le loup, le nain...) → `virtual` qui vaut 0, et seuls l'humain et l'orque le redéfinissent.

> 📌 `abstract` = « tu DOIS l'écrire ». `virtual` = « tu PEUX le réécrire ».

---

<a id="q5"></a>
## Q5. Pourquoi `PointsDeVie` a un `private set` ?

Le LISEZ-MOI dit : *PV en lecture seule* (ou même `private` complètement, si on a vu les délégués).

- **Lire** les PV de partout : oui, il faut bien les afficher → `get` public.
- **Écrire** les PV : seulement `Personnage`, par ses méthodes qui respectent les règles → `private set`.

```csharp
loup.PointsDeVie = 1000;   // ❌ ne compile pas
heros.Frapper(loup);       // ✅ la seule façon de faire perdre des PV
```

On n'utilise pas `{ get; }` (sans set), parce que les PV **changent** pendant la partie : coups reçus, repos.

---

<a id="q6"></a>
## Q6. ⚠️ On lit `Endurance` (et donc un bonus redéfini par l'enfant) dans le constructeur : c'est dangereux ?

Oui, il faut faire **attention**. L'ordre de construction d'un `Nain` est :

1. on entre dans `Personnage(...)` → on tire les dés, puis `PointsDeVie = PointsDeVieMax` ;
2. **ensuite seulement** on entre dans `Heros(...)`, puis `Nain(...)`.

À l'étape 1, l'objet est déjà un `Nain` : `BonusEndurance` appelle **la version du nain** (2), alors que le constructeur du nain n'a pas encore tourné.

Ici, ça marche, parce que les bonus retournent une **constante** (`=> 2`) : ils ne dépendent d'aucune donnée du nain.
Si un bonus lisait un champ rempli dans le constructeur de l'enfant, il vaudrait encore 0 ou `null` !

> 📌 Règle : un membre `virtual` / `abstract` lu depuis le constructeur du parent ne doit retourner **qu'une constante**.

---

<a id="q7"></a>
## Q7. `Nom` est `virtual` et retourne `Espece` : pourquoi ?

- Un monstre n'a pas de nom à lui : on l'appelle par son espèce (« Loup »).
- Un héros a un vrai nom, choisi par le joueur (« Thorin »).

Donc `Personnage` donne une version **par défaut** (`Nom => Espece`), et `Heros` la **redéfinit** avec le nom du joueur.

Grâce à ça, les messages s'écrivent **une seule fois** pour tout le monde : `$"{Nom} est mort"` affiche « Loup est mort » ou « Thorin est mort ».

---

<a id="q8"></a>
## Q8. Garder les 3 meilleurs dés sur 4 : comment ?

Garder les 3 meilleurs, c'est la même chose que **retirer le plus petit** :

```
4 dés : 5, 2, 6, 3   → total 16, le plus petit 2 → 16 - 2 = 14
```

On additionne les 4 lancers, on retient le plus petit au passage, et on le retire à la fin. Pas besoin de trier ni de liste.

Le résultat va donc de **3** (1+1+1) à **18** (6+6+6).

---

<a id="q9"></a>
## Q9. Pourquoi `ChangerPosition()` est `protected` ?

- `private` : seul `Personnage` pourrait l'appeler. Mais c'est le **héros** qui se déplace → `Heros` en a besoin.
- `public` : n'importe qui pourrait téléporter un personnage n'importe où, sans vérifier qu'il avance d'une case.
- `protected` : **les enfants seulement**. `Heros.Deplacer()` vérifie la règle (une case à la fois), puis appelle `ChangerPosition()`.

Même chose pour `RestaurerPointsDeVie()` : seul le héros se repose ([Heros.md, Q4](Heros.md#q4)).

---

<a id="q10"></a>
## Q10. `PerdrePointsDeVie()` est `private` : comment je peux l'appeler sur un AUTRE personnage ?

Parce qu'en C#, `private` veut dire **privé à la classe**, pas **privé à l'objet**.

Le code de `Frapper()` est écrit **dans** la classe `Personnage` : il a le droit de toucher aux membres `private`
de **n'importe quel** `Personnage`, y compris la cible.

```csharp
cible.PerdrePointsDeVie(degats);   // ✅ on est dans Personnage, la cible est un Personnage
```

Depuis `Program.cs`, `loup.PerdrePointsDeVie(5)` ne compile pas : on n'est pas dans la classe.
