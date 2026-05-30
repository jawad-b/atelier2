using System;
using System.Windows.Forms;
using MediaTek86.controleur;

namespace MediaTek86.vue
{
    /// <summary>
    /// Fenêtre d'authentification
    /// </summary>
    /// 

    public partial class FrmAuthentification : Form
    {
        private Controle controle;

        /// <summary>
        /// Initialisation de la fenêtre
        /// </summary>
        /// <param name="controle">Le contrôleur</param>
        /// 

        public FrmAuthentification(Controle controle)
        {
            InitializeComponent();
            this.controle = controle;
        }

        /// <summary>
        /// Clic sur le bouton se connecter
        /// </summary>
        /// 

        private void btnSeConnecter_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtLogin.Text) && !string.IsNullOrEmpty(txtPwd.Text))
            {


                // verification du login via le contrôleur


                if (controle.Authentification(txtLogin.Text, txtPwd.Text))
                {
                    FrmMediaTek86 frm = new FrmMediaTek86(controle);
                    frm.Show();
                    this.Hide();
                }
                else
                {


                    MessageBox.Show("Identifiant ou mot de passe incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            else
            {

                MessageBox.Show("Veuillez saisir un identifiant et un mot de passe.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
    }
}
