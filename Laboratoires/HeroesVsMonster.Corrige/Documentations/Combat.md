# Combat.cs — les questions

> 📄 Le code : [Combats/Combat.cs](../Combats/Combat.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : L'action Frappe, Le butin et le repos
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.
>
> Pourquoi `Creer()` vérifie que le héros et le monstre sont vivants ? Un objet invalide ne doit jamais exister : un combat contre un mort n'a pas de sens.

## Sommaire

1. [Pourquoi un `Combat` a un `Heros` et un `Monstre`, et n'hérite de rien ?](#q1)
2. [Pourquoi `JouerTour()` retourne un texte, au lieu de faire `Console.WriteLine()` ?](#q2)
3. [Pourquoi le héros frappe en premier ?](#q3)
4. [Pourquoi le butin et le repos sont ici, et pas dans `Program.cs` ?](#q4)

---

<a id="q1"></a>
## Q1. Pourquoi un `Combat` a un `Heros` et un `Monstre`, et n'hérite de rien ?

Un combat n'**est** pas un personnage : il **a** deux participants. C'est de la **composition**.

> 📌 « **est un** » → héritage (un loup **est un** monstre). « **a un** » → composition (un combat **a un** héros et **un** monstre).

---

<a id="q2"></a>
## Q2. Pourquoi `JouerTour()` retourne un texte, au lieu de faire `Console.WriteLine()` ?

Pour que `Combat` ne dépende **pas** de la console.

- `Combat` s'occupe des **règles** : qui frappe, combien, qui meurt.
- `Program.cs` s'occupe de l'**affichage** : il reçoit le texte et l'écrit où il veut.

Demain, le même `Combat` peut servir dans une application Windows ou un site web, sans changer une ligne.
C'est la même idée que `Boire()` qui retourne une phrase dans le labo MagicUniversities.

---

<a id="q3"></a>
## Q3. Pourquoi le héros frappe en premier ?

Le LISEZ-MOI ne le dit pas : c'est un **choix** du corrigé, pour avantager le joueur.

Si vous avez choisi l'inverse (ou un tirage au sort), c'est juste aussi : l'important est que la règle soit écrite à **un seul** endroit, ici.

---

<a id="q4"></a>
## Q4. Pourquoi le butin et le repos sont ici, et pas dans `Program.cs` ?

Parce que ce sont des **règles du jeu** : *après chaque combat, les héros dépouillent le monstre et se reposent*.

Si c'était dans `Program.cs`, il faudrait l'écrire **deux fois** (combats en chaîne **et** forêt), et on pourrait l'oublier.
Ici, dès que le monstre tombe, `Terminer()` s'en occupe : impossible d'oublier.
