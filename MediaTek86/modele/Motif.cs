using System;

namespace MediaTek86.modele
{
    /// <summary>
    /// Classe métier représentant un motif d'absence
    /// </summary>
    public class Motif
    {
        private int idmotif;
        private string libelle;

        /// <summary>
        /// Initialise une instance de Motif
        /// </summary>
        /// <param name="idmotif">ID du motif</param>
        /// <param name="libelle">Libellé du motif</param>
        public Motif(int idmotif, string libelle)
        {
            this.idmotif = idmotif;
            this.libelle = libelle;
        }

        public int Idmotif { get => idmotif; }
        public string Libelle { get => libelle; }

        /// <summary>
        /// Méthode ToString surchargée pour l'affichage dans les ComboBox
        /// </summary>
        /// <returns>Le libellé du motif</returns>
        public override string ToString()
        {
            return libelle;
        }
    }
}
