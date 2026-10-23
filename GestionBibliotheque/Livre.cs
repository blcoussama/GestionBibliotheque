using System;
using System.Text.Json.Serialization;

namespace GestionBibliotheque
{
    // Héritage : un livre est un document qui possède en plus un nombre de pages.
    public class Livre : Document
    {
        public const int PagesMaximum = 100_000;

        private int _nombrePages;

        public int NombrePages
        {
            get => _nombrePages;
            set => _nombrePages = EntierDansIntervalle(value, "Le nombre de pages", 1, PagesMaximum);
        }

        public Livre(string titre, string auteur, int annee, int nombrePages)
            : base(titre, auteur, annee)
        {
            NombrePages = nombrePages;
        }

        // Constructeur utilisé pour relire un document depuis le fichier JSON.
        [JsonConstructor]
        public Livre(Guid id, string titre, string auteur, int annee, int nombrePages)
            : base(id, titre, auteur, annee)
        {
            NombrePages = nombrePages;
        }

        public override string Decrire() =>
            $"[LIVRE] {Titre} - {Auteur} ({Annee}) - {NombrePages} pages (ID: {Id})";
    }
}
