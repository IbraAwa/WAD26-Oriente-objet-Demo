# Exercices — Classes et propriétés

Exercices sur les classes, les propriétés et le constructeur du PDF « C# · Orienté objet (C# 14) ».
Ils suivent la démo `Demo02.ClassesEtProprietes`.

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
| 01 | Créer une classe | la classe (le plan), les objets, `new` et `new()` | `Steps/01.CreerUneClasse.cs` |
| 02 | Les propriétés | `{ get; set; }` et les accolades `{ }` | `Steps/02.ProprietesEtAccolades.cs` |
| 03 | Une méthode qui utilise les propriétés | la méthode lit les propriétés de SON objet | `Demo01 : Models/VoiturePublic.cs` |
| 04 | Une méthode qui renvoie une valeur | `return`, la méthode n'affiche rien | — |
| 05 | Pourquoi encapsuler ? | tout public = n'importe quoi passe | `Steps/03.PourquoiEncapsuler.cs` |
| 06 | private set et constructeur | lire partout, modifier seulement dans la classe | `Steps/04.ConstructeurOuMethode.cs` |
| 07 | private set et méthode qui vérifie | la méthode refuse avec `throw` | `Models/VoiturePrivate.cs` (Immatriculer) |
| 08 | Une propriété avec juste get | `{ get; }` => uniquement dans le constructeur | `Models/VoiturePrivate.cs` (Plaque) |
| 09 | get et set à la main (ancienne méthode) | variable `_note`, `value`, le set qui vérifie | `Steps/05.GetSetAncienneMethode.cs` |
| 10 | get et set avec field (nouvelle méthode) | `field` + on met tout ensemble | `Steps/06.GetSetNouvelleMethode.cs` |
