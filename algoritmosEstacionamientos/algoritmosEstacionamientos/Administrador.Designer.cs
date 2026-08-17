namespace algoritmosEstacionamientos
{
    partial class frmAdministrador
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAdministrador));
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblBienvenido = new Label();
            btnRegistrarusuario = new Button();
            btnEditarperfil = new Button();
            btnCerrarsesion = new Button();
            lblgestiondotrosusu = new Label();
            lblSeleccionar = new Label();
            cmbUsuarios = new ComboBox();
            btnEditarusuario = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Century Gothic", 19.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(227, 28);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(555, 40);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "\"SISTEMA DE ESTACIONAMIENTO\"";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.BackColor = Color.Transparent;
            lblSubtitulo.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.DarkViolet;
            lblSubtitulo.Location = new Point(295, 100);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(390, 34);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "PANEL DEL ADMINISTRADOR";
            // 
            // lblBienvenido
            // 
            lblBienvenido.AutoSize = true;
            lblBienvenido.BackColor = Color.Transparent;
            lblBienvenido.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblBienvenido.ForeColor = Color.Indigo;
            lblBienvenido.Location = new Point(382, 148);
            lblBienvenido.Name = "lblBienvenido";
            lblBienvenido.Size = new Size(203, 34);
            lblBienvenido.TabIndex = 2;
            lblBienvenido.Text = "\"BIENVENIDO\"";
            // 
            // btnRegistrarusuario
            // 
            btnRegistrarusuario.BackColor = Color.DarkOrchid;
            btnRegistrarusuario.FlatAppearance.BorderSize = 0;
            btnRegistrarusuario.FlatStyle = FlatStyle.Flat;
            btnRegistrarusuario.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRegistrarusuario.ForeColor = Color.White;
            btnRegistrarusuario.Location = new Point(313, 211);
            btnRegistrarusuario.Name = "btnRegistrarusuario";
            btnRegistrarusuario.Size = new Size(359, 65);
            btnRegistrarusuario.TabIndex = 0;
            btnRegistrarusuario.Text = "REGISTRAR USUARIO";
            btnRegistrarusuario.UseVisualStyleBackColor = false;
            btnRegistrarusuario.Click += btnRegistrarusuario_Click;
            // 
            // btnEditarperfil
            // 
            btnEditarperfil.BackColor = Color.DarkOrchid;
            btnEditarperfil.FlatAppearance.BorderSize = 0;
            btnEditarperfil.FlatStyle = FlatStyle.Flat;
            btnEditarperfil.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnEditarperfil.ForeColor = Color.White;
            btnEditarperfil.Location = new Point(311, 301);
            btnEditarperfil.Name = "btnEditarperfil";
            btnEditarperfil.Size = new Size(361, 64);
            btnEditarperfil.TabIndex = 1;
            btnEditarperfil.Text = "EDITAR PERFIL";
            btnEditarperfil.UseVisualStyleBackColor = false;
            btnEditarperfil.Click += btnEditarperfil_Click;
            // 
            // btnCerrarsesion
            // 
            btnCerrarsesion.BackColor = Color.DarkOrchid;
            btnCerrarsesion.FlatAppearance.BorderSize = 0;
            btnCerrarsesion.FlatStyle = FlatStyle.Flat;
            btnCerrarsesion.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnCerrarsesion.ForeColor = Color.White;
            btnCerrarsesion.Location = new Point(313, 632);
            btnCerrarsesion.Name = "btnCerrarsesion";
            btnCerrarsesion.Size = new Size(359, 63);
            btnCerrarsesion.TabIndex = 4;
            btnCerrarsesion.Text = "CERRAR SESIÓN";
            btnCerrarsesion.UseVisualStyleBackColor = false;
            btnCerrarsesion.Click += btnCerrarsesion_Click;
            // 
            // lblgestiondotrosusu
            // 
            lblgestiondotrosusu.AutoSize = true;
            lblgestiondotrosusu.BackColor = Color.Transparent;
            lblgestiondotrosusu.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblgestiondotrosusu.ForeColor = Color.Indigo;
            lblgestiondotrosusu.Location = new Point(320, 382);
            lblgestiondotrosusu.Name = "lblgestiondotrosusu";
            lblgestiondotrosusu.Size = new Size(352, 29);
            lblgestiondotrosusu.TabIndex = 6;
            lblgestiondotrosusu.Text = "\"GESTION DE OTROS USUARIOS\"";
            // 
            // lblSeleccionar
            // 
            lblSeleccionar.AutoSize = true;
            lblSeleccionar.BackColor = Color.Transparent;
            lblSeleccionar.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSeleccionar.ForeColor = Color.Indigo;
            lblSeleccionar.Location = new Point(253, 455);
            lblSeleccionar.Name = "lblSeleccionar";
            lblSeleccionar.Size = new Size(298, 29);
            lblSeleccionar.TabIndex = 7;
            lblSeleccionar.Text = "SELECCIONAR USUARIO:  *";
            // 
            // cmbUsuarios
            // 
            cmbUsuarios.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            cmbUsuarios.FormattingEnabled = true;
            cmbUsuarios.Location = new Point(561, 452);
            cmbUsuarios.Name = "cmbUsuarios";
            cmbUsuarios.Size = new Size(179, 37);
            cmbUsuarios.TabIndex = 2;
            // 
            // btnEditarusuario
            // 
            btnEditarusuario.BackColor = Color.DarkOrchid;
            btnEditarusuario.FlatAppearance.BorderSize = 0;
            btnEditarusuario.FlatStyle = FlatStyle.Flat;
            btnEditarusuario.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnEditarusuario.ForeColor = Color.White;
            btnEditarusuario.Location = new Point(313, 533);
            btnEditarusuario.Name = "btnEditarusuario";
            btnEditarusuario.Size = new Size(359, 75);
            btnEditarusuario.TabIndex = 3;
            btnEditarusuario.Text = "EDITAR USUARIO SELECCIONADO\r\n";
            btnEditarusuario.UseVisualStyleBackColor = false;
            btnEditarusuario.Click += btnEditarusuario_Click;
            // 
            // frmAdministrador
            // 
            AutoScaleDimensions = new SizeF(8F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(989, 741);
            Controls.Add(btnEditarusuario);
            Controls.Add(cmbUsuarios);
            Controls.Add(lblSeleccionar);
            Controls.Add(lblgestiondotrosusu);
            Controls.Add(btnCerrarsesion);
            Controls.Add(btnEditarperfil);
            Controls.Add(btnRegistrarusuario);
            Controls.Add(lblBienvenido);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "frmAdministrador";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administrador";
            Load += frmAdministrador_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblBienvenido;
        private Button btnRegistrarusuario;
        private Button btnEditarperfil;
        private Button btnCerrarsesion;
        private Label lblgestiondotrosusu;
        private Label lblSeleccionar;
        private ComboBox cmbUsuarios;
        private Button btnEditarusuario;
    }
}