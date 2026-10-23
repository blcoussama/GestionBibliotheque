# Gestion de bibliothèque en C# (POO, .NET 10)

[![CI](https://github.com/blcoussama/CSHARP-DOTNET-OOP/actions/workflows/ci.yml/badge.svg)](https://github.com/blcoussama/CSHARP-DOTNET-OOP/actions/workflows/ci.yml)

Application console en C# qui gère une bibliothèque de livres, magazines et documents PDF : ajout, affichage, recherche, suppression, sauvegarde et chargement d'un fichier.

> Le dépôt s'appelait auparavant `CPP-GestionBibliotheque`, mais le projet a toujours été écrit en C#.

## Sujet du TP

TP de programmation orientée objet. D'après les parties annotées dans le code, le sujet demandait :

1. de modéliser des documents (livre, magazine, PDF) à partir d'une classe abstraite et de gérer leur liste (ajout, affichage, recherche par mot-clé, suppression) ;
2. de gérer les erreurs par exceptions, dont une exception personnalisée (`DocumentNonTrouveException`) et le cas d'un fichier mal formé ;
3. de sauvegarder et recharger la bibliothèque avec des flux de fichiers, libérés par des blocs `using` ;
4. d'assembler le tout dans un menu console à 7 options.

## Concepts de POO illustrés

| Concept | Où le voir |
|---|---|
| Abstraction | `Document` est abstraite : elle définit l'identifiant, le titre, l'auteur, l'année et la méthode abstraite `Decrire()`, mais ne peut pas être instanciée. |
| Héritage | `Livre`, `Magazine` et `DocumentPDF` dérivent de `Document`, appellent ses constructeurs avec `: base(...)` et ajoutent leur propre propriété (pages, numéro, taille). |
| Polymorphisme | Chaque classe redéfinit `Decrire()` (`override`) ; `Bibliotheque` parcourt une `List<Document>` et appelle `AfficherDetails()` sans connaître le type réel. La sérialisation JSON polymorphe (`[JsonDerivedType]`) retrouve le bon type au chargement. |
| Encapsulation | Les propriétés valident leur valeur dans leur `set` (titre non vide, année plausible, pages positives…) : un document ne peut pas être dans un état incohérent. La liste interne n'est exposée qu'en lecture (`IReadOnlyList`). |
| Exceptions | `DocumentNonTrouveException` (personnalisée) pour une recherche ou une suppression sans résultat, `ArgumentException` pour une donnée invalide, `InvalidDataException` pour un fichier de sauvegarde invalide, `FileNotFoundException` / `IOException` pour les accès au fichier ; le menu les attrape par type dans un `try/catch`. |

## Fonctionnalités

- Menu : 1. Ajouter un document, 2. Afficher tous les documents, 3. Rechercher par mot-clé (titre ou auteur, sans tenir compte de la casse), 4. Supprimer un document (par son ID), 5. Sauvegarder, 6. Charger, 7. Quitter.
- Saisies redemandées tant qu'elles sont invalides ; la taille d'un PDF accepte `2,5` comme `2.5`.
- Sauvegarde JSON dans `bibliotheque.json` (dossier courant), ou dans le fichier passé en argument.
- La fin de l'entrée (Ctrl+D sous Linux/macOS, Ctrl+Z puis Entrée sous Windows, ou fin d'un fichier redirigé) termine proprement l'application.

## Stack

C# 14, .NET 10, System.Text.Json, xUnit v3 (Microsoft.Testing.Platform), GitHub Actions.

## Architecture

```
GestionBibliotheque.slnx
global.json                       active Microsoft.Testing.Platform pour dotnet test
GestionBibliotheque/
  Document.cs                     classe abstraite + validations communes
  Livre.cs, Magazine.cs, DocumentPDF.cs   classes dérivées
  DocumentNonTrouveException.cs   exception personnalisée
  Bibliotheque.cs                 liste des documents, recherche, sauvegarde/chargement JSON
  ApplicationConsole.cs           menu (entrée et sortie injectées, donc testable)
  Program.cs                      point d'entrée
GestionBibliotheque.Tests/        tests xUnit
```

## Lancer le projet

Prérequis : SDK .NET 10.

```bash
git clone https://github.com/blcoussama/CSHARP-DOTNET-OOP.git
cd CSHARP-DOTNET-OOP
dotnet run --project GestionBibliotheque                 # sauvegarde dans ./bibliotheque.json
dotnet run --project GestionBibliotheque -- ma-biblio.json
```

Aucune variable d'environnement ni configuration n'est nécessaire.

## Tests

```bash
dotnet test                                    # 59 tests
dotnet format GestionBibliotheque.slnx --verify-no-changes
dotnet list GestionBibliotheque.slnx package --vulnerable --include-transitive
```

Les tests couvrent les validations et le polymorphisme des documents, la gestion de la liste, l'aller-retour JSON (titres contenant `;`, guillemets ou retours à la ligne, nombres indépendants de la langue du système), le refus de 12 fichiers invalides sans modifier la liste, et le menu complet (y compris la fin de l'entrée à chaque étape). La CI GitHub Actions vérifie le format, compile en Release avec les avertissements bloquants, lance les tests, échoue si un package vulnérable est signalé et rejoue une session du menu.

## Démonstration

Sortie réelle d'une session (le menu, réaffiché après chaque action, est abrégé en `[… menu …]`). La session se termine par Ctrl+D au lieu de l'option 7 :

