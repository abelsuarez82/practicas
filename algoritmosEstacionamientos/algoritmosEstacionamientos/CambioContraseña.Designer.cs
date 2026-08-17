namespace algoritmosEstacionamientos
{
    partial class frmCambioContraseña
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCambioContraseña));
            lblInformacion = new Label();
            lblInformacion1 = new Label();
            lblInformacion2 = new Label();
            lblNuevacontraseña = new Label();
            lblConfirmarcontraseña = new Label();
            txtNuevacontraseña = new TextBox();
            txtConfirmarcontraseña = new TextBox();
            chkMostrar = new CheckBox();
            lblMensaje = new Label();
            btnConfirmar = new Button();
            SuspendLayout();
            // 
            // lblInformacion
            // 
            lblInformacion.AutoSize = true;
            lblInformacion.BackColor = Color.Transparent;
            lblInformacion.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblInformacion.ForeColor = Color.Indigo;
            lblInformacion.Location = new Point(226, 49);
            lblInformacion.Name = "lblInformacion";
            lblInformacion.Size = new Size(461, 34);
            lblInformacion.TabIndex = 0;
            lblInformacion.Text = "\"SISTEMA DE ESTACIONAMIENTO\"";
            // 
            // lblInformacion1
            // 
            lblInformacion1.AutoSize = true;
            lblInformacion1.BackColor = Color.Transparent;
            lblInformacion1.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblInformacion1.ForeColor = Color.Indigo;
            lblInformacion1.Location = new Point(231, 93);
            lblInformacion1.Name = "lblInformacion1";
            lblInformacion1.Size = new Size(456, 29);
            lblInformacion1.TabIndex = 1;
            lblInformacion1.Text = "CAMBIO OBLIGATORIO DE CONTRASEÑA";
            // 
            // lblInformacion2
            // 
            lblInformacion2.AutoSize = true;
            lblInformacion2.BackColor = Color.Transparent;
            lblInformacion2.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInformacion2.Location = new Point(244, 151);
            lblInformacion2.Name = "lblInformacion2";
            lblInformacion2.Size = new Size(433, 46);
            lblInformacion2.TabIndex = 2;
            lblInformacion2.Text = "\"Es tu primer inicio de sesion, por seguridad\r\n debes establecer una nueva contraseña \"";
            // 
            // lblNuevacontraseña
            // 
            lblNuevacontraseña.AutoSize = true;
            lblNuevacontraseña.BackColor = Color.Transparent;
            lblNuevacontraseña.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNuevacontraseña.ForeColor = Color.Indigo;
            lblNuevacontraseña.Location = new Point(132, 270);
            lblNuevacontraseña.Name = "lblNuevacontraseña";
            lblNuevacontraseña.Size = new Size(275, 27);
            lblNuevacontraseña.TabIndex = 3;
            lblNuevacontraseña.Text = "NUEVA CONTRASEÑA:  *";
            // 
            // lblConfirmarcontraseña
            // 
            lblConfirmarcontraseña.AutoSize = true;
            lblConfirmarcontraseña.BackColor = Color.Transparent;
            lblConfirmarcontraseña.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirmarcontraseña.ForeColor = Color.Indigo;
            lblConfirmarcontraseña.Location = new Point(132, 331);
            lblConfirmarcontraseña.Name = "lblConfirmarcontraseña";
            lblConfirmarcontraseña.Size = new Size(333, 27);
            lblConfirmarcontraseña.TabIndex = 4;
            lblConfirmarcontraseña.Text = "CONFIRMAR CONTRASEÑA:  *";
            // 
            // txtNuevacontraseña
            // 
            txtNuevacontraseña.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNuevacontraseña.Location = new Point(463, 263);
            txtNuevacontraseña.Name = "txtNuevacontraseña";
            txtNuevacontraseña.PasswordChar = '*';
            txtNuevacontraseña.Size = new Size(200, 38);
            txtNuevacontraseña.TabIndex = 0;
            // 
            // txtConfirmarcontraseña
            // 
            txtConfirmarcontraseña.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmarcontraseña.Location = new Point(463, 323);
            txtConfirmarcontraseña.Name = "txtConfirmarcontraseña";
            txtConfirmarcontraseña.PasswordChar = '*';
            txtConfirmarcontraseña.Size = new Size(200, 38);
            txtConfirmarcontraseña.TabIndex = 1;
            // 
            // chkMostrar
            // 
            chkMostrar.AutoSize = true;
            chkMostrar.BackColor = Color.Transparent;
            chkMostrar.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkMostrar.ForeColor = Color.Indigo;
            chkMostrar.Location = new Point(132, 394);
            chkMostrar.Name = "chkMostrar";
            chkMostrar.Size = new Size(263, 27);
            chkMostrar.TabIndex = 2;
            chkMostrar.Text = "MOSTRAR CONTRASEÑA";
            chkMostrar.UseVisualStyleBackColor = false;
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.BackColor = Color.Transparent;
            lblMensaje.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMensaje.ForeColor = Color.Indigo;
            lblMensaje.Location = new Point(279, 444);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(0, 23);
            lblMensaje.TabIndex = 8;
            // 
            // btnConfirmar
            // 
            btnConfirmar.BackColor = Color.DarkOrchid;
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.Location = new Point(298, 515);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(281, 73);
            btnConfirmar.TabIndex = 3;
            btnConfirmar.Text = "CONFIRMAR";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // frmCambioContraseña
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(915, 638);
            ControlBox = false;
            Controls.Add(btnConfirmar);
            Controls.Add(lblMensaje);
            Controls.Add(chkMostrar);
            Controls.Add(txtConfirmarcontraseña);
            Controls.Add(txtNuevacontraseña);
            Controls.Add(lblConfirmarcontraseña);
            Controls.Add(lblNuevacontraseña);
            Controls.Add(lblInformacion2);
            Controls.Add(lblInformacion1);
            Controls.Add(lblInformacion);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "frmCambioContraseña";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CambioContraseña";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInformacion;
        private Label lblInformacion1;
        private Label lblInformacion2;
        private Label lblNuevacontraseña;
        private Label lblConfirmarcontraseña;
        private TextBox txtNuevacontraseña;
        private TextBox txtConfirmarcontraseña;
        private CheckBox chkMostrar;
        private Label lblMensaje;
        private Button btnConfirmar;
    }
}