using System;
using System.Collections.Generic;
using System.IO; // Nécessaire pour FileStream, StreamReader, StreamWriter, etc.
using System.Linq; // Nécessaire pour les méthodes de collection (Linq)

namespace GestionBibliotheque
{
    public class Bibliotheque
    {
        // Collection de documents
        private List<Document> documents;

        public Bibliotheque()
        {
            documents = new List<Document>();
        }

        // --- PARTIE 1.3 : GESTION DE LA LISTE ---

        public void AjouterDocument(Document d)
        {
            documents.Add(d);
            Console.WriteLine("✅ Document ajouté avec succès.");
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
            Console.WriteLine("🗑️ Document supprimé.");
        }

        public void Rechercher(string motCle)
        {
            // Recherche insensible à la casse dans le Titre ou l'Auteur
            var resultats = documents.Where(d =>
                d.Titre.Contains(motCle, StringComparison.OrdinalIgnoreCase) ||
                d.Auteur.Contains(motCle, StringComparison.OrdinalIgnoreCase)).ToList();

            if (resultats.Count == 0)
            {
                // PARTIE 2.1 : Lever une exception personnalisée
                throw new DocumentNonTrouveException($"Aucun document trouvé pour le mot-clé : {motCle}");
            }

            Console.WriteLine($"\n--- {resultats.Count} document(s) trouvé(s) ---");
            foreach (var doc in resultats)
            {
                doc.AfficherDetails(); // Utilisation du polymorphisme
            }
        }

        public void AfficherTous()
        {
            if (documents.Count == 0)
            {
                Console.WriteLine("La bibliothèque est vide.");
                return;
            }

            Console.WriteLine("\n--- Liste complète des documents ---");
            foreach (var doc in documents)
            {
                doc.AfficherDetails(); // Utilisation du polymorphisme
            }
        }

        // --- PARTIE 3.1 : SAUVEGARDE (FLUX DE DONNÉES) ---

        public void Sauvegarder(string cheminFichier)
        {
            // PARTIE 3.3 : Utilisation du bloc 'using' pour garantir la libération des streams
            using (FileStream fs = new FileStream(cheminFichier, FileMode.Create, FileAccess.Write))
            {
                using (StreamWriter sw = new StreamWriter(fs))
                {
                    foreach (var doc in documents)
                    {
                        string ligne = "";
                        // Format CSV simple : TYPE;ID;TITRE;AUTEUR;ANNEE;PROPRIETE_SPECIFIQUE
                        string baseInfo = $"{doc.Id};{doc.Titre};{doc.Auteur};{doc.Annee}";

                        if (doc is Livre l)
                            ligne = $"LIVRE;{baseInfo};{l.NombrePages}";
                        else if (doc is Magazine m)
                            ligne = $"MAGAZINE;{baseInfo};{m.Numero}";
                        else if (doc is DocumentPDF p)
                            ligne = $"PDF;{baseInfo};{p.TailleEnMo}";
                        else
                            continue; // Ignorer les types inconnus

                        sw.WriteLine(ligne);
                    }
                }
            }
            Console.WriteLine($"💾 Sauvegarde réussie dans {cheminFichier}");
        }

        // --- PARTIE 3.2 : CHARGEMENT (FLUX DE DONNÉES) ---

        public void Charger(string cheminFichier)
        {
            // Gérer le fichier introuvable (sera rattrapé par le try/catch du Program.cs si ce n'est pas géré ici)
            if (!File.Exists(cheminFichier))
            {
                throw new FileNotFoundException($"Le fichier de sauvegarde '{cheminFichier}' est introuvable.");
            }

            documents.Clear();
            int ligneCourante = 0;

            // PARTIE 3.3 : Utilisation du bloc 'using'
            using (FileStream fs = new FileStream(cheminFichier, FileMode.Open, FileAccess.Read))
            {
                using (StreamReader sr = new StreamReader(fs))
                {
                    string? ligne;
                    while ((ligne = sr.ReadLine()) != null)
                    {
                        ligneCourante++;
                        try
                        {
                            string[] parties = ligne.Split(';');

                            // Gérer l'erreur de Format de fichier incorrect (PARTIE 2.2)
                            if (parties.Length < 6)
                                throw new FormatException("Ligne incomplète ou format de données incorrect.");

                            // Conversion des parties (peut lever FormatException si mauvaise valeur)
                            string type = parties[0];
                            Guid id = Guid.Parse(parties[1]);
                            string titre = parties[2];
                            string auteur = parties[3];
                            int annee = int.Parse(parties[4]);

                            Document? doc = null;

                            switch (type)
                            {
                                case "LIVRE":
                                    int nbPages = int.Parse(parties[5]);
                                    doc = new Livre(id, titre, auteur, annee, nbPages);
                                    break;
                                case "MAGAZINE":
                                    int numero = int.Parse(parties[5]);
                                    doc = new Magazine(id, titre, auteur, annee, numero);
                                    break;
                                case "PDF":
                                    double taille = double.Parse(parties[5]);
                                    doc = new DocumentPDF(id, titre, auteur, annee, taille);
                                    break;
                                default:
                                    // Gérer l'erreur de type de document inconnu
                                    Console.WriteLine($"⚠️ Type de document inconnu ('{type}') à la ligne {ligneCourante}. Ignoré.");
                                    continue;
                            }

                            if (doc != null) documents.Add(doc);
                        }
                        // FormatException lors du Parse (int.Parse, double.Parse, Guid.Parse)
                        catch (FormatException ex)
                        {
                            Console.WriteLine($"❌ Erreur de format de données à la ligne {ligneCourante}. Détail : {ex.Message}");
                        }
                        // Valeur refusée par les validations des documents
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"❌ Donnée invalide à la ligne {ligneCourante}. Détail : {ex.Message}");
                        }
                        // Les erreurs d'accès (IOException) sont gérées par le try/catch principal dans Program.cs
                    }
                }
            }
            Console.WriteLine($"🔄 Chargement terminé. {documents.Count} documents chargés.");
        }
    }
}