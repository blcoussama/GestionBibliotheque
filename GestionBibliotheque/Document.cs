using System;
using System.IO;
using System.Text.Json.Serialization;

namespace GestionBibliotheque
{
    // Abstraction : un « document » générique n'existe pas, seules ses
    // spécialisations (Livre, Magazine, DocumentPDF) peuvent être créées.
    // Les attributs JSON enregistrent le type réel dans le champ « type ».
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(Livre), "LIVRE")]
    [JsonDerivedType(typeof(Magazine), "MAGAZINE")]
    [JsonDerivedType(typeof(DocumentPDF), "PDF")]
    public abstract class Document
    {
        public const int AnneeMinimale = 1;
        public const int LongueurMaxTitre = 200;
        public const int LongueurMaxAuteur = 100;

        private string _titre = string.Empty;
        private string _auteur = string.Empty;
        private int _annee;

        [JsonPropertyOrder(-1)] // champs communs écrits avant les champs spécifiques
        public Guid Id { get; }

        // Encapsulation : chaque propriété valide sa valeur, un document ne peut
        // donc jamais se trouver dans un état incohérent.
        [JsonPropertyOrder(-1)]
        public string Titre
        {
            get => _titre;
            set => _titre = TexteObligatoire(value, "titre", LongueurMaxTitre);
        }

        [JsonPropertyOrder(-1)]
        public string Auteur
        {
            get => _auteur;
            set => _auteur = TexteObligatoire(value, "auteur", LongueurMaxAuteur);
        }

        [JsonPropertyOrder(-1)]
        public int Annee
        {
            get => _annee;
            set => _annee = EntierDansIntervalle(value, "L'année", AnneeMinimale, AnneeMaximale);
        }

        // Une année de publication ne peut pas dépasser l'année prochaine.
        public static int AnneeMaximale => DateTime.Now.Year + 1;

        protected Document(string titre, string auteur, int annee)
            : this(Guid.NewGuid(), titre, auteur, annee)
        {
        }

        protected Document(Guid id, string titre, string auteur, int annee)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("L'identifiant du document ne peut pas être vide.");
            }

            Id = id;
            Titre = titre;
            Auteur = auteur;
            Annee = annee;
        }

        // Polymorphisme : chaque type de document fournit sa propre description.
        public abstract string Decrire();

        public void AfficherDetails() => AfficherDetails(Console.Out);

        public void AfficherDetails(TextWriter sortie) => sortie.WriteLine(Decrire());

        protected static string TexteObligatoire(string? valeur, string nomChamp, int longueurMax)
        {
            if (string.IsNullOrWhiteSpace(valeur))
            {
                throw new ArgumentException($"Le champ {nomChamp} est obligatoire.");
            }

            string texte = valeur.Trim();
            if (texte.Length > longueurMax)
            {
                throw new ArgumentException($"Le champ {nomChamp} ne peut pas dépasser {longueurMax} caractères.");
            }

            return texte;
        }

        protected static int EntierDansIntervalle(int valeur, string libelle, int min, int max)
        {
            if (valeur < min || valeur > max)
            {
                throw new ArgumentException($"{libelle} doit être entre {min} et {max} (valeur reçue : {valeur}).");
            }

            return valeur;
        }
    }
}
