namespace MediaTek86.vue
{
    partial class FrmMediaTek86
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBoxPersonnel = new GroupBox();
            btnViderPersonnel = new Button();
            btnSupprimerPersonnel = new Button();
            btnModifierPersonnel = new Button();
            btnAjouterPersonnel = new Button();
            cboService = new ComboBox();
            lblService = new Label();
            txtMail = new TextBox();
            lblMail = new Label();
            txtTel = new TextBox();
            lblTel = new Label();
            txtPrenom = new TextBox();
            lblPrenom = new Label();
            txtNom = new TextBox();
            lblNom = new Label();
            dgvPersonnels = new DataGridView();
            groupBoxAbsences = new GroupBox();
            btnViderAbsence = new Button();
            btnSupprimerAbsence = new Button();
            btnModifierAbsence = new Button();
            btnAjouterAbsence = new Button();
            cboMotif = new ComboBox();
            lblMotif = new Label();
            lblFin = new Label();
            lblDebut = new Label();
            dtpFin = new DateTimePicker();
            dtpDebut = new DateTimePicker();
            dgvAbsences = new DataGridView();
            groupBoxPersonnel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonnels).BeginInit();
            groupBoxAbsences.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAbsences).BeginInit();
            SuspendLayout();
            // 
            // groupBoxPersonnel
            // 
            groupBoxPersonnel.Controls.Add(btnViderPersonnel);
            groupBoxPersonnel.Controls.Add(btnSupprimerPersonnel);
            groupBoxPersonnel.Controls.Add(btnModifierPersonnel);
            groupBoxPersonnel.Controls.Add(btnAjouterPersonnel);
            groupBoxPersonnel.Controls.Add(cboService);
            groupBoxPersonnel.Controls.Add(lblService);
            groupBoxPersonnel.Controls.Add(txtMail);
            groupBoxPersonnel.Controls.Add(lblMail);
            groupBoxPersonnel.Controls.Add(txtTel);
            groupBoxPersonnel.Controls.Add(lblTel);
            groupBoxPersonnel.Controls.Add(txtPrenom);
            groupBoxPersonnel.Controls.Add(lblPrenom);
            groupBoxPersonnel.Controls.Add(txtNom);
            groupBoxPersonnel.Controls.Add(lblNom);
            groupBoxPersonnel.Controls.Add(dgvPersonnels);
            groupBoxPersonnel.Location = new Point(12, 12);
            groupBoxPersonnel.Name = "groupBoxPersonnel";
            groupBoxPersonnel.Size = new Size(860, 270);
            groupBoxPersonnel.TabIndex = 0;
            groupBoxPersonnel.TabStop = false;
            groupBoxPersonnel.Text = "Gestion du personnel";
            // 
            // btnViderPersonnel
            // 
            btnViderPersonnel.Location = new Point(740, 219);
            btnViderPersonnel.Name = "btnViderPersonnel";
            btnViderPersonnel.Size = new Size(100, 25);
            btnViderPersonnel.TabIndex = 14;
            btnViderPersonnel.Text = "Vider la saisie";
            btnViderPersonnel.UseVisualStyleBackColor = true;
            btnViderPersonnel.Click += btnViderPersonnel_Click;
            // 
            // btnSupprimerPersonnel
            // 
            btnSupprimerPersonnel.Location = new Point(520, 219);
            btnSupprimerPersonnel.Name = "btnSupprimerPersonnel";
            btnSupprimerPersonnel.Size = new Size(100, 25);
            btnSupprimerPersonnel.TabIndex = 13;
            btnSupprimerPersonnel.Text = "Supprimer";
            btnSupprimerPersonnel.UseVisualStyleBackColor = true;
            btnSupprimerPersonnel.Click += btnSupprimerPersonnel_Click;
            // 
            // btnModifierPersonnel
            // 
            btnModifierPersonnel.Location = new Point(520, 185);
            btnModifierPersonnel.Name = "btnModifierPersonnel";
            btnModifierPersonnel.Size = new Size(100, 25);
            btnModifierPersonnel.TabIndex = 12;
            btnModifierPersonnel.Text = "Modifier";
            btnModifierPersonnel.UseVisualStyleBackColor = true;
            btnModifierPersonnel.Click += btnModifierPersonnel_Click;
            // 
            // btnAjouterPersonnel
            // 
            btnAjouterPersonnel.Location = new Point(520, 151);
            btnAjouterPersonnel.Name = "btnAjouterPersonnel";
            btnAjouterPersonnel.Size = new Size(100, 25);
            btnAjouterPersonnel.TabIndex = 11;
            btnAjouterPersonnel.Text = "Ajouter";
            btnAjouterPersonnel.UseVisualStyleBackColor = true;
            btnAjouterPersonnel.Click += btnAjouterPersonnel_Click;
            // 
            // cboService
            // 
            cboService.DropDownStyle = ComboBoxStyle.DropDownList;
            cboService.FormattingEnabled = true;
            cboService.Location = new Point(580, 108);
            cboService.Name = "cboService";
            cboService.Size = new Size(150, 23);
            cboService.TabIndex = 10;
            // 
            // lblService
            // 
            lblService.AutoSize = true;
            lblService.Location = new Point(520, 111);
            lblService.Name = "lblService";
            lblService.Size = new Size(50, 15);
            lblService.TabIndex = 9;
            lblService.Text = "Service :";
            // 
            // txtMail
            // 
            txtMail.Location = new Point(580, 79);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(260, 23);
            txtMail.TabIndex = 8;
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(520, 82);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(36, 15);
            lblMail.TabIndex = 7;
            lblMail.Text = "Mail :";
            // 
            // txtTel
            // 
            txtTel.Location = new Point(580, 50);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(150, 23);
            txtTel.TabIndex = 6;
            // 
            // lblTel
            // 
            lblTel.AutoSize = true;
            lblTel.Location = new Point(520, 53);
            lblTel.Name = "lblTel";
            lblTel.Size = new Size(27, 15);
            lblTel.TabIndex = 5;
            lblTel.Text = "Tel :";
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(740, 22);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(100, 23);
            txtPrenom.TabIndex = 4;
            // 
            // lblPrenom
            // 
            lblPrenom.AutoSize = true;
            lblPrenom.Location = new Point(688, 25);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(55, 15);
            lblPrenom.TabIndex = 3;
            lblPrenom.Text = "Prénom :";
            // 
            // txtNom
            // 
            txtNom.Location = new Point(580, 22);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(100, 23);
            txtNom.TabIndex = 2;
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Location = new Point(520, 25);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(40, 15);
            lblNom.TabIndex = 1;
            lblNom.Text = "Nom :";
            // 
            // dgvPersonnels
            // 
            dgvPersonnels.AllowUserToAddRows = false;
            dgvPersonnels.AllowUserToDeleteRows = false;
            dgvPersonnels.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonnels.Location = new Point(20, 30);
            dgvPersonnels.MultiSelect = false;
            dgvPersonnels.Name = "dgvPersonnels";
            dgvPersonnels.ReadOnly = true;
            dgvPersonnels.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersonnels.Size = new Size(480, 220);
            dgvPersonnels.TabIndex = 0;
            dgvPersonnels.SelectionChanged += dgvPersonnels_SelectionChanged;
            // 
            // groupBoxAbsences
            // 
            groupBoxAbsences.Controls.Add(btnViderAbsence);
            groupBoxAbsences.Controls.Add(btnSupprimerAbsence);
            groupBoxAbsences.Controls.Add(btnModifierAbsence);
            groupBoxAbsences.Controls.Add(btnAjouterAbsence);
            groupBoxAbsences.Controls.Add(cboMotif);
            groupBoxAbsences.Controls.Add(lblMotif);
            groupBoxAbsences.Controls.Add(lblFin);
            groupBoxAbsences.Controls.Add(lblDebut);
            groupBoxAbsences.Controls.Add(dtpFin);
            groupBoxAbsences.Controls.Add(dtpDebut);
            groupBoxAbsences.Controls.Add(dgvAbsences);
            groupBoxAbsences.Location = new Point(12, 300);
            groupBoxAbsences.Name = "groupBoxAbsences";
            groupBoxAbsences.Size = new Size(860, 230);
            groupBoxAbsences.TabIndex = 1;
            groupBoxAbsences.TabStop = false;
            groupBoxAbsences.Text = "Absences du personnel sélectionné";
            // 
            // btnViderAbsence
            // 
            btnViderAbsence.Location = new Point(740, 163);
            btnViderAbsence.Name = "btnViderAbsence";
            btnViderAbsence.Size = new Size(100, 25);
            btnViderAbsence.TabIndex = 22;
            btnViderAbsence.Text = "Vider la saisie";
            btnViderAbsence.UseVisualStyleBackColor = true;
            btnViderAbsence.Click += btnViderAbsence_Click;
            // 
            // btnSupprimerAbsence
            // 
            btnSupprimerAbsence.Location = new Point(520, 163);
            btnSupprimerAbsence.Name = "btnSupprimerAbsence";
            btnSupprimerAbsence.Size = new Size(100, 25);
            btnSupprimerAbsence.TabIndex = 21;
            btnSupprimerAbsence.Text = "Supprimer";
            btnSupprimerAbsence.UseVisualStyleBackColor = true;
            btnSupprimerAbsence.Click += btnSupprimerAbsence_Click;
            // 
            // btnModifierAbsence
            // 
            btnModifierAbsence.Location = new Point(520, 129);
            btnModifierAbsence.Name = "btnModifierAbsence";
            btnModifierAbsence.Size = new Size(100, 25);
            btnModifierAbsence.TabIndex = 20;
            btnModifierAbsence.Text = "Modifier";
            btnModifierAbsence.UseVisualStyleBackColor = true;
            btnModifierAbsence.Click += btnModifierAbsence_Click;
            // 
            // btnAjouterAbsence
            // 
            btnAjouterAbsence.Location = new Point(520, 95);
            btnAjouterAbsence.Name = "btnAjouterAbsence";
            btnAjouterAbsence.Size = new Size(100, 25);
            btnAjouterAbsence.TabIndex = 19;
            btnAjouterAbsence.Text = "Ajouter";
            btnAjouterAbsence.UseVisualStyleBackColor = true;
            btnAjouterAbsence.Click += btnAjouterAbsence_Click;
            // 
            // cboMotif
            // 
            cboMotif.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMotif.FormattingEnabled = true;
            cboMotif.Location = new Point(580, 56);
            cboMotif.Name = "cboMotif";
            cboMotif.Size = new Size(150, 23);
            cboMotif.TabIndex = 18;
            // 
            // lblMotif
            // 
            lblMotif.AutoSize = true;
            lblMotif.Location = new Point(520, 59);
            lblMotif.Name = "lblMotif";
            lblMotif.Size = new Size(42, 15);
            lblMotif.TabIndex = 17;
            lblMotif.Text = "Motif :";
            // 
            // lblFin
            // 
            lblFin.AutoSize = true;
            lblFin.Location = new Point(688, 30);
            lblFin.Name = "lblFin";
            lblFin.Size = new Size(29, 15);
            lblFin.TabIndex = 16;
            lblFin.Text = "Fin :";
            // 
            // lblDebut
            // 
            lblDebut.AutoSize = true;
            lblDebut.Location = new Point(520, 30);
            lblDebut.Name = "lblDebut";
            lblDebut.Size = new Size(45, 15);
            lblDebut.TabIndex = 15;
            lblDebut.Text = "Début :";
            // 
            // dtpFin
            // 
            dtpFin.Format = DateTimePickerFormat.Short;
            dtpFin.Location = new Point(740, 24);
            dtpFin.Name = "dtpFin";
            dtpFin.Size = new Size(100, 23);
            dtpFin.TabIndex = 2;
            // 
            // dtpDebut
            // 
            dtpDebut.Format = DateTimePickerFormat.Short;
            dtpDebut.Location = new Point(580, 24);
            dtpDebut.Name = "dtpDebut";
            dtpDebut.Size = new Size(100, 23);
            dtpDebut.TabIndex = 1;
            // 
            // dgvAbsences
            // 
            dgvAbsences.AllowUserToAddRows = false;
            dgvAbsences.AllowUserToDeleteRows = false;
            dgvAbsences.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAbsences.Location = new Point(20, 30);
            dgvAbsences.MultiSelect = false;
            dgvAbsences.Name = "dgvAbsences";
            dgvAbsences.ReadOnly = true;
            dgvAbsences.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAbsences.Size = new Size(480, 180);
            dgvAbsences.TabIndex = 0;
            dgvAbsences.SelectionChanged += dgvAbsences_SelectionChanged;
            // 
            // FrmMediaTek86
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 541);
            Controls.Add(groupBoxAbsences);
            Controls.Add(groupBoxPersonnel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmMediaTek86";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion MediaTek86";
            FormClosed += FrmMediaTek86_FormClosed;
            groupBoxPersonnel.ResumeLayout(false);
            groupBoxPersonnel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonnels).EndInit();
            groupBoxAbsences.ResumeLayout(false);
            groupBoxAbsences.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAbsences).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxPersonnel;
        private System.Windows.Forms.DataGridView dgvPersonnels;
        private System.Windows.Forms.Button btnViderPersonnel;
        private System.Windows.Forms.Button btnSupprimerPersonnel;
        private System.Windows.Forms.Button btnModifierPersonnel;
        private System.Windows.Forms.Button btnAjouterPersonnel;
        private System.Windows.Forms.ComboBox cboService;
        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.TextBox txtMail;
        private System.Windows.Forms.Label lblMail;
        private System.Windows.Forms.TextBox txtTel;
        private System.Windows.Forms.Label lblTel;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.GroupBox groupBoxAbsences;
        private System.Windows.Forms.Button btnViderAbsence;
        private System.Windows.Forms.Button btnSupprimerAbsence;
        private System.Windows.Forms.Button btnModifierAbsence;
        private System.Windows.Forms.Button btnAjouterAbsence;
        private System.Windows.Forms.ComboBox cboMotif;
        private System.Windows.Forms.Label lblMotif;
        private System.Windows.Forms.Label lblFin;
        private System.Windows.Forms.Label lblDebut;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private System.Windows.Forms.DateTimePicker dtpDebut;
        private System.Windows.Forms.DataGridView dgvAbsences;
    }
}
