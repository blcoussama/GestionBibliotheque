using System;
using System.Collections.Generic;
using System.Text;

namespace GestionBibliotheque
{
    // L'exception hérite de System.Exception
    public class DocumentNonTrouveException : Exception
    {
        public DocumentNonTrouveException(string message) : base(message)
        {
        }

        public DocumentNonTrouveException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
