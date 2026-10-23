namespace GestionBibliotheque.Tests;

public sealed class ApplicationConsoleTests : IDisposable
{
    private readonly string dossier = Directory.CreateTempSubdirectory("bibliotheque-console-").FullName;

    public void Dispose() => Directory.Delete(dossier, recursive: true);

    private sealed record Resultat(string Sortie, Bibliotheque Bibliotheque);

    // Exécute le menu avec les lignes données ; échoue si l'application ne
    // s'arrête pas (ancienne boucle infinie en fin d'entrée).
    private Resultat Executer(string? entree, string fichier = "bibliotheque.json")
    {
        var sortie = new StringWriter();
        var application = new ApplicationConsole(
            new StringReader(entree ?? string.Empty), sortie, Path.Combine(dossier, fichier));

        var execution = Task.Run(application.Executer);
        Assert.True(execution.Wait(TimeSpan.FromSeconds(10)), "L'application ne s'est pas arrêtée.");
        return new Resultat(sortie.ToString(), application.Bibliotheque);
    }

    private static string Lignes(params string[] lignes) => string.Join("\n", lignes) + "\n";

    [Fact]
    public void Session_complete_ajout_affichage_sauvegarde_chargement()
    {
        var resultat = Executer(Lignes(
            "1", "1", "Le Petit Prince", "Saint-Exupéry", "1943", "96",
            "1", "3", "Guide; .NET", "Microsoft", "2025", "2,5",
            "2", "5", "6", "7"));

        Assert.Contains("[LIVRE] Le Petit Prince - Saint-Exupéry (1943) - 96 pages", resultat.Sortie);
        Assert.Contains("[PDF] Guide; .NET - Microsoft (2025) - 2.5 Mo", resultat.Sortie);
        Assert.Contains("Sauvegarde réussie", resultat.Sortie);
        Assert.Contains("Chargement terminé. 2 documents chargés.", resultat.Sortie);
        Assert.EndsWith("Fermeture de l'application. Au revoir." + Environment.NewLine, resultat.Sortie);
        Assert.True(File.Exists(Path.Combine(dossier, "bibliotheque.json")));
    }

    [Theory]
    [InlineData("")]                        // entrée vide dès le départ
    [InlineData("2\n")]                     // fin de l'entrée au menu
    [InlineData("1\n1\nTitre\nAuteur\n")]   // fin de l'entrée au milieu d'un ajout
    [InlineData("1\n3\nT\nA\n2020\nabc\n")] // fin pendant une saisie redemandée
    public void La_fin_de_l_entree_termine_l_application(string entree)
    {
        var resultat = Executer(entree);

        Assert.Contains("Fin de l'entrée détectée.", resultat.Sortie);
        Assert.Contains("Au revoir.", resultat.Sortie);
        Assert.Empty(resultat.Bibliotheque.Documents);
    }

    [Fact]
    public void Les_saisies_invalides_sont_redemandees()
    {
        var resultat = Executer(Lignes(
            "1", "1", "", "Titre valide", "Auteur", "abc", "0", "2021", "-4", "zéro", "350", "7"));

        Assert.Contains("Ce champ est obligatoire", resultat.Sortie);
        Assert.Contains("Veuillez entrer un nombre entier entre 1 et", resultat.Sortie);
        var livre = Assert.IsType<Livre>(Assert.Single(resultat.Bibliotheque.Documents));
        Assert.Equal("Titre valide", livre.Titre);
        Assert.Equal(2021, livre.Annee);
        Assert.Equal(350, livre.NombrePages);
    }

    [Fact]
    public void Choix_et_type_invalides()
    {
        var resultat = Executer(Lignes("9", "1", "4", "7"));

        Assert.Contains("Choix invalide. Veuillez réessayer.", resultat.Sortie);
        Assert.Contains("Type invalide. Opération annulée.", resultat.Sortie);
        Assert.Empty(resultat.Bibliotheque.Documents);
    }

    [Fact]
    public void Erreurs_de_recherche_et_de_suppression_affichees()
    {
        var resultat = Executer(Lignes(
            "3", "inconnu",
            "4", "pas-un-guid",
            "4", Guid.NewGuid().ToString(),
            "6",
            "7"));

        Assert.Contains("[ATTENTION] Opération impossible : Aucun document trouvé", resultat.Sortie);
        Assert.Contains("Format d'ID invalide.", resultat.Sortie);
        Assert.Contains("n'existe pas", resultat.Sortie);
        Assert.Contains("[ERREUR I/O]", resultat.Sortie); // fichier pas encore créé
    }

    [Fact]
    public void Charger_un_fichier_invalide_ne_vide_pas_la_bibliotheque()
    {
        File.WriteAllText(Path.Combine(dossier, "corrompu.json"), "{ pas du json");

        var resultat = Executer(Lignes("1", "2", "Magazine", "Rédaction", "2024", "12", "6", "2", "7"),
                                fichier: "corrompu.json");

        Assert.Contains("[FICHIER INVALIDE]", resultat.Sortie);
        Assert.Single(resultat.Bibliotheque.Documents);
        Assert.Contains("[MAGAZINE] Magazine - Rédaction (2024) - N°12", resultat.Sortie);
    }

    [Fact]
    public void Supprimer_un_document_par_son_id()
    {
        var premier = Executer(Lignes("1", "1", "A supprimer", "Auteur", "2020", "10", "5", "7"));
        string id = premier.Bibliotheque.Documents[0].Id.ToString();

        var resultat = Executer(Lignes("6", "4", id, "2", "7"));

        Assert.Contains("Document supprimé.", resultat.Sortie);
        Assert.Empty(resultat.Bibliotheque.Documents);
    }
}
