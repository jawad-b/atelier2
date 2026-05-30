using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MediaTek86.controleur;
using MediaTek86.modele;

namespace MediaTek86.vue
{
    public partial class FrmMediaTek86 : Form
    {
        private Controle controle;
        private BindingSource bdgPersonnels = new BindingSource();
        private BindingSource bdgAbsences = new BindingSource();

        public FrmMediaTek86(Controle controle)
        {
            InitializeComponent();
            this.controle = controle;
            Init();
        }

        private void Init()
        {
            cboService.DataSource = controle.GetLesServices();
            cboMotif.DataSource = controle.GetLesMotifs();

            RemplirListePersonnels();
            dgvPersonnels.DataSource = bdgPersonnels;
            dgvPersonnels.Columns["idpersonnel"].Visible = false;
            dgvPersonnels.Columns["idservice"].Visible = false;
            dgvPersonnels.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            bdgAbsences.DataSource = new List<Absence>();
            dgvAbsences.DataSource = bdgAbsences;
            dgvAbsences.Columns["idabsence"].Visible = false;
            dgvAbsences.Columns["idpersonnel"].Visible = false;
            dgvAbsences.Columns["idmotif"].Visible = false;
            dgvAbsences.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void RemplirListePersonnels()
        {
            List<Personnel> lesPersonnels = controle.GetLesPersonnels();
            bdgPersonnels.DataSource = lesPersonnels;
            bdgPersonnels.ResetBindings(false);
            VidePersonnel();
        }

        private void RemplirListeAbsences(int idperso)
        {
            List<Absence> lesAbsences = controle.GetLesAbsences(idperso);
            bdgAbsences.DataSource = lesAbsences;
            bdgAbsences.ResetBindings(false);
            VideAbsence();
        }

        private void VidePersonnel()
        {
            txtNom.Text = "";
            txtPrenom.Text = "";
            txtTel.Text = "";
            txtMail.Text = "";
            cboService.SelectedIndex = -1;
        }

        private void VideAbsence()
        {
            dtpDebut.Value = DateTime.Now;
            dtpFin.Value = DateTime.Now;
            cboMotif.SelectedIndex = -1;
        }

        private void dgvPersonnels_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPersonnels.SelectedRows.Count > 0)
            {
                Personnel p = (Personnel)bdgPersonnels.List[bdgPersonnels.Position];
                txtNom.Text = p.Nom;
                txtPrenom.Text = p.Prenom;
                txtTel.Text = p.Tel;
                txtMail.Text = p.Mail;
                cboService.SelectedIndex = cboService.FindStringExact(p.Service);
                
                // met a jour la deuxieme grille
                RemplirListeAbsences(p.Idpersonnel);
            }
            else
            {
                VidePersonnel();
                bdgAbsences.DataSource = null; // on vide
            }
        }