```text
Bienvenue dans le système de gestion de bibliothèque !

------------------------------------
MENU PRINCIPAL
------------------------------------
1. Ajouter un document
2. Afficher tous les documents
3. Rechercher par mot-clé
4. Supprimer un document
5. Sauvegarder dans un fichier
6. Charger depuis un fichier
7. Quitter
------------------------------------
Votre choix : 1

--- AJOUT DOCUMENT ---
Type de document ? (1: Livre, 2: Magazine, 3: PDF)
Type : 1
Titre : Le Petit Prince
Auteur : Antoine de Saint-Exupéry
Année : 1943
Nombre de pages : 96
✅ Document ajouté avec succès.

[… menu …]
Votre choix : 1

--- AJOUT DOCUMENT ---
Type de document ? (1: Livre, 2: Magazine, 3: PDF)
Type : 2
Titre : Science & Vie
Auteur : Rédaction
Année : 2024
Numéro : 1280
✅ Document ajouté avec succès.

[… menu …]
Votre choix : 1

--- AJOUT DOCUMENT ---
Type de document ? (1: Livre, 2: Magazine, 3: PDF)
Type : 3
Titre : Guide C#; notions de POO
Auteur : Équipe .NET
Année : 20025
Veuillez entrer un nombre entier entre 1 et 2027.
Année : 2025
Taille (Mo) : 2,5
✅ Document ajouté avec succès.

[… menu …]
Votre choix : 2

--- Liste complète des documents ---
[LIVRE] Le Petit Prince - Antoine de Saint-Exupéry (1943) - 96 pages (ID: 98267688-1b15-4766-9df9-2eb88d3e1857)
[MAGAZINE] Science & Vie - Rédaction (2024) - N°1280 (ID: 3870641a-4d17-49d3-b399-11d4253ac03a)
[PDF] Guide C#; notions de POO - Équipe .NET (2025) - 2.5 Mo (ID: f6ddba3f-f5b3-4d25-88e5-6942660f4265)

[… menu …]
Votre choix : 3
Entrez un mot-clé (titre ou auteur) : prince

--- 1 document(s) trouvé(s) ---
[LIVRE] Le Petit Prince - Antoine de Saint-Exupéry (1943) - 96 pages (ID: 98267688-1b15-4766-9df9-2eb88d3e1857)

[… menu …]
Votre choix : 5
💾 Sauvegarde réussie dans bibliotheque.json (3 documents)

[… menu …]
Votre choix : 6
🔄 Chargement terminé. 3 documents chargés.

[… menu …]
Votre choix : 4
Entrez l'ID du document à supprimer (copier/coller l'ID complet) : pas-un-id

*** ERREUR ***
Format d'ID invalide. Assurez-vous d'avoir copié le Guid complet.

[… menu …]
Votre choix : 
Fin de l'entrée détectée.
Fermeture de l'application. Au revoir.
```

Fichier `bibliotheque.json` produit par cette session :

```json
{
  "version": 1,
  "documents": [
    {
      "type": "LIVRE",
      "id": "98267688-1b15-4766-9df9-2eb88d3e1857",
      "titre": "Le Petit Prince",
      "auteur": "Antoine de Saint-Exupéry",
      "annee": 1943,
      "nombrePages": 96
    },
    {
      "type": "MAGAZINE",
      "id": "3870641a-4d17-49d3-b399-11d4253ac03a",
      "titre": "Science & Vie",
      "auteur": "Rédaction",
      "annee": 2024,
      "numero": 1280
    },
    {
      "type": "PDF",
      "id": "f6ddba3f-f5b3-4d25-88e5-6942660f4265",
      "titre": "Guide C#; notions de POO",
      "auteur": "Équipe .NET",
      "annee": 2025,
      "tailleEnMo": 2.5
    }
  ]
}
```

Un fichier invalide (JSON mal formé, type inconnu, nombre de pages négatif, champ manquant, ID en double…) est refusé avec un message `[FICHIER INVALIDE]`, et les documents déjà en mémoire sont conservés.

## Limites connues

- Pas de modification d'un document existant (le sujet ne la demande pas) : il faut le supprimer puis le recréer.
- Les sauvegardes de l'ancien format texte (`bibliotheque_sauvegarde.txt`, `TYPE;ID;TITRE;…`) ne sont pas relues.
- La suppression demande de copier l'ID complet (GUID) affiché par la liste.
- Données conservées dans un seul fichier local, sans gestion d'accès concurrents.

## Origine du projet

TP de programmation orientée objet réalisé pendant ma formation d'ingénieur.

### Ce que j'ai ajouté / corrigé (octobre 2026)

- Un titre ou un auteur contenant `;` était perdu au rechargement (format texte découpé au mauvais endroit) : sauvegarde en JSON avec System.Text.Json.
- `Charger()` vidait la liste avant de lire le fichier : un fichier invalide faisait perdre les documents en mémoire. Le chargement est désormais atomique, et la sauvegarde passe par un fichier temporaire renommé.
- La fin de l'entrée (Ctrl+D) provoquait une boucle infinie « Choix invalide » : elle termine maintenant l'application.
- Année, nombre de pages, numéro et taille n'étaient pas validés : validations dans les propriétés et saisies redemandées dans le menu.
- La taille d'un PDF dépendait de la langue du système (`double.Parse`) : format invariant à l'écriture, `,` et `.` acceptés à la saisie.
- Menu extrait dans `ApplicationConsole` (testable), 59 tests xUnit, `.editorconfig`, CI GitHub Actions et ce README.
