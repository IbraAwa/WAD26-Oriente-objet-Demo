# Exercices — Encapsulation

Exercices sur l'encapsulation (public, private, internal, protected) du PDF « C# · Orienté objet (C# 14) ».
Ils suivent la démo `Demo01.Encapsulation`.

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

| N° | Exercice | Ce qu'on apprend | Démo |
|---|---|---|---|
| 01 | public | tout le monde y a accès | `Demo01.Encapsulation/Steps/01.Public.cs` |
| 02 | private | seulement dans la classe, on passe par une méthode | `Demo01.Encapsulation/Steps/02.Private.cs` |
| 03 | internal | comme public, mais seulement dans le projet | `Demo01.Encapsulation/Steps/03.Internal.cs` |
| 04 | protected | la classe et ses enfants | `Demo01.Encapsulation/Steps/04.Protected.cs` |
