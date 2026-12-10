# IExaminateur.cs — les questions

> 📄 Le code : [Personnes/Professeurs/IExaminateur.cs](../Personnes/Professeurs/IExaminateur.cs) · 📘 LISEZ-MOI : § 4 (le directeur ne doit pas pouvoir évaluer)
>
> Les bases d'une interface : [IBuvable.md](IBuvable.md).

## Sommaire

1. [Pourquoi une propriété `Section` dans le contrat ?](#q1)
2. [Pourquoi le paramètre est un `IEvaluable`, et pas un `Eleve` ?](#q2)

---

<a id="q1"></a>
## Q1. Pourquoi une propriété `Section` dans le contrat ?

Parce qu'un examinateur, c'est quelqu'un qui a une section **et** qui peut évaluer.
Celui qui manipule un `IExaminateur` peut ainsi savoir **dans quelle matière** il note, sans savoir que c'est un `Enseignant`.

`Enseignant` remplit cette partie du contrat sans rien écrire : [Enseignant.md, Q2](Enseignant.md#q2).

---

<a id="q2"></a>
## Q2. Pourquoi le paramètre est un `IEvaluable`, et pas un `Eleve` ?

```csharp
Note Evaluer(IEvaluable evalue, ...);
```

Parce que l'examinateur se fiche de savoir **qui** il évalue. Il a juste besoin de quelque chose qui **accepte des notes** (`AjouterNote()`).

| Le paramètre | Ce qu'on peut évaluer |
|---|---|
| `Eleve` | seulement des élèves |
| `IEvaluable` | **tout** ce qui signe le contrat : des élèves aujourd'hui, autre chose demain |

C'est un paramètre de type **interface** (`Demo08`, step 09) : l'examinateur et l'élève ne se connaissent pas directement, ils se parlent à travers un **contrat**.
