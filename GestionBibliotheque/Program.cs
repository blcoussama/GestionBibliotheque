using System;
using System.IO; // Nécessaire pour IOException

namespace GestionBibliotheque
{
    class Program
    {
        // Nom du fichier de sauvegarde
        private const string FICHIER_SAUVEGARDE = "bibliotheque.json";

        static void Main(string[] args)
        {
            // PARTIE 4 : Programme principal
            Bibliotheque bibliotheque = new Bibliotheque();
            bool continuer = true;

            Console.WriteLine("Bienvenue dans le système de gestion de bibliothèque !");

            while (continuer)
            {
                AfficherMenu();
                string choix = Console.ReadLine() ?? string.Empty; // S'assure que 'choix' n'est jamais null

                // PARTIE 2 : Gestion des erreurs (try/catch global)
                try
                {
                    switch (choix)
                    {
                        case "1":
                            AjouterDocumentMenu(bibliotheque);
                            break;
                        case "2":
                            bibliotheque.AfficherTous();
                            break;
                        case "3":
                            Console.Write("Entrez un mot-clé (titre ou auteur) : ");
                            string motCle = Console.ReadLine() ?? string.Empty;
                            bibliotheque.Rechercher(motCle);
                            break;
                        case "4":
                            SupprimerDocumentMenu(bibliotheque);
                            break;
                        case "5":
                            bibliotheque.Sauvegarder(FICHIER_SAUVEGARDE);
                            break;
                        case "6":
                            bibliotheque.Charger(FICHIER_SAUVEGARDE);
                            break;
                        case "7":
                            continuer = false;
                            break;
                        default:
                            Console.WriteLine("Choix invalide. Veuillez réessayer.");
                            break;
                    }
                }
                // Attrape l'exception personnalisée (DocumentNonTrouveException)
                catch (DocumentNonTrouveException ex)
                {
                    AfficherErreur($"[ATTENTION] Opération impossible : {ex.Message}");
                }
                // Attrape les valeurs refusées par les validations (titre vide, année hors limites…)
                catch (ArgumentException ex)
                {
                    AfficherErreur($"[DONNÉE INVALIDE] {ex.Message}");
                }
                // Fichier de sauvegarde invalide : la bibliothèque n'a pas été modifiée
                catch (InvalidDataException ex)
                {
                    AfficherErreur($"[FICHIER INVALIDE] {ex.Message} La bibliothèque n'a pas été modifiée.");
                }
                // Attrape les erreurs d'accès au fichier (IOExceptions) comme fichier introuvable
                catch (IOException ex)
                {
                    AfficherErreur($"[ERREUR I/O] Erreur d'accès au fichier : {ex.Message}");
                }
                // Attrape les erreurs de conversion (ex: texte au lieu de nombre)
                catch (FormatException ex)
                {
                    AfficherErreur($"[ERREUR DE SAISIE] Format de donnée incorrect. Veuillez entrer des nombres pour les années ou les tailles. Détail : {ex.Message}");
                }
                // Attrape toutes les autres erreurs non prévues
                catch (Exception ex)
                {
                    AfficherErreur($"[ERREUR INCONNUE] Le programme a rencontré une erreur : {ex.Message}");
                }
                // PARTIE 2.3 : Le 'finally' est optionnel ici car 'using' gère les streams.
                // try/catch/finally est utilisé de manière appropriée.
            }

            Console.WriteLine("Fermeture de l'application. Au revoir.");
        }

        // --- Méthodes d'interface utilisateur ---

        static void AfficherMenu()
        {
            Console.WriteLine("\n------------------------------------");
            Console.WriteLine("MENU PRINCIPAL");
            Console.WriteLine("------------------------------------");
            Console.WriteLine("1. Ajouter un document");
            Console.WriteLine("2. Afficher tous les documents");
            Console.WriteLine("3. Rechercher par mot-clé");
            Console.WriteLine("4. Supprimer un document");
            Console.WriteLine("5. Sauvegarder dans un fichier");
            Console.WriteLine("6. Charger depuis un fichier");
            Console.WriteLine("7. Quitter");
            Console.WriteLine("------------------------------------");
            Console.Write("Votre choix : ");
        }

        static void AfficherErreur(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n*** ERREUR ***\n{message}");
            Console.ResetColor();
        }

        static void AjouterDocumentMenu(Bibliotheque biblio)
        {
            Console.WriteLine("\n--- AJOUT DOCUMENT ---");
            Console.WriteLine("Type de document ? (1: Livre, 2: Magazine, 3: PDF)");
            Console.Write("Type : ");
            string type = Console.ReadLine() ?? string.Empty;

            Console.Write("Titre : ");
            string titre = Console.ReadLine() ?? string.Empty;
            Console.Write("Auteur : ");
            string auteur = Console.ReadLine() ?? string.Empty;
            Console.Write("Année : ");
            string? anneeInput = Console.ReadLine();
            int annee = int.Parse(anneeInput ?? throw new FormatException("L'année ne peut pas être vide."));

            switch (type)
            {
                case "1":
                    Console.Write("Nombre de pages : ");
                    string? pagesInput = Console.ReadLine();
                    int pages = int.Parse(pagesInput ?? throw new FormatException("Le nombre de pages ne peut pas être vide."));
                    biblio.AjouterDocument(new Livre(titre, auteur, annee, pages));
                    break;
                case "2":
                    Console.Write("Numéro : ");
                    string? numInput = Console.ReadLine();
                    int num = int.Parse(numInput ?? throw new FormatException("Le numéro ne peut pas être vide."));
                    biblio.AjouterDocument(new Magazine(titre, auteur, annee, num));
                    break;
                case "3":
                    Console.Write("Taille (Mo) : ");
                    string? tailleInput = Console.ReadLine();
                    double taille = double.Parse(tailleInput ?? throw new FormatException("La taille ne peut pas être vide."));
                    biblio.AjouterDocument(new DocumentPDF(titre, auteur, annee, taille));
                    break;
                default:
                    Console.WriteLine("Type invalide. Opération annulée.");
                    break;
            }
        }

        static void SupprimerDocumentMenu(Bibliotheque biblio)
        {
            Console.Write("Entrez l'ID du document à supprimer (copier/coller l'ID complet) : ");
            string idStr = Console.ReadLine() ?? string.Empty;

            if (Guid.TryParse(idStr, out Guid id))
            {
                // Si le Guid n'est pas trouvé, SupprimerDocument lèvera DocumentNonTr  ouveException
                biblio.SupprimerDocument(id);
            }
            else
            {
                // Gère l'erreur de saisie d'un GUID mal formaté
                AfficherErreur("Format d'ID invalide. Assurez-vous d'avoir copié le Guid complet.");
            }
        }
    }
}