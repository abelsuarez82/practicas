namespace algoritmosEstacionamientos
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            lbltitulo = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblContraseña = new Label();
            txtContraseña = new TextBox();
            chkMostrar = new CheckBox();
            btnIngresar = new Button();
            lnkOlvido = new LinkLabel();
            lnkRecuperar = new LinkLabel();
            SuspendLayout();
            // 
            // lbltitulo
            // 
            lbltitulo.AutoSize = true;
            lbltitulo.BackColor = Color.Transparent;
            lbltitulo.Font = new Font("Century Gothic", 22.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lbltitulo.ForeColor = Color.Black;
            lbltitulo.Location = new Point(50, 33);
            lbltitulo.Name = "lbltitulo";
            lbltitulo.Size = new Size(813, 46);
            lbltitulo.TabIndex = 5;
            lbltitulo.Text = "\"SISTEMA DE GESTION DE ESTACIONAMIENTO\"";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.BackColor = Color.Transparent;
            lblUsuario.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(157, 421);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(126, 29);
            lblUsuario.TabIndex = 6;
            lblUsuario.Text = "USUARIO:*";
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Century Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuario.Location = new Point(504, 419);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Ingrese el tipo de usuario";
            txtUsuario.Size = new Size(312, 36);
            txtUsuario.TabIndex = 0;
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.BackColor = Color.Transparent;
            lblContraseña.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblContraseña.ForeColor = Color.White;
            lblContraseña.Location = new Point(157, 479);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(181, 29);
            lblContraseña.TabIndex = 7;
            lblContraseña.Text = "CONTRASEÑA:*";
            // 
            // txtContraseña
            // 
            txtContraseña.Font = new Font("Century Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContraseña.Location = new Point(504, 472);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.PasswordChar = '*';
            txtContraseña.PlaceholderText = "Ingrese su contraseña";
            txtContraseña.Size = new Size(312, 36);
            txtContraseña.TabIndex = 1;
            // 
            // chkMostrar
            // 
            chkMostrar.AutoSize = true;
            chkMostrar.BackColor = Color.Transparent;
            chkMostrar.Font = new Font("Century Gothic", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            chkMostrar.ForeColor = Color.White;
            chkMostrar.Location = new Point(157, 532);
            chkMostrar.Name = "chkMostrar";
            chkMostrar.Size = new Size(198, 25);
            chkMostrar.TabIndex = 2;
            chkMostrar.Text = "Mostrar contraseña";
            chkMostrar.UseVisualStyleBackColor = false;
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.DarkOrchid;
            btnIngresar.Cursor = Cursors.Hand;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnIngresar.ForeColor = Color.Transparent;
            btnIngresar.Location = new Point(309, 581);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(308, 59);
            btnIngresar.TabIndex = 3;
            btnIngresar.Text = "INGRESAR";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // lnkOlvido
            // 
            lnkOlvido.AutoSize = true;
            lnkOlvido.Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnkOlvido.Location = new Point(273, 495);
            lnkOlvido.Name = "lnkOlvido";
            lnkOlvido.Size = new Size(0, 22);
            lnkOlvido.TabIndex = 9;
            // 
            // lnkRecuperar
            // 
            lnkRecuperar.AutoSize = true;
            lnkRecuperar.BackColor = Color.Transparent;
            lnkRecuperar.Font = new Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnkRecuperar.ForeColor = Color.White;
            lnkRecuperar.Location = new Point(345, 666);
            lnkRecuperar.Name = "lnkRecuperar";
            lnkRecuperar.Size = new Size(234, 21);
            lnkRecuperar.TabIndex = 4;
            lnkRecuperar.TabStop = true;
            lnkRecuperar.Text = "¿Olvidaste tu contraseña?";
            lnkRecuperar.LinkClicked += lnkRecuperar_LinkClicked;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(896, 713);
            Controls.Add(lnkRecuperar);
            Controls.Add(lnkOlvido);
            Controls.Add(btnIngresar);
            Controls.Add(chkMostrar);
            Controls.Add(txtContraseña);
            Controls.Add(lblContraseña);
            Controls.Add(txtUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(lbltitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbltitulo;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblContraseña;
        private TextBox txtContraseña;
        private CheckBox chkMostrar;
        private Button btnIngresar;
        private LinkLabel lnkOlvido;
        private LinkLabel lnkRecuperar;
    }
}
