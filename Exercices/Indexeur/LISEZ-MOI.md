# Exercices — Indexeur

Exercices sur les indexeurs du PDF « C# · Orienté objet (C# 14) ».
Ils suivent la démo `Demo03.Indexeur`.

## Comment travailler

- **Un exercice = un projet console.** Fais-les dans l'ordre : chaque exercice ajoute UNE petite marche.
- **Pour lancer un exercice** : clic droit sur son projet > *Définir comme projet de démarrage*, puis **F5**.
- **L'énoncé est en haut de `Program.cs`** : objectif, où regarder, consignes, et ce que tu dois voir à l'écran.
- **Tes classes** : crée-les dans le projet avec clic droit sur le projet > *Ajouter* > *Classe*.
- **Tu écris ton code de test sous la ligne** `// ↓↓↓ écris ton code en dessous ↓↓↓`.
- **Quand on te demande une réponse** : écris-la en commentaire (`//`).
- **Quand on te demande de PROVOQUER UNE ERREUR** :
  1. écris la ligne ;
  2. passe la souris sur le soulignement rouge et note le code de l'erreur (`CSxxxx`) ou le nom de l'exception en commentaire ;
  3. mets la ligne en commentaire (**Ctrl+K puis Ctrl+C**) pour que le programme compile et tourne.
- **La correction** est dans `Correction.cs`, dans chaque projet. Regarde-la seulement après avoir essayé.
- **Pour lancer la correction** : dans `Program.cs`, enlève les `//` devant la ligne `//Correction.Lancer();`
  (sélectionne la ligne puis **Ctrl+K puis Ctrl+U**) et lance avec **F5**. Remets-la en commentaire (**Ctrl+K puis Ctrl+C**) pour retravailler ton code seul.

## Les exercices

| N° | Exercice | Ce qu'on apprend | Démo |
|---|---|---|---|
| 01 | Déclarer un indexeur | `this[int position]` avec juste un get | `Steps/01.LesCrochets.cs` |
| 02 | Un indexeur avec get ET set | lire et remplacer avec les crochets | `Steps/02.DeclarerUnIndexeur.cs` |
| 03 | Surcharger un indexeur | `this[string titre]` à côté de `this[int position]` | `Steps/03.SurchargeIndexeur.cs` |
| 04 | Un indexeur sur un dictionnaire | `this[string numero]` sur un `Dictionary` private | Bank : `Entities/Banque.cs` |
| 05 | Utiliser l'indexeur dans la classe | `this[numero]` dans `Ajouter` / `Supprimer` + exceptions | Bank : `Entities/Banque.cs` |
