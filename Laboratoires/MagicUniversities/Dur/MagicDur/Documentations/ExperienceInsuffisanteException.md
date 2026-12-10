# ExperienceInsuffisanteException.cs — les questions

> 📄 Le code : [Personnes/Professeurs/ExperienceInsuffisanteException.cs](../Personnes/Professeurs/ExperienceInsuffisanteException.cs) · 📘 LISEZ-MOI : § 4 (une exception mère et cinq enfants)
>
> Pourquoi nos propres exceptions ? → [BusinessValidationException.md](BusinessValidationException.md).

## Sommaire

1. [Pourquoi pas une simple `ArgumentException` ?](#q1)

---

<a id="q1"></a>
## Q1. Pourquoi pas une simple `ArgumentException` ?

Parce que les dates ne sont **pas mal remplies** : une carrière commencée en 2005 et une nomination en 2011, ce sont deux dates tout à fait valables.

C'est une **règle de l'école** qui dit non : « il faut 10 ans de professorat pour devenir directeur ».

| | L'exception | Affiché dans le menu |
|---|---|---|
| une date dans le futur | `ArgumentOutOfRangeException` (donnée mal remplie) | `[DONNÉE INVALIDE]` |
| seulement 6 ans d'expérience | `ExperienceInsuffisanteException` (règle de l'école) | `[RÈGLE DE L'ÉCOLE]` |

La différence se voit tout de suite pour celui qui lit le message.
