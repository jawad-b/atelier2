using System;

namespace MediaTek86.modele
{
    /// <summary>
    /// Classe métier représentant un service de la médiathèque
    /// </summary>
    public class Service
    {
        private int idservice;
        private string nom;

        /// <summary>
        /// Initialise une instance de Service
        /// </summary>
        /// <param name="idservice">ID du service</param>
        /// <param name="nom">Nom du service</param>
        public Service(int idservice, string nom)
        {
            this.idservice = idservice;
            this.nom = nom;
        }

        public int Idservice { get => idservice; }
        public string Nom { get => nom; }

        /// <summary>
        /// Méthode ToString surchargée pour l'affichage dans les ComboBox
        /// </summary>
        /// <returns>Le nom du service</returns>
        public override string ToString()
        {
            return nom;
        }
    }
}
