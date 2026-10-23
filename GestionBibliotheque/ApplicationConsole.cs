using System;
using System.Globalization;
using System.IO; // Nécessaire pour IOException, TextReader, TextWriter

namespace GestionBibliotheque
{
    // Menu interactif. L'entrée et la sortie sont injectées (Console.In et
    // Console.Out dans le programme, des chaînes dans les tests).
    public sealed class ApplicationConsole
    {
        private readonly TextReader entree;
        private readonly TextWriter sortie;
        private readonly string fichierSauvegarde;
        private readonly bool couleurs;

        public ApplicationConsole(TextReader entree, TextWriter sortie, string fichierSauvegarde, bool couleurs = false)
        {
            this.entree = entree;
            this.sortie = sortie;
            this.fichierSauvegarde = fichierSauvegarde;
            this.couleurs = couleurs;
            Bibliotheque = new Bibliotheque(sortie);
        }

        public Bibliotheque Bibliotheque { get; }

        // PARTIE 4 : Programme principal
        public void Executer()
        {
            bool continuer = true;
            sortie.WriteLine("Bienvenue dans le système de gestion de bibliothèque !");

            while (continuer)
            {
                AfficherMenu();

                // PARTIE 2 : Gestion des erreurs (try/catch global)
                try
                {
                    string choix = LireLigne().Trim();
                    switch (choix)
                    {
                        case "1":
                            AjouterDocumentMenu();
                            break;
                        case "2":
                            Bibliotheque.AfficherTous();
                            break;
                        case "3":
                            RechercherMenu();
                            break;
                        case "4":
                            SupprimerDocumentMenu();
                            break;
                        case "5":
                            Bibliotheque.Sauvegarder(fichierSauvegarde);
                            break;
                        case "6":
                            Bibliotheque.Charger(fichierSauvegarde);
                            break;
                        case "7":
                            continuer = false;
                            break;
                        default:
                            sortie.WriteLine("Choix invalide. Veuillez réessayer.");
                            break;
                    }
                }
                // Fin de l'entrée (Ctrl+D, Ctrl+Z puis Entrée, fichier redirigé
                // terminé) : on quitte au lieu de boucler indéfiniment.
                catch (FinDeSaisieException)
                {
                    sortie.WriteLine();
                    sortie.WriteLine("Fin de l'entrée détectée.");
                    continuer = false;
                }
                // Attrape l'exception personnalisée (DocumentNonTrouveException)
                catch (DocumentNonTrouveException ex)
                {
                    AfficherErreur($"[ATTENTION] Opération impossible : {ex.Message}");
                }
                // Attrape les valeurs refusées par les validations des documents
                catch (ArgumentException ex)
                {
                    AfficherErreur($"[DONNÉE INVALIDE] {ex.Message}");
                }
                // Fichier de sauvegarde invalide : la bibliothèque n'a pas été modifiée
                catch (InvalidDataException ex)
                {
                    AfficherErreur($"[FICHIER INVALIDE] {ex.Message} La bibliothèque n'a pas été modifiée.");
                }
                // Attrape les erreurs d'accès au fichier (IOException) comme fichier introuvable
                catch (IOException ex)
                {
                    AfficherErreur($"[ERREUR I/O] Erreur d'accès au fichier : {ex.Message}");
                }
                catch (UnauthorizedAccessException ex)
                {
                    AfficherErreur($"[ERREUR I/O] Accès refusé : {ex.Message}");
                }
                // PARTIE 2.3 : pas de 'finally' nécessaire ici, les blocs 'using'
                // de Bibliotheque libèrent déjà les flux.
            }

            sortie.WriteLine("Fermeture de l'application. Au revoir.");
        }

        // --- Méthodes d'interface utilisateur ---

        private void AfficherMenu()
        {
            sortie.WriteLine("\n------------------------------------");
            sortie.WriteLine("MENU PRINCIPAL");
            sortie.WriteLine("------------------------------------");
            sortie.WriteLine("1. Ajouter un document");
            sortie.WriteLine("2. Afficher tous les documents");
            sortie.WriteLine("3. Rechercher par mot-clé");
            sortie.WriteLine("4. Supprimer un document");
            sortie.WriteLine("5. Sauvegarder dans un fichier");
            sortie.WriteLine("6. Charger depuis un fichier");
            sortie.WriteLine("7. Quitter");
            sortie.WriteLine("------------------------------------");
            sortie.Write("Votre choix : ");
        }

