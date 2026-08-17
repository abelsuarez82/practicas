namespace algoritmosEstacionamientos
{
    partial class frmPrincipalGeneral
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipalGeneral));
            lblTitulo = new Label();
            lblsubtitulo = new Label();
            lblBienvenido = new Label();
            btnEditarperfil = new Button();
            btnCerrarsesion = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Century Gothic", 19.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.Indigo;
            lblTitulo.Location = new Point(158, 51);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(555, 40);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "\"SISTEMA DE ESTACIONAMIENTO\"";
            // 
            // lblsubtitulo
            // 
            lblsubtitulo.AutoSize = true;
            lblsubtitulo.BackColor = Color.Transparent;
            lblsubtitulo.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblsubtitulo.ForeColor = Color.Indigo;
            lblsubtitulo.Location = new Point(334, 109);
            lblsubtitulo.Name = "lblsubtitulo";
            lblsubtitulo.Size = new Size(181, 23);
            lblsubtitulo.TabIndex = 1;
            lblsubtitulo.Text = "PANEL ABONADO";
            // 
            // lblBienvenido
            // 
            lblBienvenido.AutoSize = true;
            lblBienvenido.BackColor = Color.Transparent;
            lblBienvenido.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblBienvenido.ForeColor = Color.Indigo;
            lblBienvenido.Location = new Point(323, 153);
            lblBienvenido.Name = "lblBienvenido";
            lblBienvenido.Size = new Size(203, 34);
            lblBienvenido.TabIndex = 2;
            lblBienvenido.Text = "\"BIENVENIDO\"";
            // 
            // btnEditarperfil
            // 
            btnEditarperfil.BackColor = Color.DarkOrchid;
            btnEditarperfil.FlatAppearance.BorderSize = 0;
            btnEditarperfil.FlatStyle = FlatStyle.Flat;
            btnEditarperfil.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnEditarperfil.ForeColor = Color.White;
            btnEditarperfil.Location = new Point(302, 242);
            btnEditarperfil.Name = "btnEditarperfil";
            btnEditarperfil.Size = new Size(264, 70);
            btnEditarperfil.TabIndex = 0;
            btnEditarperfil.Text = "EDITAR MI PERFIL";
            btnEditarperfil.UseVisualStyleBackColor = false;
            btnEditarperfil.Click += btnEditarperfil_Click;
            // 
            // btnCerrarsesion
            // 
            btnCerrarsesion.BackColor = Color.DarkOrchid;
            btnCerrarsesion.FlatAppearance.BorderSize = 0;
            btnCerrarsesion.FlatStyle = FlatStyle.Flat;
            btnCerrarsesion.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnCerrarsesion.ForeColor = Color.White;
            btnCerrarsesion.Location = new Point(302, 352);
            btnCerrarsesion.Name = "btnCerrarsesion";
            btnCerrarsesion.Size = new Size(264, 66);
            btnCerrarsesion.TabIndex = 1;
            btnCerrarsesion.Text = "CERRAR SESION";
            btnCerrarsesion.UseVisualStyleBackColor = false;
            btnCerrarsesion.Click += btnCerrarsesion_Click;
            // 
            // frmPrincipalGeneral
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 478);
            Controls.Add(btnCerrarsesion);
            Controls.Add(btnEditarperfil);
            Controls.Add(lblBienvenido);
            Controls.Add(lblsubtitulo);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmPrincipalGeneral";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PrincipalGeneral";
            Load += frmPrincipalGeneral_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblsubtitulo;
        private Label lblBienvenido;
        private Button btnEditarperfil;
        private Button btnCerrarsesion;
    }
}