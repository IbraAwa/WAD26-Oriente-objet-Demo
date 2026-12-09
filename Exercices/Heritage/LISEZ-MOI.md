# Exercices — L'héritage

Exercices sur l'héritage du PDF « C# · Orienté objet (C# 14) » (et des slides « 02 - Orienté Objet »).
Ils suivent la démo `Demo05.Heritage`. On reste sur ce qu'on a vu dans les démos et dans le projet Bank.

## Comment travailler

- **Un exercice = un projet console.** Fais-les dans l'ordre : chaque exercice ajoute UNE petite marche.
- **Pour lancer un exercice** : clic droit sur son projet > *Définir comme projet de démarrage*, puis **F5**.
- **L'énoncé est en haut de `Program.cs`** : objectif, où regarder, consignes, et ce que tu dois voir à l'écran.
- **Tes classes** : crée-les dans le projet avec clic droit sur le projet > *Ajouter* > *Classe*.
- **Tu écris ton code de test sous la ligne** `// ↓↓↓ écris ton code en dessous ↓↓↓`.
- **Quand on te demande une réponse** : écris-la en commentaire (`//`).
- **Quand on te demande de PROVOQUER UNE ERREUR** :
  1. écris la ligne ;
  2. passe la souris sur le soulignement rouge et note le code de l'erreur (`CSxxxx`) en commentaire ;
  3. mets la ligne en commentaire (**Ctrl+K puis Ctrl+C**) pour que le programme compile et tourne.
- **La correction** est dans `Correction.cs`, dans chaque projet. Regarde-la seulement après avoir essayé.
- **Pour lancer la correction** : dans `Program.cs`, enlève les `//` devant la ligne `//Correction.Lancer();`
  (sélectionne la ligne puis **Ctrl+K puis Ctrl+U**) et lance avec **F5**. Remets-la en commentaire (**Ctrl+K puis Ctrl+C**) pour retravailler ton code seul.

## Les exercices

| N° | Exercice | Mot-clé | Ce qu'on apprend | Démo |
|---|---|---|---|---|
| 01 | Héritage simple | `:` | l'enfant récupère les propriétés du parent, pas l'inverse | `Steps/01.HeritageSimple.cs` |
| 02 | Héritage en cascade | `:` | les méthodes aussi descendent, un seul parent par classe | `Steps/02.HeritageEnCascade.cs` |
| 03 | private set ou protected set ? | `protected` | l'encapsulation reste : un `private`, même l'enfant n'y touche pas | `Demo01.Encapsulation/Steps/04.Protected.cs` |
| 04 | La classe object | `object` | toutes les classes héritent de object : ToString, GetType, Equals | `Steps/03.ClasseDeBaseUniverselle.cs` |
| 05 | Redéfinir une méthode | `virtual` `override` | le parent autorise, l'enfant redéfinit (ou pas) | `Steps/04.RedefinirUneMethode.cs` |
| 06 | Redéfinir ToString() | `override` | redéfinir une méthode de object pour bien afficher un objet | `Steps/03` et `Steps/04` |
| 07 | Appeler la version du parent | `base` | garder ce que fait le parent et rajouter son truc | `Steps/07.AppelerLaVersionDeBase.cs` |
| 08 | Dissimuler avec new | `new` | cacher une méthode, et le piège quand la variable est du type parent | `Steps/05` et `Steps/06.DangerDeLaDissimulation.cs` |
| 09 | Interdire avec sealed | `sealed` | bloquer une redéfinition, bloquer l'héritage d'une classe | `Steps/08.InterdireLHeritage.cs` |
| 10 | Bank : Compte, Courant, Epargne | tout | ranger le commun dans `Compte`, garder les règles dans les enfants | projet Bank |
