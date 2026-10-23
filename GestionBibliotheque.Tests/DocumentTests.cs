using System.Globalization;

namespace GestionBibliotheque.Tests;

public class DocumentTests
{
    [Fact]
    public void Chaque_type_fournit_sa_propre_description()
    {
        // Polymorphisme : la même méthode appelée sur des Document donne trois formats.
        List<Document> documents =
        [
            new Livre("Clean Code", "Robert C. Martin", 2008, 464),
            new Magazine("Programmez!", "Rédaction", 2024, 262),
            new DocumentPDF("Guide C#", "Microsoft", 2025, 2.5),
        ];

        var descriptions = documents.Select(d => d.Decrire()).ToList();

        Assert.StartsWith("[LIVRE] Clean Code - Robert C. Martin (2008) - 464 pages (ID: ", descriptions[0]);
        Assert.StartsWith("[MAGAZINE] Programmez! - Rédaction (2024) - N°262 (ID: ", descriptions[1]);
        Assert.StartsWith("[PDF] Guide C# - Microsoft (2025) - 2.5 Mo (ID: ", descriptions[2]);
    }

    [Fact]
    public void AfficherDetails_ecrit_la_description_sur_la_sortie_fournie()
    {
        var livre = new Livre("Titre", "Auteur", 2020, 100);
        var sortie = new StringWriter();

        livre.AfficherDetails(sortie);

        Assert.Equal(livre.Decrire() + Environment.NewLine, sortie.ToString());
    }

    [Fact]
    public void Les_textes_sont_nettoyes_et_un_identifiant_unique_est_genere()
    {
        var a = new Livre("  Titre  ", " Auteur ", 2020, 100);
        var b = new Livre("Titre", "Auteur", 2020, 100);

        Assert.Equal("Titre", a.Titre);
        Assert.Equal("Auteur", a.Auteur);
        Assert.NotEqual(Guid.Empty, a.Id);
        Assert.NotEqual(a.Id, b.Id);
    }

    public static TheoryData<Func<Document>> DocumentsInvalides()
    {
        int anneeTropGrande = Document.AnneeMaximale + 1;
        return new TheoryData<Func<Document>>
        {
            () => new Livre("", "Auteur", 2020, 100),
            () => new Livre("   ", "Auteur", 2020, 100),
            () => new Livre("Titre", "", 2020, 100),
            () => new Livre(new string('x', Document.LongueurMaxTitre + 1), "Auteur", 2020, 100),
            () => new Livre("Titre", new string('x', Document.LongueurMaxAuteur + 1), 2020, 100),
            () => new Livre("Titre", "Auteur", 0, 100),
            () => new Livre("Titre", "Auteur", -2020, 100),
            () => new Livre("Titre", "Auteur", anneeTropGrande, 100),
            () => new Livre("Titre", "Auteur", 2020, 0),
            () => new Livre("Titre", "Auteur", 2020, -5),
            () => new Livre("Titre", "Auteur", 2020, Livre.PagesMaximum + 1),
            () => new Magazine("Titre", "Auteur", 2020, 0),
            () => new Magazine("Titre", "Auteur", 2020, -1),
            () => new DocumentPDF("Titre", "Auteur", 2020, 0),
            () => new DocumentPDF("Titre", "Auteur", 2020, -1.5),
            () => new DocumentPDF("Titre", "Auteur", 2020, double.NaN),
            () => new DocumentPDF("Titre", "Auteur", 2020, double.PositiveInfinity),
            () => new DocumentPDF("Titre", "Auteur", 2020, DocumentPDF.TailleMaximaleMo + 1),
            () => new Livre(Guid.Empty, "Titre", "Auteur", 2020, 100),
        };
    }

    [Theory]
    [MemberData(nameof(DocumentsInvalides))]
    public void Une_valeur_invalide_est_refusee_a_la_creation(Func<Document> creer)
    {
        Assert.Throws<ArgumentException>(creer);
    }

    [Fact]
    public void Une_valeur_invalide_est_refusee_par_les_proprietes()
    {
        var livre = new Livre("Titre", "Auteur", 2020, 100);

        Assert.Throws<ArgumentException>(() => livre.NombrePages = -1);
        Assert.Throws<ArgumentException>(() => livre.Annee = 0);
        Assert.Throws<ArgumentException>(() => livre.Titre = " ");

        Assert.Equal(100, livre.NombrePages);
        Assert.Equal(2020, livre.Annee);
        Assert.Equal("Titre", livre.Titre);
    }

    [Fact]
    public void La_taille_d_un_pdf_s_affiche_pareil_quelle_que_soit_la_langue()
    {
        var pdf = new DocumentPDF("Titre", "Auteur", 2020, 2.5);
        var cultureInitiale = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("fr-FR");
            Assert.Contains("2.5 Mo", pdf.Decrire());
        }
        finally
        {
            CultureInfo.CurrentCulture = cultureInitiale;
        }
    }
}
