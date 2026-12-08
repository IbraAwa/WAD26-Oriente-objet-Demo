# Exercices — Les classes abstraites

Exercices sur les classes abstraites du PDF « C# · Orienté objet (C# 14) » (et des slides « 02 - Orienté Objet »).
Ils suivent la démo `Demo07.Abstraction`. On reste sur ce qu'on a vu dans la démo, on ne touche pas au fil rouge Bank.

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
| 01 | Une classe abstraite | `abstract class` | plus de `new` sur le parent, mais les enfants et la variable du parent oui | `Models/Form.cs` |
| 02 | Une méthode abstraite | `abstract` `override` | pas de corps dans le parent, l'enfant DOIT l'écrire (≠ `virtual`) | `Models/Form.cs` et `Models/Cercle.cs` |
| 03 | Méthode normale + méthode abstraite | `abstract` | une classe abstraite peut avoir du code normal qui appelle la partie abstraite | `Models/Form.cs` et `Program.cs` |
| 04 | Redéfinir en cascade | `override` | seul le 1er enfant est obligé, les petits-enfants peuvent encore redéfinir | `Models/Rectangle.cs` et `Models/Square.cs` |
