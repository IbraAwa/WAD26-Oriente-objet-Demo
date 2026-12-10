# Monstre.cs — les questions

> 📄 Le code : [Personnages/Monstres/Monstre.cs](../Personnages/Monstres/Monstre.cs) · 📘 [LISEZ-MOI](../../HeroesVsMonster/LISEZ-MOI.md) : Les monstres, Le butin, Exercice supplémentaire
>
> Chaque **❓** dans le code renvoie à une question de cette page.
> Pas besoin de tout lire : allez directement à celle qui vous intéresse.

## Sommaire

1. [Pourquoi `Monstre` est abstraite, alors qu'elle n'ajoute presque rien ?](#q1)
2. [Pourquoi c'est le monstre qui vérifie qu'il peut être dépouillé, et pas le héros ?](#q2)
3. [Pourquoi une méthode `Apparaitre()`, et pas un `set` public sur `EstVisible` ?](#q3)

---

<a id="q1"></a>
## Q1. Pourquoi `Monstre` est abstraite, alors qu'elle n'ajoute presque rien ?

Parce qu'un monstre est **toujours** un loup, un orque ou un dragonnet.

Et elle sert à **trois** choses :

- regrouper ce qui est commun aux monstres (être dépouillé, apparaître) ;
- pouvoir écrire `Monstre` comme type : `Combat` reçoit **un** `Monstre`, `Foret` garde une `List<Monstre>` ;
- empêcher qu'un héros soit dépouillé : `Heros.Depouiller(Monstre monstre)` n'accepte **pas** un autre héros.

---

<a id="q2"></a>
## Q2. Pourquoi c'est le monstre qui vérifie qu'il peut être dépouillé, et pas le héros ?

Parce que c'est le **monstre** qui sait s'il est vivant et s'il a déjà été dépouillé.

`EtreDepouille()` refuse un monstre vivant, ou déjà dépouillé (`InvalidOperationException` : ce n'est pas une donnée invalide,
c'est une action **impossible maintenant**). Sinon, il se marque comme dépouillé.

Le héros l'appelle **avant** de prendre le butin : si le monstre refuse, l'exception part, et le héros ne gagne rien.

---

<a id="q3"></a>
## Q3. Pourquoi une méthode `Apparaitre()`, et pas un `set` public sur `EstVisible` ?

Avec un `set` public, on pourrait **cacher à nouveau** un monstre déjà découvert (`EstVisible = false`), ce qui n'a pas de sens dans le jeu.

`Apparaitre()` ne fait qu'**une** chose, celle que le métier prévoit : le monstre se montre quand le combat commence (le LISEZ-MOI : *les monstres sont cachés et n'apparaissent qu'une fois le combat commencé*).

> 📌 Un nom de méthode dit **ce qui se passe** dans le jeu. Un `set` public dit juste « faites ce que vous voulez ».
