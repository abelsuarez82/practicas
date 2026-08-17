namespace algoritmosEstacionamientos
{
    partial class frmRecupero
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRecupero));
            lblRecuperar = new Label();
            btnVerificar = new Button();
            btnVolver = new Button();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblestado = new Label();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            btnValidarcodigo = new Button();
            lblNuevacontraseña = new Label();
            txtNuevacontraseña = new TextBox();
            lblConfirmarcontraseña = new Label();
            txtConfirmarcontraseña = new TextBox();
            btnGuardar = new Button();
            SuspendLayout();
            // 
            // lblRecuperar
            // 
            lblRecuperar.AutoSize = true;
            lblRecuperar.BackColor = Color.Transparent;
            lblRecuperar.Font = new Font("Century Gothic", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblRecuperar.ForeColor = Color.Indigo;
            lblRecuperar.Location = new Point(259, 9);
            lblRecuperar.Name = "lblRecuperar";
            lblRecuperar.Size = new Size(409, 38);
            lblRecuperar.TabIndex = 0;
            lblRecuperar.Text = "\"RECUPERAR CONTRASEÑA\"";
            // 
            // btnVerificar
            // 
            btnVerificar.BackColor = Color.DarkOrchid;
            btnVerificar.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnVerificar.ForeColor = Color.White;
            btnVerificar.Location = new Point(300, 146);
            btnVerificar.Name = "btnVerificar";
            btnVerificar.Size = new Size(234, 59);
            btnVerificar.TabIndex = 1;
            btnVerificar.Text = "VERIFICAR";
            btnVerificar.UseVisualStyleBackColor = false;
            btnVerificar.Click += btnVerificar_Click;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.DarkOrchid;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(503, 652);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(224, 67);
            btnVolver.TabIndex = 7;
            btnVolver.Text = "VOLVER";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.BackColor = Color.Transparent;
            lblUsuario.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = Color.Indigo;
            lblUsuario.Location = new Point(201, 93);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(138, 29);
            lblUsuario.TabIndex = 7;
            lblUsuario.Text = "USUARIO:  *";
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsuario.Location = new Point(413, 86);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(208, 36);
            txtUsuario.TabIndex = 0;
            // 
            // lblestado
            // 
            lblestado.AutoSize = true;
            lblestado.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblestado.Location = new Point(201, 209);
            lblestado.Name = "lblestado";
            lblestado.Size = new Size(0, 27);
            lblestado.TabIndex = 9;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.BackColor = Color.Transparent;
            lblCodigo.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblCodigo.ForeColor = Color.Indigo;
            lblCodigo.Location = new Point(201, 308);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(138, 29);
            lblCodigo.TabIndex = 10;
            lblCodigo.Text = "CODIGO:  *";
            // 
            // txtCodigo
            // 
            txtCodigo.Enabled = false;
            txtCodigo.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCodigo.Location = new Point(413, 301);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(208, 36);
            txtCodigo.TabIndex = 2;
            // 
            // btnValidarcodigo
            // 
            btnValidarcodigo.BackColor = Color.DarkOrchid;
            btnValidarcodigo.Enabled = false;
            btnValidarcodigo.FlatAppearance.BorderSize = 0;
            btnValidarcodigo.FlatStyle = FlatStyle.Flat;
            btnValidarcodigo.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnValidarcodigo.ForeColor = Color.White;
            btnValidarcodigo.Location = new Point(300, 370);
            btnValidarcodigo.Name = "btnValidarcodigo";
            btnValidarcodigo.Size = new Size(234, 55);
            btnValidarcodigo.TabIndex = 3;
            btnValidarcodigo.Text = "VALIDAR CODIGO";
            btnValidarcodigo.UseVisualStyleBackColor = false;
            btnValidarcodigo.Click += btnValidarcodigo_Click;
            // 
            // lblNuevacontraseña
            // 
            lblNuevacontraseña.AutoSize = true;
            lblNuevacontraseña.BackColor = Color.Transparent;
            lblNuevacontraseña.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNuevacontraseña.ForeColor = Color.Indigo;
            lblNuevacontraseña.Location = new Point(201, 470);
            lblNuevacontraseña.Name = "lblNuevacontraseña";
            lblNuevacontraseña.Size = new Size(193, 58);
            lblNuevacontraseña.TabIndex = 13;
            lblNuevacontraseña.Text = "NUEVA \r\nCONTRASEÑA:  *";
            // 
            // txtNuevacontraseña
            // 
            txtNuevacontraseña.Enabled = false;
            txtNuevacontraseña.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNuevacontraseña.Location = new Point(413, 492);
            txtNuevacontraseña.Name = "txtNuevacontraseña";
            txtNuevacontraseña.Size = new Size(208, 36);
            txtNuevacontraseña.TabIndex = 4;
            // 
            // lblConfirmarcontraseña
            // 
            lblConfirmarcontraseña.AutoSize = true;
            lblConfirmarcontraseña.BackColor = Color.Transparent;
            lblConfirmarcontraseña.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblConfirmarcontraseña.ForeColor = Color.Indigo;
            lblConfirmarcontraseña.Location = new Point(201, 562);
            lblConfirmarcontraseña.Name = "lblConfirmarcontraseña";
            lblConfirmarcontraseña.Size = new Size(193, 58);
            lblConfirmarcontraseña.TabIndex = 15;
            lblConfirmarcontraseña.Text = "CONFIRMAR \r\nCONTRASEÑA:  *";
            // 
            // txtConfirmarcontraseña
            // 
            txtConfirmarcontraseña.Enabled = false;
            txtConfirmarcontraseña.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtConfirmarcontraseña.Location = new Point(413, 584);
            txtConfirmarcontraseña.Name = "txtConfirmarcontraseña";
            txtConfirmarcontraseña.PasswordChar = '.';
            txtConfirmarcontraseña.Size = new Size(208, 36);
            txtConfirmarcontraseña.TabIndex = 5;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.DarkOrchid;
            btnGuardar.Enabled = false;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(142, 652);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(230, 67);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // frmRecupero
            // 
            AutoScaleDimensions = new SizeF(8F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(835, 743);
            Controls.Add(btnGuardar);
            Controls.Add(txtConfirmarcontraseña);
            Controls.Add(lblConfirmarcontraseña);
            Controls.Add(txtNuevacontraseña);
            Controls.Add(lblNuevacontraseña);
            Controls.Add(btnValidarcodigo);
            Controls.Add(txtCodigo);
            Controls.Add(lblCodigo);
            Controls.Add(lblestado);
            Controls.Add(txtUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(btnVolver);
            Controls.Add(btnVerificar);
            Controls.Add(lblRecuperar);
            Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmRecupero";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " Recupero contraseña";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRecuperar;
        private Button btnVerificar;
        private Button btnVolver;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblestado;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Button btnValidarcodigo;
        private Label lblNuevacontraseña;
        private TextBox txtNuevacontraseña;
        private Label lblConfirmarcontraseña;
        private TextBox txtConfirmarcontraseña;
        private Button btnGuardar;
    }
}