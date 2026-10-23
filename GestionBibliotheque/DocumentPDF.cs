using System;
using System.Text.Json.Serialization;
using System.Globalization;

namespace GestionBibliotheque
{
    public class DocumentPDF : Document // Hérite de Document
    {
        public const double TailleMaximaleMo = 100_000;

        private double _tailleEnMo;

        public double TailleEnMo // Propriété spécifique
        {
            get => _tailleEnMo;
            set
            {
                // NaN et l'infini sont refusés en plus des valeurs hors limites.
                if (!double.IsFinite(value) || value <= 0 || value > TailleMaximaleMo)
                {
                    throw new ArgumentException(
                        $"La taille doit être strictement positive et au plus {TailleMaximaleMo.ToString(CultureInfo.InvariantCulture)} Mo.");
                }

                _tailleEnMo = value;
            }
        }

        public DocumentPDF(string titre, string auteur, int annee, double tailleEnMo)
            : base(titre, auteur, annee)
        {
            TailleEnMo = tailleEnMo;
        }

        // Constructeur utilisé pour relire un document depuis le fichier JSON.
        [JsonConstructor]
        public DocumentPDF(Guid id, string titre, string auteur, int annee, double tailleEnMo)
            : base(id, titre, auteur, annee)
        {
            TailleEnMo = tailleEnMo;
        }

        // Format indépendant de la langue du système : « 2.5 Mo ».
        public override string Decrire() => string.Create(
            CultureInfo.InvariantCulture,
            $"[PDF] {Titre} - {Auteur} ({Annee}) - {TailleEnMo:0.##} Mo (ID: {Id})");
    }
}
