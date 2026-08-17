namespace algoritmosEstacionamientos
{
    partial class frmEditarPerfil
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEditarPerfil));
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            lblNombreusuario = new Label();
            txtNombreusuario = new TextBox();
            lblNombre = new Label();
            lblApellido = new Label();
            lblDni = new Label();
            lblTelefono = new Label();
            lblEmail = new Label();
            lblGenero = new Label();
            lblTipousuario = new Label();
            lblEstacionamientoasignado = new Label();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtDni = new TextBox();
            txtTelefono = new TextBox();
            txtEmail = new TextBox();
            cmbGenero = new ComboBox();
            cmbTipousuario = new ComboBox();
            cmbEstacionamientoasignado = new ComboBox();
            lblFechanacimiento = new Label();
            dtpFechanacimiento = new DateTimePicker();
            lblNacionalidad = new Label();
            lblProvincia = new Label();
            lblMunicipio = new Label();
            lblLocalidad = new Label();
            lblCodigoPostal = new Label();
            cmbNacionalidad = new ComboBox();
            cmbProvincia = new ComboBox();
            cmbMunicipio = new ComboBox();
            cmbLocalidad = new ComboBox();
            txtCodigoPostal = new TextBox();
            btnCambiarcontraseña = new Button();
            btnGuardarcambios = new Button();
            btnVolver = new Button();
            SuspendLayout();
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.BackColor = Color.Transparent;
            lblSubtitulo.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.Indigo;
            lblSubtitulo.Location = new Point(385, 81);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(366, 34);
            lblSubtitulo.TabIndex = 0;
            lblSubtitulo.Text = "EDITAR PERFIL DE USUARIO";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Century Gothic", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.Indigo;
            lblTitulo.Location = new Point(369, 25);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(461, 34);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "\"SISTEMA DE ESTACIONAMIENTO\"";
            // 
            // lblNombreusuario
            // 
            lblNombreusuario.AutoSize = true;
            lblNombreusuario.BackColor = Color.Transparent;
            lblNombreusuario.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreusuario.Location = new Point(51, 157);
            lblNombreusuario.Name = "lblNombreusuario";
            lblNombreusuario.Size = new Size(219, 23);
            lblNombreusuario.TabIndex = 2;
            lblNombreusuario.Text = "NOMBRE  USUARIO:  *";
            // 
            // txtNombreusuario
            // 
            txtNombreusuario.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNombreusuario.Location = new Point(277, 148);
            txtNombreusuario.Name = "txtNombreusuario";
            txtNombreusuario.Size = new Size(227, 32);
            txtNombreusuario.TabIndex = 0;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.BackColor = Color.Transparent;
            lblNombre.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblNombre.Location = new Point(547, 157);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(121, 23);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "NOMBRE:  *";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.BackColor = Color.Transparent;
            lblApellido.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApellido.Location = new Point(51, 211);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(128, 23);
            lblApellido.TabIndex = 5;
            lblApellido.Text = "APELLIDO:  *";
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.BackColor = Color.Transparent;
            lblDni.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblDni.Location = new Point(547, 207);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(72, 23);
            lblDni.TabIndex = 6;
            lblDni.Text = "DNI:  *";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.BackColor = Color.Transparent;
            lblTelefono.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTelefono.Location = new Point(51, 265);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(133, 23);
            lblTelefono.TabIndex = 7;
            lblTelefono.Text = "TELEFONO:  *";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblEmail.Location = new Point(547, 262);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(89, 23);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email:  *";
            // 
            // lblGenero
            // 
            lblGenero.AutoSize = true;
            lblGenero.BackColor = Color.Transparent;
            lblGenero.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGenero.Location = new Point(51, 318);
            lblGenero.Name = "lblGenero";
            lblGenero.Size = new Size(118, 23);
            lblGenero.TabIndex = 9;
            lblGenero.Text = "GENERO:  *";
            // 
            // lblTipousuario
            // 
            lblTipousuario.AutoSize = true;
            lblTipousuario.BackColor = Color.Transparent;
            lblTipousuario.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblTipousuario.Location = new Point(547, 318);
            lblTipousuario.Name = "lblTipousuario";
            lblTipousuario.Size = new Size(201, 23);
            lblTipousuario.TabIndex = 10;
            lblTipousuario.Text = "TIPO DE USUARIO:  *";
            // 
            // lblEstacionamientoasignado
            // 
            lblEstacionamientoasignado.AutoSize = true;
            lblEstacionamientoasignado.BackColor = Color.Transparent;
            lblEstacionamientoasignado.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblEstacionamientoasignado.Location = new Point(51, 360);
            lblEstacionamientoasignado.Name = "lblEstacionamientoasignado";
            lblEstacionamientoasignado.Size = new Size(202, 46);
            lblEstacionamientoasignado.TabIndex = 11;
            lblEstacionamientoasignado.Text = "ESTACIONAMIENTO \r\nASIGNADO:  *";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNombre.Location = new Point(735, 154);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(227, 32);
            txtNombre.TabIndex = 1;
            // 
            // txtApellido
            // 
            txtApellido.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtApellido.Location = new Point(277, 199);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(229, 32);
            txtApellido.TabIndex = 2;
            // 
            // txtDni
            // 
            txtDni.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtDni.Location = new Point(733, 204);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(229, 32);
            txtDni.TabIndex = 3;
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTelefono.Location = new Point(277, 256);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(229, 32);
            txtTelefono.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtEmail.Location = new Point(733, 253);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(229, 32);
            txtEmail.TabIndex = 5;
            // 
            // cmbGenero
            // 
            cmbGenero.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenero.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbGenero.FormattingEnabled = true;
            cmbGenero.Location = new Point(277, 310);
            cmbGenero.Name = "cmbGenero";
            cmbGenero.Size = new Size(229, 31);
            cmbGenero.TabIndex = 6;
            // 
            // cmbTipousuario
            // 
            cmbTipousuario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipousuario.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbTipousuario.FormattingEnabled = true;
            cmbTipousuario.Location = new Point(733, 310);
            cmbTipousuario.Name = "cmbTipousuario";
            cmbTipousuario.Size = new Size(227, 31);
            cmbTipousuario.TabIndex = 7;
            // 
            // cmbEstacionamientoasignado
            // 
            cmbEstacionamientoasignado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstacionamientoasignado.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbEstacionamientoasignado.FormattingEnabled = true;
            cmbEstacionamientoasignado.Location = new Point(277, 378);
            cmbEstacionamientoasignado.Name = "cmbEstacionamientoasignado";
            cmbEstacionamientoasignado.Size = new Size(227, 31);
            cmbEstacionamientoasignado.TabIndex = 8;
            cmbEstacionamientoasignado.SelectedIndexChanged += cmbEstacionamientoasignado_SelectedIndexChanged;
            // 
            // lblFechanacimiento
            // 
            lblFechanacimiento.AutoSize = true;
            lblFechanacimiento.BackColor = Color.Transparent;
            lblFechanacimiento.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblFechanacimiento.Location = new Point(547, 383);
            lblFechanacimiento.Name = "lblFechanacimiento";
            lblFechanacimiento.Size = new Size(163, 46);
            lblFechanacimiento.TabIndex = 20;
            lblFechanacimiento.Text = "FECHA DE \r\nNACIMIENTO:  *";
            // 
            // dtpFechanacimiento
            // 
            dtpFechanacimiento.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            dtpFechanacimiento.Format = DateTimePickerFormat.Short;
            dtpFechanacimiento.Location = new Point(733, 383);
            dtpFechanacimiento.Name = "dtpFechanacimiento";
            dtpFechanacimiento.Size = new Size(229, 32);
            dtpFechanacimiento.TabIndex = 9;
            // 
            // lblNacionalidad
            // 
            lblNacionalidad.AutoSize = true;
            lblNacionalidad.BackColor = Color.Transparent;
            lblNacionalidad.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblNacionalidad.Location = new Point(51, 451);
            lblNacionalidad.Name = "lblNacionalidad";
            lblNacionalidad.Size = new Size(173, 23);
            lblNacionalidad.TabIndex = 22;
            lblNacionalidad.Text = "NACIONALIDAD:";
            // 
            // lblProvincia
            // 
            lblProvincia.AutoSize = true;
            lblProvincia.BackColor = Color.Transparent;
            lblProvincia.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblProvincia.Location = new Point(547, 451);
            lblProvincia.Name = "lblProvincia";
            lblProvincia.Size = new Size(128, 23);
            lblProvincia.TabIndex = 23;
            lblProvincia.Text = "PROVINCIA:";
            // 
            // lblMunicipio
            // 
            lblMunicipio.AutoSize = true;
            lblMunicipio.BackColor = Color.Transparent;
            lblMunicipio.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblMunicipio.Location = new Point(51, 509);
            lblMunicipio.Name = "lblMunicipio";
            lblMunicipio.Size = new Size(124, 23);
            lblMunicipio.TabIndex = 24;
            lblMunicipio.Text = "MUNICIPIO:";
            // 
            // lblLocalidad
            // 
            lblLocalidad.AutoSize = true;
            lblLocalidad.BackColor = Color.Transparent;
            lblLocalidad.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblLocalidad.Location = new Point(547, 509);
            lblLocalidad.Name = "lblLocalidad";
            lblLocalidad.Size = new Size(131, 23);
            lblLocalidad.TabIndex = 25;
            lblLocalidad.Text = "LOCALIDAD:";
            // 
            // lblCodigoPostal
            // 
            lblCodigoPostal.AutoSize = true;
            lblCodigoPostal.BackColor = Color.Transparent;
            lblCodigoPostal.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblCodigoPostal.Location = new Point(51, 568);
            lblCodigoPostal.Name = "lblCodigoPostal";
            lblCodigoPostal.Size = new Size(179, 23);
            lblCodigoPostal.TabIndex = 26;
            lblCodigoPostal.Text = "CODIGO POSTAL:";
            // 
            // cmbNacionalidad
            // 
            cmbNacionalidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNacionalidad.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbNacionalidad.FormattingEnabled = true;
            cmbNacionalidad.Location = new Point(275, 443);
            cmbNacionalidad.Name = "cmbNacionalidad";
            cmbNacionalidad.Size = new Size(229, 31);
            cmbNacionalidad.TabIndex = 10;
            // 
            // cmbProvincia
            // 
            cmbProvincia.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProvincia.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbProvincia.FormattingEnabled = true;
            cmbProvincia.Location = new Point(732, 448);
            cmbProvincia.Name = "cmbProvincia";
            cmbProvincia.Size = new Size(228, 31);
            cmbProvincia.TabIndex = 11;
            // 
            // cmbMunicipio
            // 
            cmbMunicipio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMunicipio.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbMunicipio.FormattingEnabled = true;
            cmbMunicipio.Location = new Point(275, 501);
            cmbMunicipio.Name = "cmbMunicipio";
            cmbMunicipio.Size = new Size(228, 31);
            cmbMunicipio.TabIndex = 12;
            // 
            // cmbLocalidad
            // 
            cmbLocalidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLocalidad.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbLocalidad.FormattingEnabled = true;
            cmbLocalidad.Location = new Point(731, 506);
            cmbLocalidad.Name = "cmbLocalidad";
            cmbLocalidad.Size = new Size(229, 31);
            cmbLocalidad.TabIndex = 13;
            // 
            // txtCodigoPostal
            // 
            txtCodigoPostal.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtCodigoPostal.Location = new Point(277, 559);
            txtCodigoPostal.Name = "txtCodigoPostal";
            txtCodigoPostal.Size = new Size(226, 32);
            txtCodigoPostal.TabIndex = 31;
            // 
            // btnCambiarcontraseña
            // 
            btnCambiarcontraseña.BackColor = Color.DarkOrchid;
            btnCambiarcontraseña.FlatAppearance.BorderSize = 0;
            btnCambiarcontraseña.FlatStyle = FlatStyle.Flat;
            btnCambiarcontraseña.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnCambiarcontraseña.ForeColor = Color.White;
            btnCambiarcontraseña.Location = new Point(60, 688);
            btnCambiarcontraseña.Name = "btnCambiarcontraseña";
            btnCambiarcontraseña.Size = new Size(272, 70);
            btnCambiarcontraseña.TabIndex = 14;
            btnCambiarcontraseña.Text = "CAMBIAR CONTRASEÑA";
            btnCambiarcontraseña.UseVisualStyleBackColor = false;
            btnCambiarcontraseña.Click += btnCambiarcontraseña_Click;
            // 
            // btnGuardarcambios
            // 
            btnGuardarcambios.BackColor = Color.DarkOrchid;
            btnGuardarcambios.FlatAppearance.BorderSize = 0;
            btnGuardarcambios.FlatStyle = FlatStyle.Flat;
            btnGuardarcambios.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            btnGuardarcambios.ForeColor = Color.White;
            btnGuardarcambios.Location = new Point(403, 688);
            btnGuardarcambios.Name = "btnGuardarcambios";
            btnGuardarcambios.Size = new Size(255, 70);
            btnGuardarcambios.TabIndex = 15;
            btnGuardarcambios.Text = "GUARDAR CAMBIOS";
            btnGuardarcambios.UseVisualStyleBackColor = false;
            btnGuardarcambios.Click += btnGuardarcambios_Click;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.DarkOrchid;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(731, 688);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(255, 70);
            btnVolver.TabIndex = 16;
            btnVolver.Text = "VOLVER";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // frmEditarPerfil
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1051, 770);
            Controls.Add(btnVolver);
            Controls.Add(btnGuardarcambios);
            Controls.Add(btnCambiarcontraseña);
            Controls.Add(txtCodigoPostal);
            Controls.Add(cmbLocalidad);
            Controls.Add(cmbMunicipio);
            Controls.Add(cmbProvincia);
            Controls.Add(cmbNacionalidad);
            Controls.Add(lblCodigoPostal);
            Controls.Add(lblLocalidad);
            Controls.Add(lblMunicipio);
            Controls.Add(lblProvincia);
            Controls.Add(lblNacionalidad);
            Controls.Add(dtpFechanacimiento);
            Controls.Add(lblFechanacimiento);
            Controls.Add(cmbEstacionamientoasignado);
            Controls.Add(cmbTipousuario);
            Controls.Add(cmbGenero);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefono);
            Controls.Add(txtDni);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(lblEstacionamientoasignado);
            Controls.Add(lblTipousuario);
            Controls.Add(lblGenero);
            Controls.Add(lblEmail);
            Controls.Add(lblTelefono);
            Controls.Add(lblDni);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Controls.Add(txtNombreusuario);
            Controls.Add(lblNombreusuario);
            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Name = "frmEditarPerfil";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EditarPerfil";
            Load += frmEditarPerfil_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSubtitulo;
        private Label lblTitulo;
        private Label lblNombreusuario;
        private TextBox txtNombreusuario;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblDni;
        private Label lblTelefono;
        private Label lblEmail;
        private Label lblGenero;
        private Label lblTipousuario;
        private Label lblEstacionamientoasignado;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtDni;
        private TextBox txtTelefono;
        private TextBox txtEmail;
        private ComboBox cmbGenero;
        private ComboBox cmbTipousuario;
        private ComboBox cmbEstacionamientoasignado;
        private Label lblFechanacimiento;
        private DateTimePicker dtpFechanacimiento;
        private Label lblNacionalidad;
        private Label lblProvincia;
        private Label lblMunicipio;
        private Label lblLocalidad;
        private Label lblCodigoPostal;
        private ComboBox cmbNacionalidad;
        private ComboBox cmbProvincia;
        private ComboBox cmbMunicipio;
        private ComboBox cmbLocalidad;
        private TextBox txtCodigoPostal;
        private Button btnCambiarcontraseña;
        private Button btnGuardarcambios;
        private Button btnVolver;
    }
}