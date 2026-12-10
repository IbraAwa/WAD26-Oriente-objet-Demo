# Foret.cs — les questions

> 📄 Le code : [Forets/Foret.cs](../Forets/Foret.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Exercice supplémentaire
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Pourquoi `const` ?](#q1)
2. [« Espacés d'au moins 2 cases » : comment on le vérifie ?](#q2)
3. [Pourquoi un nombre maximum d'essais ?](#q3)
4. [Pourquoi `CalculerX()` et `CalculerY()` ?](#q4)
5. [Pourquoi `PeutDeplacerHeros()`, alors que `DeplacerHeros()` vérifie déjà ?](#q5)
6. [Pourquoi `DeplacerHeros()` retourne un `Combat` (ou `null`) ?](#q6)
7. [Pourquoi la forêt ne dessine pas la carte elle-même ?](#q7)

---

<a id="q1"></a>
## Q1. Pourquoi `const` ?

La taille de la forêt (15) ne change **jamais**, pour aucune forêt : c'est une constante du jeu.

`const` la rend accessible sans objet (`Foret.Taille`), et le compilateur refuse toute modification.
`Program.cs` l'utilise pour dessiner la carte : si on passe à 20 x 20, on change **une seule** ligne.

---

<a id="q2"></a>
## Q2. « Espacés d'au moins 2 cases » : comment on le vérifie ?

Deux monstres sont trop proches s'ils sont à **2 cases ou moins**, horizontalement **et** verticalement :

```csharp
Math.Abs(monstre.X - x) <= 2 && Math.Abs(monstre.Y - y) <= 2
```

Ça veut dire qu'autour de chaque monstre, il y a un carré de 5 x 5 où aucun autre ne peut se trouver
(il reste au moins **2 cases vides** entre eux).

On applique la même règle avec le **héros** : sinon la partie pourrait commencer en plein combat.

Bonus : comme ça, un héros ne peut **jamais** être à côté de deux monstres en même temps.

---

<a id="q3"></a>
## Q3. Pourquoi un nombre maximum d'essais ?

Les monstres sont placés au hasard : on tire une case, si elle est libre on y met un monstre, sinon on recommence.

Si on demande trop de monstres (40 dans une forêt de 15 x 15 avec 2 cases d'écart), il n'y a **pas assez de place** :
sans limite, la boucle tournerait **à l'infini** et le programme serait bloqué.

Après 10 000 essais, on abandonne avec une `InvalidOperationException` qui explique le problème.

---

<a id="q4"></a>
## Q4. Pourquoi `CalculerX()` et `CalculerY()` ?

Pour calculer la case d'arrivée **une seule fois**, et s'en servir à deux endroits :

- `PeutDeplacerHeros()` : « est-ce que la case d'arrivée est dans la forêt ? » ;
- `DeplacerHeros()` : « avance le héros sur la case d'arrivée ».

Sans ça, on écrirait deux fois le même `switch` sur la direction.

---

<a id="q5"></a>
## Q5. Pourquoi `PeutDeplacerHeros()`, alors que `DeplacerHeros()` vérifie déjà ?

Parce que se cogner contre un bord, dans un jeu, ce n'est pas une **erreur** : ça arrive tout le temps.

- `PeutDeplacerHeros()` permet à `Program.cs` de **demander avant** et d'afficher un petit message, sans exception.
- `DeplacerHeros()` vérifie **quand même** : si quelqu'un oublie de demander, la forêt refuse (exception). La règle reste protégée.

> 📌 C'est la même idée que `Connait()` avant `Apprendre()` dans MagicUniversities : on **demande**, et la classe **vérifie** quand même.

---

<a id="q6"></a>
## Q6. Pourquoi `DeplacerHeros()` retourne un `Combat` (ou `null`) ?

Le LISEZ-MOI dit : *le combat commence **automatiquement** lorsque le héros se place à côté d'un monstre*.

C'est donc la forêt qui le décide : après chaque pas, elle regarde les 4 cases autour du héros.

- un monstre vivant à côté → elle crée le `Combat` (qui fait apparaître le monstre) et le retourne ;
- personne → elle retourne `null`.

`Program.cs` n'a plus qu'à jouer le combat s'il y en a un. Il ne peut pas « oublier » de lancer un combat.

---

<a id="q7"></a>
## Q7. Pourquoi la forêt ne dessine pas la carte elle-même ?

Même raison que `Combat.JouerTour()` ([Combat.md, Q2](Combat.md#q2)) : la forêt connaît les **règles** (qui est où, qui est visible),
`Program.cs` s'occupe de l'**affichage**.

`LireCase(x, y)` répond juste « qu'est-ce qu'on voit sur cette case ? » : `H`, `L`, `O`, `D` ou `.`.
Les monstres cachés renvoient `.` : la règle « les monstres sont cachés » est dans la forêt, pas dans l'affichage.
