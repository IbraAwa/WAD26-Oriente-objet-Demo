# Exercices — Les interfaces

Exercices sur les interfaces du PDF « C# · Orienté objet (C# 14) » (et des slides « 02 - Orienté Objet »).
Ils suivent la démo `Demo08.Interface`. On reste sur ce qu'on a vu dans la démo, on ne touche pas au fil rouge Bank.

## Comment travailler

- **Un exercice = un projet console.** Fais-les dans l'ordre : chaque exercice ajoute UNE petite marche.
- **Pour lancer un exercice** : clic droit sur son projet > *Définir comme projet de démarrage*, puis **F5**.
- **L'énoncé est en haut de `Program.cs`** : objectif, où regarder, consignes, et ce que tu dois voir à l'écran.
- **Tes classes** : crée-les dans le projet avec clic droit sur le projet > *Ajouter* > *Classe*.
- **Tes interfaces** : clic droit sur le projet > *Ajouter* > *Nouvel élément* > *Interface*.
- **Tu écris ton code de test sous la ligne** `// ↓↓↓ écris ton code en dessous ↓↓↓`.
- **Quand on te demande une réponse** : écris-la en commentaire (`//`).
- **Quand on te demande de PROVOQUER UNE ERREUR** :
  1. écris la ligne ;
  2. passe la souris sur le soulignement rouge et note le code de l'erreur (`CSxxxx`) en commentaire ;
  3. mets la ligne en commentaire (**Ctrl+K puis Ctrl+C**) pour que le programme compile et tourne.
- **Astuce** : sur une interface soulignée en rouge, **Ctrl + .** puis *Implémenter l'interface* écrit le squelette des méthodes pour toi.
- **La correction** est dans `Correction.cs`, dans chaque projet. Regarde-la seulement après avoir essayé.
- **Pour lancer la correction** : dans `Program.cs`, enlève les `//` devant la ligne `//Correction.Lancer();`
  (sélectionne la ligne puis **Ctrl+K puis Ctrl+U**) et lance avec **F5**. Remets-la en commentaire (**Ctrl+K puis Ctrl+C**) pour retravailler ton code seul.

## Les exercices

| N° | Exercice | Mot-clé | Ce qu'on apprend | Démo |
|---|---|---|---|---|
| 01 | Créer une interface | `interface` | un contrat sans code, le `I` devant, pas de `new`, pas de champ | `Interfaces/IVolant.cs` · étape 2 |
| 02 | Implémenter une interface | `: ISonner` | signer le contrat = obligé de tout écrire, `Ctrl + .` | `Models/Pigeon.cs` · étape 3 |
| 03 | Plusieurs classes, une interface | `: ISaluer` | le contrat dit QUOI, chaque classe décide COMMENT | `Models/Pigeon.cs` et `Models/Canard.cs` |
| 04 | Une propriété dans l'interface | `{ get; set; }` | une interface exige aussi des propriétés, et tout doit être `public` | `Interfaces/IVolant.cs` |
| 05 | Implémenter deux interfaces | `,` | plusieurs contrats, et pourquoi faire des petites interfaces | `Models/Pingouin.cs` · étape 4 |
| 06 | Implémenter trois interfaces | `,` | un seul parent, mais autant d'interfaces qu'on veut | étape 4 |
| 07 | Une classe parent et une interface | `: Parent, IInterface` | « est un » + « sait faire », le parent toujours en premier | `Models/Pigeon.cs` · étape 3 |
| 08 | Sans lien de parenté | `: IFlotter` | des classes sans aucun lien de famille signent le même contrat | `Models/Avion.cs` · étape 5 |
| 09 | Pourquoi pas dans le parent ? | `interface` | ce que seulement certains enfants savent faire => interface | étape 1 |
| 10 | Une variable de type interface | `IImprimer x = new ...` | par la variable, on voit QUE le contrat | étape 6 |
| 11 | Un objet, plusieurs interfaces | `=` | un seul objet, plusieurs étiquettes | étape 6 (le canard) |
| 12 | Une liste de l'interface | `List<IInterface>` | une liste qui accepte tous ceux qui ont signé | étape 7 |
| 13 | Tester avec is | `is` + `(IInterface)` | tester si un objet a signé, puis caster | étape 8 (1ère façon) |
| 14 | is avec une variable | `is IInterface x` | tester et caster en une fois, ranger dans une liste de l'interface | étape 8 (2ème façon) |
| 15 | Une interface en paramètre | `Methode(IInterface x)` | une méthode écrite une fois qui marche pour toutes les classes | étape 9 |
| 16 | Une propriété de type interface | `IOutil Outil { get; set; }` | « a un » : la classe s'en fiche de quel objet elle a | `Models/Voiture.cs` · étape 10 |
| 17 | Changer de comportement | `ChangerSource(...)` | remplacer l'objet derrière l'interface en cours de route | `Models/Voiture.cs` · étape 10 |
| 18 | Une interface qui hérite | `IB : IA` | un contrat qui reprend un autre contrat | `Interfaces/IRapace.cs` · étape 11 |
| 19 | Interface ou classe abstraite ? | `abstract` / `interface` | « est un » => classe, « sait faire » => interface | étape 12 |
| 20 | Synthèse : le zoo | tout | classe abstraite + 2 interfaces + liste + `is` | étapes 4, 8 et 12 |
| 21 | Synthèse : la maison connectée | tout | propriété dans l'interface + paramètre + liste + `is` | étapes 7, 8 et 9 |
