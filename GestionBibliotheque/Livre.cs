using System;
using System.Collections.Generic;
using System.Text;

namespace GestionBibliotheque
{
    public class Livre : Document
    {
        public int NombrePages { get; set; }

        public Livre(string titre, string auteur, int annee, int nbPages)
            : base(titre, auteur, annee)
        {
            NombrePages = nbPages;
        }

        public Livre(Guid id, string titre, string auteur, int annee, int nbPages)
            : base(id, titre, auteur, annee)
        {
            NombrePages = nbPages;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"[LIVRE] {Titre} - {Auteur} ({Annee}) - {NombrePages} pages (ID: {Id})");
        }
    }
}
