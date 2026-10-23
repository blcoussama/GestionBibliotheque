using System;
using System.Collections.Generic;
using System.IO; // Nécessaire pour FileStream, TextWriter, etc.
using System.Linq; // Nécessaire pour les méthodes de collection (Linq)
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GestionBibliotheque
{
    public class Bibliotheque
    {
        // Version du format de sauvegarde, vérifiée au chargement.
        public const int VersionFormat = 1;

        private static readonly JsonSerializerOptions OptionsJson = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            // Accents et guillemets écrits tels quels dans le fichier : ce JSON
            // n'est jamais inséré dans une page HTML.
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            // Le champ « type » peut être n'importe où dans un fichier modifié à la main.
            AllowOutOfOrderMetadataProperties = true,
            // Un titre null ou un champ manquant est une erreur, pas une valeur par défaut.
            RespectNullableAnnotations = true,
            RespectRequiredConstructorParameters = true,
        };

        // Collection de documents
        private readonly List<Document> documents = new();
        private readonly TextWriter sortie;

        public Bibliotheque(TextWriter? sortie = null)
        {
            this.sortie = sortie ?? Console.Out;
        }

        public IReadOnlyList<Document> Documents => documents.AsReadOnly();

        // --- PARTIE 1.3 : GESTION DE LA LISTE ---

        public void AjouterDocument(Document d)
        {
            ArgumentNullException.ThrowIfNull(d);
            if (documents.Any(existant => existant.Id == d.Id))
            {
                throw new ArgumentException($"Un document avec l'ID {d.Id} existe déjà.");
            }

            documents.Add(d);
            sortie.WriteLine("✅ Document ajouté avec succès.");
        }

        public void SupprimerDocument(Guid id)
        {
            var doc = documents.FirstOrDefault(d => d.Id == id);
            if (doc == null)
            {
                // PARTIE 2.1 : Lever une exception personnalisée
                throw new DocumentNonTrouveException($"Impossible de supprimer : Le document avec l'ID {id} n'existe pas.");
            }
            documents.Remove(doc);
            sortie.WriteLine("🗑️ Document supprimé.");
        }

        public IReadOnlyList<Document> Rechercher(string motCle)
        {
            if (string.IsNullOrWhiteSpace(motCle))
            {
                throw new ArgumentException("Le mot-clé de recherche ne peut pas être vide.");
            }

            // Recherche insensible à la casse dans le Titre ou l'Auteur
            string recherche = motCle.Trim();
            var resultats = documents.Where(d =>
                d.Titre.Contains(recherche, StringComparison.OrdinalIgnoreCase) ||
                d.Auteur.Contains(recherche, StringComparison.OrdinalIgnoreCase)).ToList();

            if (resultats.Count == 0)
            {
                // PARTIE 2.1 : Lever une exception personnalisée
                throw new DocumentNonTrouveException($"Aucun document trouvé pour le mot-clé : {recherche}");
            }

            sortie.WriteLine($"\n--- {resultats.Count} document(s) trouvé(s) ---");
            foreach (var doc in resultats)
            {
                doc.AfficherDetails(sortie); // Utilisation du polymorphisme
            }

            return resultats;
        }

        public void AfficherTous()
        {
            if (documents.Count == 0)
            {
                sortie.WriteLine("La bibliothèque est vide.");
                return;
            }

            sortie.WriteLine("\n--- Liste complète des documents ---");
            foreach (var doc in documents)
            {
                doc.AfficherDetails(sortie); // Utilisation du polymorphisme
            }
        }

        // --- PARTIE 3.1 : SAUVEGARDE (FLUX DE DONNÉES) ---

        // Sérialisation JSON : un titre peut contenir « ; », des guillemets ou
        // des retours à la ligne sans casser le fichier, et les nombres sont
        // écrits dans un format indépendant de la langue du système.
        public void Sauvegarder(string cheminFichier)
        {
            string cheminComplet = Path.GetFullPath(cheminFichier);
            string dossier = Path.GetDirectoryName(cheminComplet) ?? Directory.GetCurrentDirectory();
            string temporaire = Path.Combine(dossier, $".{Path.GetFileName(cheminComplet)}.{Guid.NewGuid():N}.tmp");

            try
            {
                // PARTIE 3.3 : Utilisation du bloc 'using' pour garantir la libération du flux
                using (FileStream fs = new FileStream(temporaire, FileMode.CreateNew, FileAccess.Write))
                {
                    JsonSerializer.Serialize(fs, new FichierSauvegarde(VersionFormat, new List<Document?>(documents)), OptionsJson);
                }

                // Remplacement en une étape : une sauvegarde interrompue ne laisse
                // jamais un fichier à moitié écrit à la place de l'ancien.
                File.Move(temporaire, cheminComplet, overwrite: true);
            }
            finally
            {
                if (File.Exists(temporaire))
                {
                    File.Delete(temporaire);
                }
            }

            sortie.WriteLine($"💾 Sauvegarde réussie dans {cheminFichier} ({documents.Count} documents)");
        }

        // --- PARTIE 3.2 : CHARGEMENT (FLUX DE DONNÉES) ---

        // Chargement atomique : le fichier est entièrement lu et validé avant de
        // remplacer la liste. En cas d'erreur, la bibliothèque reste inchangée.
        public void Charger(string cheminFichier)
        {
            // Gérer le fichier introuvable (rattrapé par le try/catch du menu)
            if (!File.Exists(cheminFichier))
            {
                throw new FileNotFoundException($"Le fichier de sauvegarde '{cheminFichier}' est introuvable.");
            }

            List<Document> charges;
            try
            {
                // PARTIE 3.3 : Utilisation du bloc 'using'
                using (FileStream fs = new FileStream(cheminFichier, FileMode.Open, FileAccess.Read))
                {
                    var fichier = JsonSerializer.Deserialize<FichierSauvegarde>(fs, OptionsJson)
                        ?? throw new InvalidDataException("Le fichier de sauvegarde est vide.");
                    charges = Valider(fichier);
                }
            }
            // PARTIE 2.2 : format de fichier incorrect (JSON invalide, type inconnu…)
            catch (JsonException ex)
            {
                throw new InvalidDataException($"Fichier de sauvegarde illisible : {ex.Message}", ex);
            }
            catch (NotSupportedException ex)
            {
                throw new InvalidDataException($"Fichier de sauvegarde illisible : {ex.Message}", ex);
            }
            // Valeur refusée par les validations des documents (année, pages…)
            catch (ArgumentException ex)
            {
                throw new InvalidDataException($"Donnée invalide dans le fichier de sauvegarde : {ex.Message}", ex);
            }

            documents.Clear();
            documents.AddRange(charges);
            sortie.WriteLine($"🔄 Chargement terminé. {documents.Count} documents chargés.");
        }

        private static List<Document> Valider(FichierSauvegarde fichier)
        {
            if (fichier.Version != VersionFormat)
            {
                throw new InvalidDataException(
                    $"Version de fichier non prise en charge : {fichier.Version} (attendue : {VersionFormat}).");
            }

            var charges = new List<Document>();
            var ids = new HashSet<Guid>();
            foreach (var document in fichier.Documents)
            {
                if (document is null)
                {
                    throw new InvalidDataException("Le fichier de sauvegarde contient un document vide.");
                }
                if (!ids.Add(document.Id))
                {
                    throw new InvalidDataException($"ID en double dans le fichier de sauvegarde : {document.Id}.");
                }
                charges.Add(document);
            }

            return charges;
        }

        // Contenu du fichier : { "version": 1, "documents": [ { "type": "LIVRE", ... } ] }
        private sealed record FichierSauvegarde(
            [property: JsonPropertyName("version")] int Version,
            [property: JsonPropertyName("documents")] List<Document?> Documents);
    }
}
