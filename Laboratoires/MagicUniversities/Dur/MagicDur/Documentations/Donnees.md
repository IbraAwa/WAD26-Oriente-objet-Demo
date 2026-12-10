# Donnees.cs — les questions

> 📄 Le code : [Donnees.cs](../Donnees.cs) · 📘 LISEZ-MOI : § 5 (l'application console) et l'annexe

## Sommaire

1. [Pourquoi une classe `static` ?](#q1)
2. [C'est quoi `params` ?](#q2)
3. [Pourquoi l'ordre de création compte ?](#q3)
4. [Le programme plante au lancement : pourquoi ?](#q4)

---

<a id="q1"></a>
## Q1. Pourquoi une classe `static` ?

Parce qu'on n'a **jamais** besoin d'un objet `Donnees` : c'est juste une **boîte** qui range la méthode `CreerEcole()`, pour ne pas encombrer `Program.cs`.

```csharp
Ecole ecole = Donnees.CreerEcole();   // ✅ on appelle sur la classe
new Donnees();                        // ❌ impossible : une classe static ne se crée pas
```

`static` sur la classe oblige **tout** son contenu à être `static` aussi. Comme `Console` ou `Math` dans .NET.

---

<a id="q2"></a>
## Q2. C'est quoi `params` ?

Il permet d'appeler la méthode avec **autant de valeurs qu'on veut**, séparées par des virgules :

```csharp
private static void Apprendre(Personne personne, params Magie[] magies)

Apprendre(lina, levitation, lumiere);                   // 2 magies
Apprendre(victor, levitation, bouclier, lumiere, desarmement, silence, explosive);   // 6 magies
Apprendre(nora);                                        // 0 magie, ça marche aussi
```

C# range tout seul les valeurs dans le tableau `magies`. Sans `params`, il faudrait écrire 30 lignes `xxx.Apprendre(...)`.

⚠️ `params` doit toujours être le **dernier** paramètre.

---

<a id="q3"></a>
## Q3. Pourquoi l'ordre de création compte ?

Parce que l'école **vérifie tout**, et que chaque étape a besoin des précédentes :

| Étape | Elle a besoin de... |
|---|---|
| créer l'école | le grimoire et le directeur, qui doit **déjà** connaître 70 % du grimoire |
| engager un enseignant | que sa **section** soit déjà dans l'école, et qu'il ait **déjà** appris ses magies |
| inscrire un élève | que sa **maison** soit déjà dans l'école, et qu'il ait **déjà** appris ses magies |
| encoder une note | que l'enseignant **et** l'élève soient déjà dans l'école |

D'où le rythme pour chaque personne : **créer, apprendre, PUIS engager / inscrire**.

---

<a id="q4"></a>
## Q4. Le programme plante au lancement : pourquoi ?

Lisez bien le message : c'est une de **vos** règles qui refuse une donnée !

- une faute dans une date (un professeur qui aurait commencé à 15 ans) ;
- quelqu'un qui ne connaît pas assez de magie (une magie oubliée dans un `Apprendre`) ;
- un enseignant engagé avant d'avoir ajouté sa section...

C'est la **preuve** que vos classes se protègent : même vous, vous ne pouvez pas tricher. 😉

💡 `CreerEcole()` n'est **pas** dans le `try / catch` du menu : si les données de départ sont fausses, mieux vaut que le programme s'arrête tout de suite, avec le message, plutôt que de démarrer avec une école à moitié remplie.
