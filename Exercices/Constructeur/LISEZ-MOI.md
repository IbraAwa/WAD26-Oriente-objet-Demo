# Exercices — Les constructeurs

Exercices sur les constructeurs (constructeur par défaut, son propre constructeur, plusieurs constructeurs, `: base(...)` et l'effet escalier).
Ils suivent la démo `Demo10.Constructeur`. On reste sur ce qu'on a vu dans la démo, on ne touche pas au fil rouge Bank.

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
- **Les `Console.WriteLine` dans les constructeurs** c'est juste pour l'exercice : pour VOIR quand et dans quel ordre ils sont appelés.
- **La correction** est dans `Correction.cs`, dans chaque projet. Regarde-la seulement après avoir essayé.
- **Pour lancer la correction** : dans `Program.cs`, enlève les `//` devant la ligne `//Correction.Lancer();`
  (sélectionne la ligne puis **Ctrl+K puis Ctrl+U**) et lance avec **F5**. Remets-la en commentaire (**Ctrl+K puis Ctrl+C**) pour retravailler ton code seul.

## Les exercices

| N° | Exercice | Mot-clé | Ce qu'on apprend | Démo |
|---|---|---|---|---|
| 01 | Le constructeur par défaut | `new Lampe()` | sans constructeur écrit, C# en donne un vide en cachette | étape 1 |
| 02 | Créer son constructeur | `public Chien(string nom)` | le constructeur tourne PENDANT le `new`, et le vide disparaît | étape 2 |
| 03 | Le constructeur oblige | accolades vs parenthèses | avec les accolades on peut oublier, avec le constructeur non | étapes 1 et 2 |
| 04 | Plusieurs constructeurs | `Pizza(nom)` / `Pizza(nom, taille)` | C# choisit le constructeur selon ce qu'on donne au `new` | étape 3 |
| 05 | L'effet escalier avec deux classes | `: base(marque)` | le parent est construit AVANT l'enfant | `Models/Teacher.cs` · étape 4 |
| 06 | Oublier le base | `: base("Pomme")` / `base()` invisible | `base` obligatoire si pas de constructeur vide dans le parent | `Models/Teacher.cs` |
| 07 | L'effet escalier avec trois classes | `: base(nom, temperature)` | du parent le plus éloigné jusqu'à l'enfant | `Models/Pigeon.cs` · étape 5 |
| 08 | Synthèse : l'école | tout | escalier de trois classes + deux constructeurs dans la classe du milieu | étapes 3 et 5 |
