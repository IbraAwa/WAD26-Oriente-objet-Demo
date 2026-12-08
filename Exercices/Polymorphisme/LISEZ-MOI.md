# Exercices — Le polymorphisme

Exercices sur le polymorphisme du PDF « C# · Orienté objet (C# 14) » (et des slides « 02 - Orienté Objet »).
Ils suivent la démo `Demo06.Polymorphisme`. On reste sur ce qu'on a vu dans la démo, on ne touche pas au fil rouge Bank.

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
- **Quand on te demande de FAIRE PLANTER le programme** (exo 02) : lance avec **F5**, note le nom de l'exception
  que Visual Studio t'affiche, arrête le programme (**Maj+F5**) et mets la ligne en commentaire.
- **La correction** est dans `Correction.cs`, dans chaque projet. Regarde-la seulement après avoir essayé.
- **Pour lancer la correction** : dans `Program.cs`, enlève les `//` devant la ligne `//Correction.Lancer();`
  (sélectionne la ligne puis **Ctrl+K puis Ctrl+U**) et lance avec **F5**. Remets-la en commentaire (**Ctrl+K puis Ctrl+C**) pour retravailler ton code seul.

## Les exercices

| N° | Exercice | Mot-clé | Ce qu'on apprend | Démo |
|---|---|---|---|---|
| 01 | Ranger un enfant dans une variable du parent | `=` | cast implicite : la variable change, l'objet reste le même | `Program.cs` (`Person p1 = new Teacher();`) |
| 02 | Retrouver l'enfant | `(Type)` | cast explicite, et le crash si on se trompe de type | `Program.cs` (`(Teacher)p1`) |
| 03 | Une liste du parent | `List<Parent>` | dans un foreach, chaque objet appelle SON override | `Program.cs` (`List<Person> people`) |
| 04 | Tester le type | `is` | tester avant de caster, et `is` ≠ `GetType() == typeof(...)` | `Program.cs` (`if (person is Student)`) |
| 05 | Tester et caster en une fois | `is Type variable` | une seule ligne au lieu de deux, et ranger dans une autre liste | `Program.cs` (`if (person is Responsable resp)`) |
