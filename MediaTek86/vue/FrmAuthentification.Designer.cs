namespace MediaTek86.vue
{
    partial class FrmAuthentification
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
            lblLogin = new Label();
            txtLogin = new TextBox();
            lblPwd = new Label();
            txtPwd = new TextBox();
            btnSeConnecter = new Button();
            SuspendLayout();
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(40, 40);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(67, 15);
            lblLogin.TabIndex = 0;
            lblLogin.Text = "Identifiant :";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(120, 37);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(150, 23);
            txtLogin.TabIndex = 1;
            // 
            // lblPwd
            // 
            lblPwd.AutoSize = true;
            lblPwd.Location = new Point(23, 80);
            lblPwd.Name = "lblPwd";
            lblPwd.Size = new Size(83, 15);
            lblPwd.TabIndex = 2;
            lblPwd.Text = "Mot de passe :";
            // 
            // txtPwd
            // 
            txtPwd.Location = new Point(120, 77);
            txtPwd.Name = "txtPwd";
            txtPwd.PasswordChar = '*';
            txtPwd.Size = new Size(150, 23);
            txtPwd.TabIndex = 3;
            // 
            // btnSeConnecter
            // 
            btnSeConnecter.Location = new Point(23, 127);
            btnSeConnecter.Name = "btnSeConnecter";
            btnSeConnecter.Size = new Size(247, 30);
            btnSeConnecter.TabIndex = 4;
            btnSeConnecter.Text = "Se connecter";
            btnSeConnecter.UseVisualStyleBackColor = true;
            btnSeConnecter.Click += btnSeConnecter_Click;
            // 
            // FrmAuthentification
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 190);
            Controls.Add(btnSeConnecter);
            Controls.Add(txtPwd);
            Controls.Add(lblPwd);
            Controls.Add(txtLogin);
            Controls.Add(lblLogin);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmAuthentification";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Connexion MediaTek86";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPwd;
        private System.Windows.Forms.TextBox txtPwd;
        private System.Windows.Forms.Button btnSeConnecter;
    }
}