        private void dgvAbsences_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAbsences.SelectedRows.Count > 0)
            {
                Absence a = (Absence)bdgAbsences.List[bdgAbsences.Position];
                dtpDebut.Value = a.Datedebut;
                dtpFin.Value = a.Datefin;
                cboMotif.SelectedIndex = cboMotif.FindStringExact(a.Motif);
            }
            else
            {
                VideAbsence();
            }
        }

        private void btnAjouterPersonnel_Click(object sender, EventArgs e)
        {
            if (txtNom.Text != "" && txtPrenom.Text != "") {
                if(cboService.SelectedIndex != -1) {
                    Service s = (Service)cboService.SelectedItem;
                    Personnel p = new Personnel(0, txtNom.Text, txtPrenom.Text, txtTel.Text, txtMail.Text, s.Idservice, s.Nom);
                    controle.AddPersonnel(p);
                    RemplirListePersonnels();
                } else {
                    MessageBox.Show("Faut choisir un service");
                }
            }
            else
            {
                MessageBox.Show("Remplissez le nom et prenom");
            }
        }

        private void btnModifierPersonnel_Click(object sender, EventArgs e)
        {
            if (dgvPersonnels.SelectedRows.Count > 0)
            {
                if (txtNom.Text != "" && txtPrenom.Text != "" && cboService.SelectedIndex != -1)
                {
                    Personnel persoSelec = (Personnel)bdgPersonnels.List[bdgPersonnels.Position];
                    Service s = (Service)cboService.SelectedItem;
                    Personnel p = new Personnel(persoSelec.Idpersonnel, txtNom.Text, txtPrenom.Text, txtTel.Text, txtMail.Text, s.Idservice, s.Nom);
                    controle.UpdatePersonnel(p);
                    RemplirListePersonnels();
                }
                else
                {
                    MessageBox.Show("Champs obligatoires manquants", "Erreur");
                }
            }
            else
            {
                MessageBox.Show("Selectionnez un personnel d'abord");
            }
        }

        private void btnSupprimerPersonnel_Click(object sender, EventArgs e)
        {
            if (dgvPersonnels.SelectedRows.Count > 0)
            {
                Personnel p = (Personnel)bdgPersonnels.List[bdgPersonnels.Position];
                // demande de confirmation
                if (MessageBox.Show("T'es sûr de vouloir supprimer " + p.Nom + " ?", "Confirmer", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    controle.DelPersonnel(p);
                    RemplirListePersonnels();
                }
            }
        }

        private void btnViderPersonnel_Click(object sender, EventArgs e)
        {
            VidePersonnel();
        }

        private void btnAjouterAbsence_Click(object sender, EventArgs e)
        {
            if (dgvPersonnels.SelectedRows.Count > 0)
            {
                if (cboMotif.SelectedIndex != -1)
                {
                    if (dtpDebut.Value <= dtpFin.Value)
                    {
                        Personnel p = (Personnel)bdgPersonnels.List[bdgPersonnels.Position];
                        Motif m = (Motif)cboMotif.SelectedItem;
                        Absence a = new Absence(0, dtpDebut.Value, dtpFin.Value, p.Idpersonnel, m.Idmotif, m.Libelle);
                        
                        bool test = controle.AddAbsence(a);
                        if (test == true)
                        {
                            RemplirListeAbsences(p.Idpersonnel);
                        }
                        else
                        {
                            MessageBox.Show("Impossible ! L'absence chevauche avec une autre.", "Oups");
                        }
                    }
                    else
                    {
                        MessageBox.Show("La date debut doit etre avant la date fin");
                    }
                }
                else
                {
                    MessageBox.Show("Choisis un motif");
                }
            }
        }

        private void btnModifierAbsence_Click(object sender, EventArgs e)
        {
            if (dgvAbsences.SelectedRows.Count > 0)
            {
                if (cboMotif.SelectedIndex != -1)
                {
                    if (dtpDebut.Value <= dtpFin.Value)
                    {
                        Personnel p = (Personnel)bdgPersonnels.List[bdgPersonnels.Position];
                        Absence absSelect = (Absence)bdgAbsences.List[bdgAbsences.Position];
                        Motif m = (Motif)cboMotif.SelectedItem;
                        
                        Absence a = new Absence(absSelect.Idabsence, dtpDebut.Value, dtpFin.Value, p.Idpersonnel, m.Idmotif, m.Libelle);

                        if (controle.UpdateAbsence(a))
                        {
                            RemplirListeAbsences(p.Idpersonnel);
                        }
                        else
                        {
                            MessageBox.Show("Chevauchement de dates !");
                        }
                    }
                }
            }
        }

        private void btnSupprimerAbsence_Click(object sender, EventArgs e)
        {
            if (dgvAbsences.SelectedRows.Count > 0)
            {
                Absence a = (Absence)bdgAbsences.List[bdgAbsences.Position];
                //MessageBox.Show("Test suppr");
                if (MessageBox.Show("Supprimer ?", "Question", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Personnel p = (Personnel)bdgPersonnels.List[bdgPersonnels.Position];
                    controle.DelAbsence(a);
                    RemplirListeAbsences(p.Idpersonnel);
                }
            }
        }

        private void btnViderAbsence_Click(object sender, EventArgs e)
        {
            VideAbsence();
        }

        private void FrmMediaTek86_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); // pour fermer l'appli quand on clique sur la croix
        }
    }
}
