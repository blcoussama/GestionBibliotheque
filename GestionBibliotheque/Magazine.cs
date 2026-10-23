using System;
using System.Text.Json.Serialization;

namespace GestionBibliotheque
{
    public class Magazine : Document
    {
        public const int NumeroMaximum = 100_000;

        private int _numero;

        public int Numero
        {
            get => _numero;
            set => _numero = EntierDansIntervalle(value, "Le numéro", 1, NumeroMaximum);
        }

        public Magazine(string titre, string auteur, int annee, int numero)
            : base(titre, auteur, annee)
        {
            Numero = numero;
        }

        // Constructeur utilisé pour relire un document depuis le fichier JSON.
        [JsonConstructor]
        public Magazine(Guid id, string titre, string auteur, int annee, int numero)
            : base(id, titre, auteur, annee)
        {
            Numero = numero;
        }

        public override string Decrire() =>
            $"[MAGAZINE] {Titre} - {Auteur} ({Annee}) - N°{Numero} (ID: {Id})";
    }
}
