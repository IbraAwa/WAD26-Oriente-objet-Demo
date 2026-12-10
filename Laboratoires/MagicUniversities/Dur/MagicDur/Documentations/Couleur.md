# Couleur.cs — les questions

> 📄 Le code : [Maisons/Couleur.cs](../Maisons/Couleur.cs) · 📘 LISEZ-MOI : § 2 (les maisons) et § 4 (une enum)

## Sommaire

1. [C'est quoi une `enum`, et pourquoi pas un simple `string` ?](#q1)
2. [Comment on crée une `enum` dans Visual Studio ?](#q2)
3. [Qu'est-ce qui s'affiche quand on fait `Console.WriteLine(Couleur.Rouge)` ?](#q3)

---

<a id="q1"></a>
## Q1. C'est quoi une `enum`, et pourquoi pas un simple `string` ?

Une `enum` (énumération), c'est une **liste fermée** de valeurs possibles.

Avec un `string`, rien n'empêche d'écrire n'importe quoi :

```csharp
string couleur = "Rouje";        // ❌ une faute de frappe... et ça compile !
Couleur couleur = Couleur.Rouje; // ✅ erreur de compilation : Rouje n'existe pas
```

### ✅ Avantages

1. **Les fautes de frappe sont impossibles** : le compilateur refuse.
2. **Visual Studio propose la liste** : on tape `Couleur.` et on choisit.
3. **On sait toutes les valeurs possibles** en un coup d'œil, dans un seul fichier.

### ❌ Inconvénient

Pour ajouter une couleur, il faut **modifier le code** (on ne peut pas en inventer une en cours d'exécution).

---

<a id="q2"></a>
## Q2. Comment on crée une `enum` dans Visual Studio ?

Il n'y a pas de modèle « Enum » dans *Ajouter* > *Classe*. Le plus simple :

1. *Ajouter* > *Classe*, nommée `Couleur` ;
2. remplacez `class` par **`enum`** ;
3. écrivez les valeurs, séparées par des **virgules** (pas de `;`).

---

<a id="q3"></a>
## Q3. Qu'est-ce qui s'affiche quand on fait `Console.WriteLine(Couleur.Rouge)` ?

Le **nom** de la valeur : `Rouge`.

C'est pour ça que le `ToString()` de `Maison` peut simplement écrire `{Couleur}` :

```
Braise (Rouge) - emblème : ...
```

💡 Derrière, chaque valeur est un **nombre** : `Rouge` = 0, `Vert` = 1, `Bleu` = 2... On n'en a pas besoin ici, mais ça explique un piège : [Maison.md, Q2](Maison.md#q2).
