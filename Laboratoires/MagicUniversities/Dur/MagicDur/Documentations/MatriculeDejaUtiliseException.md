# MatriculeDejaUtiliseException.cs — les questions

> 📄 Le code : [Ecoles/MatriculeDejaUtiliseException.cs](../Ecoles/MatriculeDejaUtiliseException.cs) · 📘 LISEZ-MOI : § 4 (une exception mère et cinq enfants)
>
> Pourquoi nos propres exceptions ? → [BusinessValidationException.md](BusinessValidationException.md).

## Sommaire

1. [Pourquoi c'est l'école qui lance cette exception, et pas l'élève ?](#q1)

---

<a id="q1"></a>
## Q1. Pourquoi c'est l'école qui lance cette exception, et pas l'élève ?

Parce que l'élève connaît **son** matricule, mais pas ceux des **autres**.

Seule l'école a la liste de tout le monde (professeurs **et** élèves). C'est donc elle qui vérifie, dans `VerifierMatriculeLibre()`, et elle qui lance l'exception.

Et comme les matricules sont nettoyés à l'entrée (`.Trim().ToUpper()`, voir [Personne.md, Q3](Personne.md#q3)), `p-002` est bien reconnu comme le matricule de Clémence (`P-002`).
