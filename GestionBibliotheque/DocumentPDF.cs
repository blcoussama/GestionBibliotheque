using System;
using System.Collections.Generic;
using System.Text;

namespace GestionBibliotheque
{
    public class DocumentPDF : Document // Hérite de Document
    {
        public double TailleEnMo { get; set; } // Propriété spécifique

        public DocumentPDF(string titre, string auteur, int annee, double taille)
            : base(titre, auteur, annee)
        {
            TailleEnMo = taille;
        }

        public DocumentPDF(Guid id, string titre, string auteur, int annee, double taille)
            : base(id, titre, auteur, annee)
        {
            TailleEnMo = taille;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"[PDF] {Titre} - {Auteur} ({Annee}) - {TailleEnMo} Mo (ID: {Id})");
        }
    }
}
