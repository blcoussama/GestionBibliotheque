using System;

namespace GestionBibliotheque
{
    public static class Program
    {
        // Nom du fichier de sauvegarde (peut être remplacé par un argument)
        public const string FichierSauvegardeParDefaut = "bibliotheque.json";

        public static void Main(string[] args)
        {
            string fichier = args.Length > 0 ? args[0] : FichierSauvegardeParDefaut;
            var application = new ApplicationConsole(
                Console.In, Console.Out, fichier, couleurs: !Console.IsOutputRedirected);
            application.Executer();
        }
    }
}
