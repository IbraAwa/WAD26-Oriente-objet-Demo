# PersonneIntrouvableException.cs — les questions

> 📄 Le code : [Ecoles/PersonneIntrouvableException.cs](../Ecoles/PersonneIntrouvableException.cs) · 📘 LISEZ-MOI : § 4 (une exception mère et cinq enfants)
>
> Pourquoi nos propres exceptions ? → [BusinessValidationException.md](BusinessValidationException.md).

## Sommaire

1. [Pourquoi lancer une exception, plutôt que retourner `null` ?](#q1)

---

<a id="q1"></a>
## Q1. Pourquoi lancer une exception, plutôt que retourner `null` ?

Si l'indexeur retournait `null`, **chaque** endroit qui l'utilise devrait penser à vérifier :

```csharp
Personne personne = ecole["P-099"];
if (personne == null) { ... }       // et si on oublie ?
Console.WriteLine(personne.Nom);    // 💥 NullReferenceException, un message incompréhensible
```

Avec une exception :

1. **impossible d'oublier** : si la personne n'existe pas, le code s'arrête net ;
2. **le message est clair** : *Aucune personne avec le matricule P-099 dans l'école.* ;
3. **rien à écrire de plus** : `EncoderNote()`, `FairePasserAnneeSuivante()`, le bulletin... profitent tous de la vérification, sans une ligne de plus. L'exception remonte jusqu'au `catch (BusinessValidationException)` du menu.

### ❌ Inconvénient

Une exception, c'est fait pour les cas **anormaux**. Si on cherchait souvent des matricules qui n'existent pas (une barre de recherche, par exemple), on préférerait une méthode `bool TrouverPersonne(...)` qui répond « oui / non » sans exception.
Ici, taper un matricule qui n'existe pas **est** une erreur de saisie : l'exception est le bon choix.
