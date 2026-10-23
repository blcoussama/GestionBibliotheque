using System.Globalization;

namespace GestionBibliotheque.Tests;

public sealed class PersistanceTests : IDisposable
{
    private readonly string dossier = Directory.CreateTempSubdirectory("bibliotheque-tests-").FullName;
    private readonly string fichier;
    private readonly Bibliotheque bibliotheque = new(TextWriter.Null);

    public PersistanceTests()
    {
        fichier = Path.Combine(dossier, "bibliotheque.json");
    }

    public void Dispose() => Directory.Delete(dossier, recursive: true);

    private static Bibliotheque Relire(string chemin)
    {
        var relue = new Bibliotheque(TextWriter.Null);
        relue.Charger(chemin);
        return relue;
    }

    [Fact]
    public void Sauvegarder_puis_charger_conserve_tous_les_documents()
    {
        var livre = new Livre("Programmer en C#; tome 1", "Gérard \"G.\" Leblanc", 2020, 900);
        var magazine = new Magazine("Linux Pratique", "Rédaction;Équipe", 2024, 140);
        var pdf = new DocumentPDF("Notes\nsur deux lignes", "Moi", 2025, 2.75);
        bibliotheque.AjouterDocument(livre);
        bibliotheque.AjouterDocument(magazine);
        bibliotheque.AjouterDocument(pdf);

        bibliotheque.Sauvegarder(fichier);
        var relue = Relire(fichier);

        Assert.Equal(3, relue.Documents.Count);
        var livreRelu = Assert.IsType<Livre>(relue.Documents[0]);
        Assert.Equal(livre.Id, livreRelu.Id);
        Assert.Equal("Programmer en C#; tome 1", livreRelu.Titre);
        Assert.Equal("Gérard \"G.\" Leblanc", livreRelu.Auteur);
        Assert.Equal(900, livreRelu.NombrePages);

        var magazineRelu = Assert.IsType<Magazine>(relue.Documents[1]);
        Assert.Equal("Rédaction;Équipe", magazineRelu.Auteur);
        Assert.Equal(140, magazineRelu.Numero);

        var pdfRelu = Assert.IsType<DocumentPDF>(relue.Documents[2]);
        Assert.Equal("Notes\nsur deux lignes", pdfRelu.Titre);
        Assert.Equal(2.75, pdfRelu.TailleEnMo);
        Assert.Equal(2025, pdfRelu.Annee);
    }

    [Fact]
    public void Un_titre_contenant_un_point_virgule_n_est_plus_perdu()
    {
        // Régression : l'ancien format « TYPE;ID;TITRE;… » découpait ce titre.
        bibliotheque.AjouterDocument(new Livre("C#; la POO en pratique", "Auteur", 2024, 320));

        bibliotheque.Sauvegarder(fichier);

        var relu = Assert.Single(Relire(fichier).Documents);
        Assert.Equal("C#; la POO en pratique", relu.Titre);
    }

