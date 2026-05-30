using System;

namespace MediaTek86.modele
{
    /// <summary>
    /// Classe métier représentant un employé (Personnel)
    /// </summary>
    public class Personnel
    {
        private int idpersonnel;
        private string nom;
        private string prenom;
        private string tel;
        private string mail;
        private int idservice;
        private string service;

        /// <summary>
        /// Initialise une instance de Personnel
        /// </summary>
        /// <param name="idpersonnel">L'ID du personnel</param>
        /// <param name="nom">Le nom</param>
        /// <param name="prenom">Le prénom</param>
        /// <param name="tel">Le téléphone</param>
        /// <param name="mail">L'adresse mail</param>
        /// <param name="idservice">L'ID du service auquel il appartient</param>
        /// <param name="service">Le nom du service (pour l'affichage)</param>
        public Personnel(int idpersonnel, string nom, string prenom, string tel, string mail, int idservice, string service)
        {
            this.idpersonnel = idpersonnel;
            this.nom = nom;
            this.prenom = prenom;
            this.tel = tel;
            this.mail = mail;
            this.idservice = idservice;
            this.service = service;
        }

        public int Idpersonnel { get => idpersonnel; }
        public string Nom { get => nom; set => nom = value; }
        public string Prenom { get => prenom; set => prenom = value; }
        public string Tel { get => tel; set => tel = value; }
        public string Mail { get => mail; set => mail = value; }
        public int Idservice { get => idservice; set => idservice = value; }
        public string Service { get => service; }
    }
}
