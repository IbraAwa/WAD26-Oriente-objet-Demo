# BusinessValidationException.cs — les questions

> 📄 Le code : [Ecoles/BusinessValidationException.cs](../Ecoles/BusinessValidationException.cs) · 📘 LISEZ-MOI : § 4 (une exception mère et cinq enfants)

## Sommaire

1. [Pourquoi créer nos propres exceptions ?](#q1)
2. [À quoi sert une exception « maman » ?](#q2)
3. [Pourquoi un constructeur `public`, et pas de `Creer()` ?](#q3)

---

<a id="q1"></a>
## Q1. Pourquoi créer nos propres exceptions ?

`ArgumentException` veut dire « **la donnée est mal remplie** ».

Mais un élève qui a 8/20 et veut passer dans l'année supérieure, ce n'est **pas** une donnée mal remplie : 8/20 est une note tout à fait valable !
C'est une **règle de l'école** qui dit non.

→ On crée nos **propres** exceptions, avec un nom qui parle :

| Le nom | Ce qu'on comprend tout de suite |
|---|---|
| `PassageRefuseException` | l'élève ne passe pas |
| `ConnaissancesInsuffisantesException` | pas assez de magie |
| `MatriculeDejaUtiliseException` | doublon de matricule |

Et elles peuvent porter des **informations** en plus du message : [PassageRefuseException.md, Q1](PassageRefuseException.md#q1).

---

<a id="q2"></a>
## Q2. À quoi sert une exception « maman » ?

Toutes nos exceptions héritent de `BusinessValidationException` (comme `BibliothequeException` dans le projet `Demo`).

```
Exception
└── BusinessValidationException
    ├── PassageRefuseException
    ├── ConnaissancesInsuffisantesException
    ├── ExperienceInsuffisanteException
    ├── MatriculeDejaUtiliseException
    └── PersonneIntrouvableException
```

Résultat : dans `Program.cs`, **un seul** `catch` les attrape **toutes** :

```csharp
catch (BusinessValidationException ex)   // attrape les 5 enfants d'un coup
{
    Console.WriteLine($"[RÈGLE DE L'ÉCOLE] {ex.Message}");
}
```

Et si on ajoute une 6e exception demain, ce `catch` l'attrapera **sans rien changer**.

---

<a id="q3"></a>
## Q3. Pourquoi un constructeur `public`, et pas de `Creer()` ?

Parce qu'une exception n'a **rien à vérifier** : elle ne fait que transporter un message et des informations.
`Creer()` sert à protéger un objet métier ([Section.md, Q2](Section.md#q2)). Ici, il n'y a rien à protéger.

Et c'est la convention dans **tout** .NET : on lance une exception avec `throw new ...Exception(...)`. Un `Creer()` surprendrait tout le monde.