    [Fact]
    public void Les_nombres_ne_dependent_pas_de_la_langue_du_systeme()
    {
        bibliotheque.AjouterDocument(new DocumentPDF("Guide", "Auteur", 2024, 2.5));
        var cultureInitiale = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("fr-FR");
            bibliotheque.Sauvegarder(fichier);
            Assert.Contains("\"tailleEnMo\": 2.5", File.ReadAllText(fichier));

            CultureInfo.CurrentCulture = new CultureInfo("en-US");
            var pdf = Assert.IsType<DocumentPDF>(Assert.Single(Relire(fichier).Documents));
            Assert.Equal(2.5, pdf.TailleEnMo);
        }
        finally
        {
            CultureInfo.CurrentCulture = cultureInitiale;
        }
    }

    [Fact]
    public void La_sauvegarde_remplace_l_ancien_fichier_sans_laisser_de_temporaire()
    {
        File.WriteAllText(fichier, "ancien contenu");
        bibliotheque.AjouterDocument(new Livre("Titre", "Auteur", 2020, 100));

        bibliotheque.Sauvegarder(fichier);

        Assert.Equal(["bibliotheque.json"], Directory.GetFiles(dossier).Select(Path.GetFileName));
        Assert.Single(Relire(fichier).Documents);
    }

    [Fact]
    public void Fichier_introuvable()
    {
        bibliotheque.AjouterDocument(new Livre("Titre", "Auteur", 2020, 100));

        Assert.Throws<FileNotFoundException>(() => bibliotheque.Charger(Path.Combine(dossier, "absent.json")));
        Assert.Single(bibliotheque.Documents);
    }

    public static TheoryData<string> FichiersInvalides() => new()
    {
        "pas du JSON",
        "",
        "null",
        """{"version": 1, "documents": [{"type": "BD", "id": "0f8fad5b-d9cb-469f-a165-70867728950e", "titre": "X", "auteur": "Y", "annee": 2020}]}""",
        """{"version": 1, "documents": [{"type": "LIVRE", "id": "0f8fad5b-d9cb-469f-a165-70867728950e", "titre": "X", "auteur": "Y", "annee": 2020, "nombrePages": -3}]}""",
        """{"version": 1, "documents": [{"type": "LIVRE", "id": "0f8fad5b-d9cb-469f-a165-70867728950e", "titre": "X", "auteur": "Y", "annee": 0, "nombrePages": 10}]}""",
        """{"version": 1, "documents": [{"type": "LIVRE", "id": "0f8fad5b-d9cb-469f-a165-70867728950e", "titre": null, "auteur": "Y", "annee": 2020, "nombrePages": 10}]}""",
        """{"version": 1, "documents": [{"type": "LIVRE", "id": "0f8fad5b-d9cb-469f-a165-70867728950e", "auteur": "Y", "annee": 2020, "nombrePages": 10}]}""",
        """{"version": 1, "documents": [{"type": "PDF", "id": "0f8fad5b-d9cb-469f-a165-70867728950e", "titre": "X", "auteur": "Y", "annee": 2020, "tailleEnMo": "2,5"}]}""",
        """{"version": 1, "documents": [null]}""",
        """{"version": 2, "documents": []}""",
        """
        {"version": 1, "documents": [
          {"type": "MAGAZINE", "id": "0f8fad5b-d9cb-469f-a165-70867728950e", "titre": "A", "auteur": "B", "annee": 2020, "numero": 1},
          {"type": "MAGAZINE", "id": "0f8fad5b-d9cb-469f-a165-70867728950e", "titre": "C", "auteur": "D", "annee": 2021, "numero": 2}
        ]}
        """,
    };

    [Theory]
    [MemberData(nameof(FichiersInvalides))]
    public void Un_fichier_invalide_est_refuse_et_la_liste_reste_intacte(string contenu)
    {
        var existant = new Livre("Déjà en mémoire", "Auteur", 2020, 100);
        bibliotheque.AjouterDocument(existant);
        File.WriteAllText(fichier, contenu);

        Assert.Throws<InvalidDataException>(() => bibliotheque.Charger(fichier));

        // Chargement atomique : rien n'a été effacé ni ajouté.
        Assert.Same(existant, Assert.Single(bibliotheque.Documents));
    }

    [Fact]
    public void Un_fichier_modifie_a_la_main_est_accepte_si_le_type_n_est_pas_en_premier()
    {
        File.WriteAllText(fichier, """
            {"documents": [{"titre": "Titre", "auteur": "Auteur", "annee": 2020,
                            "numero": 7, "type": "MAGAZINE", "id": "0f8fad5b-d9cb-469f-a165-70867728950e"}],
             "version": 1}
            """);

        var magazine = Assert.IsType<Magazine>(Assert.Single(Relire(fichier).Documents));
        Assert.Equal(7, magazine.Numero);
    }
}
