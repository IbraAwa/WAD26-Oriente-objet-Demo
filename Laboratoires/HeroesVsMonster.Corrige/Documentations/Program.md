# Program.cs — les questions

> 📄 Le code : [Program.cs](../Program.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : toute l'application console
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.
>
> Pourquoi le projet est rangé par dossiers métier ? → [ORGANISATION.md, Q2](ORGANISATION.md#q2).

## Sommaire

1. [Pourquoi un seul `try / catch`, et pas de `catch` pour nos propres exceptions ?](#q1)
2. [Pourquoi le héros est déclaré avec le type `Heros`, alors qu'on crée un `Humain` ou un `Nain` ?](#q2)
3. [Pourquoi la boucle `while (!combat.EstTermine)` est ici, et pas dans `Combat` ?](#q3)
4. [Les méthodes `Demander...()` ne vérifient que le format : et les règles ?](#q4)
5. [Pourquoi 8, 2, 4 et 6 ?](#q5)

---

<a id="q1"></a>
## Q1. Pourquoi un seul `try / catch`, et pas de `catch` pour nos propres exceptions ?

**Un seul `try`, autour du `switch`** : toutes les actions du menu sont protégées d'un coup, et le programme revient **toujours** au menu.

**Pas d'exception personnalisée** : le LISEZ-MOI n'en demande pas, et les exceptions de C# suffisent :

| `catch` | Quand ? | Exemple |
|---|---|---|
| `InvalidOperationException` → `[IMPOSSIBLE]` | une action impossible **maintenant** | combattre avec un héros mort |
| `ArgumentException` → `[DONNÉE INVALIDE]` | une donnée mal remplie | un héros sans nom |
| `Exception` → `[NON GERER]` | tout le reste, en dernier | — |

> 📌 Les `catch` vont des plus précis aux plus généraux : `Exception` est **toujours** le dernier.

---

<a id="q2"></a>
## Q2. Pourquoi le héros est déclaré avec le type `Heros`, alors qu'on crée un `Humain` ou un `Nain` ?

Parce que la suite du programme ne fait **aucune différence** entre un humain et un nain : il combat, il se déplace, il se repose.

```csharp
Heros heros;
if (race == 1)
    heros = Humain.Creer(nom, milieu, milieu);
else
    heros = Nain.Creer(nom, milieu, milieu);
```

C'est le **polymorphisme** : la variable est un `Heros`, l'objet dedans est un `Humain` ou un `Nain`,
et c'est bien **son** bonus qui compte quand il frappe.

---

<a id="q3"></a>
## Q3. Pourquoi la boucle `while (!combat.EstTermine)` est ici, et pas dans `Combat` ?

Pour que `Program.cs` puisse **afficher chaque tour** au fur et à mesure.

`Combat` sait jouer **un** tour et dire si c'est fini. `Program.cs` décide du **rythme** : tout d'un coup, un tour à la fois, avec une pause...
Les règles restent dans `Combat`, la mise en scène dans `Program.cs`.

---

<a id="q4"></a>
## Q4. Les méthodes `Demander...()` ne vérifient que le format : et les règles ?

**Chacun son travail :**

| Qui | Vérifie | Exemple |
|---|---|---|
| `DemanderEntier()`, `DemanderDirection()`... | le **format** : est-ce bien un nombre, une touche permise ? | `abc` → « Tape un nombre » |
| les classes (`Heros`, `Foret`...) | les **règles** du jeu | sortir de la forêt, combattre mort... |

Si la règle change (une forêt de 20 x 20), on ne touche **que** la classe, jamais les saisies.

---

<a id="q5"></a>
## Q5. Pourquoi 8, 2, 4 et 6 ?

C'est la disposition du **pavé numérique** : 8 est en haut, 2 en bas, 4 à gauche, 6 à droite.

`DemanderDirection()` vérifie seulement que la touche est permise, puis `ConvertirEnDirection()` la transforme en `Direction`
([Direction.md, Q1](Direction.md#q1)) : la forêt, elle, ne connaît que `Direction.Haut`, `Direction.Bas`...