        private void AfficherErreur(string message)
        {
            if (couleurs)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            sortie.WriteLine($"\n*** ERREUR ***\n{message}");
            if (couleurs)
            {
                Console.ResetColor();
            }
        }

        private void AjouterDocumentMenu()
        {
            sortie.WriteLine("\n--- AJOUT DOCUMENT ---");
            sortie.WriteLine("Type de document ? (1: Livre, 2: Magazine, 3: PDF)");
            string type = Demander("Type : ").Trim();
            if (type is not ("1" or "2" or "3"))
            {
                sortie.WriteLine("Type invalide. Opération annulée.");
                return;
            }

            string titre = DemanderTexte("Titre : ", Document.LongueurMaxTitre);
            string auteur = DemanderTexte("Auteur : ", Document.LongueurMaxAuteur);
            int annee = DemanderEntier("Année : ", Document.AnneeMinimale, Document.AnneeMaximale);

            Document document = type switch
            {
                "1" => new Livre(titre, auteur, annee,
                    DemanderEntier("Nombre de pages : ", 1, Livre.PagesMaximum)),
                "2" => new Magazine(titre, auteur, annee,
                    DemanderEntier("Numéro : ", 1, Magazine.NumeroMaximum)),
                _ => new DocumentPDF(titre, auteur, annee,
                    DemanderTaille("Taille (Mo) : ")),
            };
            Bibliotheque.AjouterDocument(document);
        }

        private void RechercherMenu()
        {
            string motCle = DemanderTexte("Entrez un mot-clé (titre ou auteur) : ", Document.LongueurMaxTitre);
            Bibliotheque.Rechercher(motCle);
        }

        private void SupprimerDocumentMenu()
        {
            string idStr = Demander("Entrez l'ID du document à supprimer (copier/coller l'ID complet) : ");

            if (Guid.TryParse(idStr.Trim(), out Guid id))
            {
                // Si le Guid n'est pas trouvé, SupprimerDocument lèvera DocumentNonTrouveException
                Bibliotheque.SupprimerDocument(id);
            }
            else
            {
                // Gère l'erreur de saisie d'un GUID mal formaté
                AfficherErreur("Format d'ID invalide. Assurez-vous d'avoir copié le Guid complet.");
            }
        }

        // --- Lecture des saisies : on redemande tant que la valeur est invalide ---

        private string LireLigne() => entree.ReadLine() ?? throw new FinDeSaisieException();

        private string Demander(string invite)
        {
            sortie.Write(invite);
            return LireLigne();
        }

        private string DemanderTexte(string invite, int longueurMax)
        {
            while (true)
            {
                string valeur = Demander(invite).Trim();
                if (valeur.Length > 0 && valeur.Length <= longueurMax)
                {
                    return valeur;
                }
                sortie.WriteLine($"Ce champ est obligatoire ({longueurMax} caractères maximum).");
            }
        }

        private int DemanderEntier(string invite, int min, int max)
        {
            while (true)
            {
                string valeur = Demander(invite).Trim();
                if (int.TryParse(valeur, NumberStyles.Integer, CultureInfo.InvariantCulture, out int nombre)
                    && nombre >= min && nombre <= max)
                {
                    return nombre;
                }
                sortie.WriteLine($"Veuillez entrer un nombre entier entre {min} et {max}.");
            }
        }

        private double DemanderTaille(string invite)
        {
            while (true)
            {
                // « 2,5 » et « 2.5 » sont acceptés, quelle que soit la langue du système.
                string valeur = Demander(invite).Trim().Replace(',', '.');
                if (double.TryParse(valeur, NumberStyles.Float, CultureInfo.InvariantCulture, out double taille)
                    && double.IsFinite(taille) && taille > 0 && taille <= DocumentPDF.TailleMaximaleMo)
                {
                    return taille;
                }
                sortie.WriteLine(
                    $"Veuillez entrer une taille positive (ex. 2.5), au plus {DocumentPDF.TailleMaximaleMo.ToString(CultureInfo.InvariantCulture)} Mo.");
            }
        }

        private sealed class FinDeSaisieException : Exception
        {
        }
    }
}
