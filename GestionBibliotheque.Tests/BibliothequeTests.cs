namespace GestionBibliotheque.Tests;

public class BibliothequeTests
{
    private readonly StringWriter sortie = new();
    private readonly Bibliotheque bibliotheque;

    public BibliothequeTests()
    {
        bibliotheque = new Bibliotheque(sortie);
    }

    [Fact]
    public void Ajouter_puis_afficher_tous_les_documents()
    {
        bibliotheque.AjouterDocument(new Livre("Le Petit Prince", "Saint-Exupéry", 1943, 96));
        bibliotheque.AjouterDocument(new Magazine("Science & Vie", "Rédaction", 2024, 1280));

        bibliotheque.AfficherTous();

        Assert.Equal(2, bibliotheque.Documents.Count);
        string texte = sortie.ToString();
        Assert.Contains("[LIVRE] Le Petit Prince", texte);
        Assert.Contains("[MAGAZINE] Science & Vie", texte);
    }

    [Fact]
    public void Afficher_une_bibliotheque_vide()
    {
        bibliotheque.AfficherTous();
        Assert.Contains("La bibliothèque est vide.", sortie.ToString());
    }

    [Fact]
    public void Un_document_deja_present_est_refuse()
    {
        var livre = new Livre("Titre", "Auteur", 2020, 100);
        bibliotheque.AjouterDocument(livre);

        Assert.Throws<ArgumentException>(() => bibliotheque.AjouterDocument(livre));
        Assert.Throws<ArgumentNullException>(() => bibliotheque.AjouterDocument(null!));
        Assert.Single(bibliotheque.Documents);
    }

    [Fact]
    public void Supprimer_un_document()
    {
        var livre = new Livre("Titre", "Auteur", 2020, 100);
        bibliotheque.AjouterDocument(livre);

        bibliotheque.SupprimerDocument(livre.Id);

        Assert.Empty(bibliotheque.Documents);
    }

    [Fact]
    public void Supprimer_un_id_inconnu_leve_l_exception_personnalisee()
    {
        var exception = Assert.Throws<DocumentNonTrouveException>(
            () => bibliotheque.SupprimerDocument(Guid.NewGuid()));
        Assert.Contains("n'existe pas", exception.Message);
    }

    [Fact]
    public void Rechercher_dans_le_titre_et_l_auteur_sans_tenir_compte_de_la_casse()
    {
        bibliotheque.AjouterDocument(new Livre("Programmer en C#", "Gérard Leblanc", 2020, 900));
        bibliotheque.AjouterDocument(new DocumentPDF("Guide .NET", "Microsoft", 2025, 3));
        bibliotheque.AjouterDocument(new Magazine("Linux Pratique", "Rédaction", 2024, 140));

        Assert.Single(bibliotheque.Rechercher("c#"));
        Assert.Single(bibliotheque.Rechercher("MICROSOFT"));
        Assert.Equal(2, bibliotheque.Rechercher("pr").Count); // « Programmer », « Pratique »
    }

    [Fact]
    public void Rechercher_sans_resultat_ou_avec_un_mot_cle_vide()
    {
        bibliotheque.AjouterDocument(new Livre("Titre", "Auteur", 2020, 100));

        Assert.Throws<DocumentNonTrouveException>(() => bibliotheque.Rechercher("introuvable"));
        Assert.Throws<ArgumentException>(() => bibliotheque.Rechercher("   "));
    }
}
