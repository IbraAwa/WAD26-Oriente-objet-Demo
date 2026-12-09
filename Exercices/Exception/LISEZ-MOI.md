# Exercices — Les exceptions

Exercices sur les exceptions (try, catch, throw, règles métier).
Ils suivent la démo `Demo09.Exception`. On reste sur ce qu'on a vu dans la démo, on ne touche pas au fil rouge Bank.

## Comment travailler

- **Un exercice = un projet console.** Fais-les dans l'ordre : chaque exercice ajoute UNE petite marche.
- **Pour lancer un exercice** : clic droit sur son projet > *Définir comme projet de démarrage*, puis **F5**.
- **L'énoncé est en haut de `Program.cs`** : objectif, où regarder, consignes, et ce que tu dois voir à l'écran.
- **Tes classes** : crée-les dans le projet avec clic droit sur le projet > *Ajouter* > *Classe*.
- **Tu écris ton code de test sous la ligne** `// ↓↓↓ écris ton code en dessous ↓↓↓`.
- **Quand on te demande une méthode « tout en bas de Program.cs »** : écris-la après tout le reste,
  comme `static void Continuer()` dans le `Program.cs` des démos.
- **Quand on te demande une réponse** : écris-la en commentaire (`//`).
- **Quand on te demande de PROVOQUER UNE ERREUR** :
  1. écris la ligne ;
  2. passe la souris sur le soulignement rouge et note le code de l'erreur (`CSxxxx`) en commentaire ;
  3. mets la ligne en commentaire (**Ctrl+K puis Ctrl+C**) pour que le programme compile et tourne.
- **Quand on te demande de FAIRE PLANTER le programme** (exo 01) : lance avec **F5**, note le nom de l'exception
  que Visual Studio t'affiche, arrête le programme (**Maj+F5**) et mets la ligne en commentaire.
- **Les messages des exceptions de C# sont en anglais** : c'est normal, c'est C# qui les écrit.
- **La correction** est dans `Correction.cs`, dans chaque projet. Regarde-la seulement après avoir essayé.
- **Pour lancer la correction** : dans `Program.cs`, enlève les `//` devant la ligne `//Correction.Lancer();`
  (sélectionne la ligne puis **Ctrl+K puis Ctrl+U**) et lance avec **F5**. Remets-la en commentaire (**Ctrl+K puis Ctrl+C**) pour retravailler ton code seul.

## Les exercices

| N° | Exercice | Mot-clé | Ce qu'on apprend | Démo |
|---|---|---|---|---|
| 01 | Le crash | `IndexOutOfRangeException` | une exception arrive PENDANT que ça tourne et arrête tout | étape 1 |
| 02 | Try catch | `try` / `catch` | rattraper l'exception, le reste du try est sauté, le programme continue | étape 2 |
| 03 | Attraper une exception précise | `catch (FormatException)` | attraper UNE exception plutôt que tout | étape 3 |
| 04 | Le try dans la boucle | `foreach` + `try` | l'endroit du try compte : une erreur n'arrête pas les suivants | étape 9 |
| 05 | Plusieurs catch et leur ordre | plusieurs `catch` | le plus précis en haut, `Exception` toujours en dernier | étape 3 |
| 06 | Lancer avec throw | `throw new ArgumentException` | lancer soi-même une exception quand NOTRE règle est pas respectée | étape 4 |
| 07 | Les raccourcis ThrowIf | `ThrowIfNullOrWhiteSpace`, `ThrowIfLessThan` | une ligne au lieu d'un if + throw | étape 5 |
| 08 | Le parent attrape les enfants | `catch (ArgumentException)` | les exceptions héritent les unes des autres | étape 6 |
| 09 | Une vérif dans le constructeur | `private set` | la règle dans la classe : pas de `new` possible si c'est invalide | `Models/Personne.cs` · étape 7 |
| 10 | Des méthodes privées pour vérifier | `private void InsertXxx` | une méthode = une règle, le constructeur les appelle | `Models/Personne.cs` · étape 7 |
| 11 | Réutiliser la vérif | `ChangerTitre` | la règle écrite une seule fois, réutilisée partout | `Models/Personne.cs` |
| 12 | Une règle qui dépend des autres | `Ajouter` | ce qui compare aux autres va dans la classe qui connait les autres | `Models/Agence.cs` · étape 8 |
| 13 | Synthèse : le Program orchestre | tout | Program demande, crée, attrape, affiche ; les règles restent dans les classes | étape 9 |
