using System;

namespace MediaTek86.modele
{
    /// <summary>
    /// Classe métier représentant une absence
    /// </summary>
    public class Absence
    {
        private int idabsence;
        private DateTime datedebut;
        private DateTime datefin;
        private int idpersonnel;
        private int idmotif;
        private string motif;

        /// <summary>
        /// Initialise une instance d'Absence
        /// </summary>
        /// <param name="idabsence">ID de l'absence</param>
        /// <param name="datedebut">Date de début de l'absence</param>
        /// <param name="datefin">Date de fin de l'absence</param>
        /// <param name="idpersonnel">ID du personnel concerné</param>
        /// <param name="idmotif">ID du motif d'absence</param>
        /// <param name="motif">Libellé du motif d'absence (pour l'affichage)</param>
        public Absence(int idabsence, DateTime datedebut, DateTime datefin, int idpersonnel, int idmotif, string motif)
        {
            this.idabsence = idabsence;
            this.datedebut = datedebut;
            this.datefin = datefin;
            this.idpersonnel = idpersonnel;
            this.idmotif = idmotif;
            this.motif = motif;
        }

        public int Idabsence { get => idabsence; }
        public DateTime Datedebut { get => datedebut; set => datedebut = value; }
        public DateTime Datefin { get => datefin; set => datefin = value; }
        public int Idpersonnel { get => idpersonnel; set => idpersonnel = value; }
        public int Idmotif { get => idmotif; set => idmotif = value; }
        public string Motif { get => motif; }
    }
}
