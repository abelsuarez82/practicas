namespace algoritmosEstacionamientos
{
    partial class frmRegistrarusuario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegistrarusuario));
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblNombre = new Label();
            lblApellido = new Label();
            lblDni = new Label();
            lblTelefono = new Label();
            lblEmail = new Label();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtDni = new TextBox();
            txtTelefono = new TextBox();
            txtEmail = new TextBox();
            lblGenero = new Label();
            lblTipousuario = new Label();
            lblEstacionamientoasignado = new Label();
            lblFechanacimiento = new Label();
            lblNacionalidad = new Label();
            lblProvincia = new Label();
            lblMunicipio = new Label();
            lblLocalidad = new Label();
            cmbGenero = new ComboBox();
            cmbTipousuario = new ComboBox();
            cmbEstacionamientoasignado = new ComboBox();
            dtpFechanacimiento = new DateTimePicker();
            cmbNacionalidad = new ComboBox();
            cmbProvincia = new ComboBox();
            cmbMunicipio = new ComboBox();
            cmbLocalidad = new ComboBox();
            btnRegistrarusuario = new Button();
            lblMensaje = new Label();
            btnVolver = new Button();
            lblCodigoPostal = new Label();
            lblCalle = new Label();
            lblAltura = new Label();
            lblPiso = new Label();
            lblDepartamento = new Label();
            txtCodigoPostal = new TextBox();
            txtCalle = new TextBox();
            txtAltura = new TextBox();
            txtPiso = new TextBox();
            txtDepartamento = new TextBox();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic);
            lblTitulo.ForeColor = Color.Indigo;
            lblTitulo.Location = new Point(289, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(372, 29);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "\"SISTEMA DE ESTACIONAMIENTO\"";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.BackColor = Color.Transparent;
            lblSubtitulo.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic);
            lblSubtitulo.ForeColor = Color.Indigo;
            lblSubtitulo.Location = new Point(303, 42);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(316, 29);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "REGISTRAR NUEVO USUARIO\r\n";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.BackColor = Color.Transparent;
            lblNombre.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.ForeColor = Color.White;
            lblNombre.Location = new Point(47, 130);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(121, 23);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "NOMBRE:  *";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.BackColor = Color.Transparent;
            lblApellido.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblApellido.ForeColor = Color.Indigo;
            lblApellido.Location = new Point(470, 124);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(128, 23);
            lblApellido.TabIndex = 3;
            lblApellido.Text = "APELLIDO:  *";
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.BackColor = Color.Transparent;
            lblDni.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblDni.ForeColor = Color.White;
            lblDni.Location = new Point(47, 177);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(72, 23);
            lblDni.TabIndex = 4;
            lblDni.Text = "DNI:  *";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.BackColor = Color.Transparent;
            lblTelefono.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblTelefono.ForeColor = Color.Indigo;
            lblTelefono.Location = new Point(470, 177);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(133, 23);
            lblTelefono.TabIndex = 5;
            lblTelefono.Text = "TELEFONO:  *";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblEmail.ForeColor = Color.Indigo;
            lblEmail.Location = new Point(47, 235);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(89, 23);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email:  *";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtNombre.Location = new Point(196, 121);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(230, 32);
            txtNombre.TabIndex = 0;
            // 
            // txtApellido
            // 
            txtApellido.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtApellido.Location = new Point(673, 115);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(230, 32);
            txtApellido.TabIndex = 1;
            // 
            // txtDni
            // 
            txtDni.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtDni.Location = new Point(196, 174);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(230, 32);
            txtDni.TabIndex = 2;
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtTelefono.Location = new Point(673, 168);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(230, 32);
            txtTelefono.TabIndex = 3;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtEmail.Location = new Point(196, 226);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(230, 32);
            txtEmail.TabIndex = 4;
            // 
            // lblGenero
            // 
            lblGenero.AutoSize = true;
            lblGenero.BackColor = Color.Transparent;
            lblGenero.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblGenero.ForeColor = Color.Indigo;
            lblGenero.Location = new Point(470, 235);
            lblGenero.Name = "lblGenero";
            lblGenero.Size = new Size(118, 23);
            lblGenero.TabIndex = 12;
            lblGenero.Text = "GENERO:  *";
            // 
            // lblTipousuario
            // 
            lblTipousuario.AutoSize = true;
            lblTipousuario.BackColor = Color.Transparent;
            lblTipousuario.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblTipousuario.ForeColor = Color.Indigo;
            lblTipousuario.Location = new Point(45, 289);
            lblTipousuario.Name = "lblTipousuario";
            lblTipousuario.Size = new Size(123, 46);
            lblTipousuario.TabIndex = 13;
            lblTipousuario.Text = "TIPO DE\r\nUSUARIO:  *";
            // 
            // lblEstacionamientoasignado
            // 
            lblEstacionamientoasignado.AutoSize = true;
            lblEstacionamientoasignado.BackColor = Color.Transparent;
            lblEstacionamientoasignado.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblEstacionamientoasignado.ForeColor = Color.Indigo;
            lblEstacionamientoasignado.Location = new Point(470, 289);
            lblEstacionamientoasignado.Name = "lblEstacionamientoasignado";
            lblEstacionamientoasignado.Size = new Size(196, 46);
            lblEstacionamientoasignado.TabIndex = 14;
            lblEstacionamientoasignado.Text = "ESTACIONAMIENTO\r\nASIGNADO:  *\r\n";
            // 
            // lblFechanacimiento
            // 
            lblFechanacimiento.AutoSize = true;
            lblFechanacimiento.BackColor = Color.Transparent;
            lblFechanacimiento.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblFechanacimiento.ForeColor = Color.Indigo;
            lblFechanacimiento.Location = new Point(47, 351);
            lblFechanacimiento.Name = "lblFechanacimiento";
            lblFechanacimiento.Size = new Size(163, 46);
            lblFechanacimiento.TabIndex = 15;
            lblFechanacimiento.Text = "FECHA DE\r\nNACIMIENTO:  *";
            // 
            // lblNacionalidad
            // 
            lblNacionalidad.AutoSize = true;
            lblNacionalidad.BackColor = Color.Transparent;
            lblNacionalidad.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblNacionalidad.ForeColor = Color.Indigo;
            lblNacionalidad.Location = new Point(470, 374);
            lblNacionalidad.Name = "lblNacionalidad";
            lblNacionalidad.Size = new Size(194, 23);
            lblNacionalidad.TabIndex = 16;
            lblNacionalidad.Text = "NACIONALIDAD:  *";
            // 
            // lblProvincia
            // 
            lblProvincia.AutoSize = true;
            lblProvincia.BackColor = Color.Transparent;
            lblProvincia.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblProvincia.ForeColor = Color.Indigo;
            lblProvincia.Location = new Point(47, 432);
            lblProvincia.Name = "lblProvincia";
            lblProvincia.Size = new Size(128, 23);
            lblProvincia.TabIndex = 17;
            lblProvincia.Text = "PROVINCIA:";
            // 
            // lblMunicipio
            // 
            lblMunicipio.AutoSize = true;
            lblMunicipio.BackColor = Color.Transparent;
            lblMunicipio.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblMunicipio.ForeColor = Color.Indigo;
            lblMunicipio.Location = new Point(470, 432);
            lblMunicipio.Name = "lblMunicipio";
            lblMunicipio.Size = new Size(124, 23);
            lblMunicipio.TabIndex = 18;
            lblMunicipio.Text = "MUNICIPIO:";
            // 
            // lblLocalidad
            // 
            lblLocalidad.AutoSize = true;
            lblLocalidad.BackColor = Color.Transparent;
            lblLocalidad.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblLocalidad.ForeColor = Color.Indigo;
            lblLocalidad.Location = new Point(47, 497);
            lblLocalidad.Name = "lblLocalidad";
            lblLocalidad.Size = new Size(131, 23);
            lblLocalidad.TabIndex = 19;
            lblLocalidad.Text = "LOCALIDAD:";
            // 
            // cmbGenero
            // 
            cmbGenero.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbGenero.FormattingEnabled = true;
            cmbGenero.Location = new Point(674, 227);
            cmbGenero.Name = "cmbGenero";
            cmbGenero.Size = new Size(230, 31);
            cmbGenero.TabIndex = 5;
            // 
            // cmbTipousuario
            // 
            cmbTipousuario.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbTipousuario.FormattingEnabled = true;
            cmbTipousuario.Location = new Point(196, 304);
            cmbTipousuario.Name = "cmbTipousuario";
            cmbTipousuario.Size = new Size(230, 31);
            cmbTipousuario.TabIndex = 6;
            cmbTipousuario.SelectedIndexChanged += cmbTipousuario_SelectedIndexChanged;
            // 
            // cmbEstacionamientoasignado
            // 
            cmbEstacionamientoasignado.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbEstacionamientoasignado.FormattingEnabled = true;
            cmbEstacionamientoasignado.Location = new Point(672, 304);
            cmbEstacionamientoasignado.Name = "cmbEstacionamientoasignado";
            cmbEstacionamientoasignado.Size = new Size(233, 31);
            cmbEstacionamientoasignado.TabIndex = 7;
            // 
            // dtpFechanacimiento
            // 
            dtpFechanacimiento.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            dtpFechanacimiento.Format = DateTimePickerFormat.Short;
            dtpFechanacimiento.Location = new Point(196, 365);
            dtpFechanacimiento.Name = "dtpFechanacimiento";
            dtpFechanacimiento.Size = new Size(233, 32);
            dtpFechanacimiento.TabIndex = 8;
            // 
            // cmbNacionalidad
            // 
            cmbNacionalidad.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbNacionalidad.FormattingEnabled = true;
            cmbNacionalidad.Location = new Point(675, 371);
            cmbNacionalidad.Name = "cmbNacionalidad";
            cmbNacionalidad.Size = new Size(233, 31);
            cmbNacionalidad.TabIndex = 9;
            // 
            // cmbProvincia
            // 
            cmbProvincia.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbProvincia.FormattingEnabled = true;
            cmbProvincia.Location = new Point(196, 424);
            cmbProvincia.Name = "cmbProvincia";
            cmbProvincia.Size = new Size(233, 31);
            cmbProvincia.TabIndex = 10;
            cmbProvincia.SelectedIndexChanged += cmbProvincia_SelectedIndexChanged;
            // 
            // cmbMunicipio
            // 
            cmbMunicipio.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbMunicipio.FormattingEnabled = true;
            cmbMunicipio.Location = new Point(673, 424);
            cmbMunicipio.Name = "cmbMunicipio";
            cmbMunicipio.Size = new Size(233, 31);
            cmbMunicipio.TabIndex = 11;
            cmbMunicipio.SelectedIndexChanged += cmbMunicipio_SelectedIndexChanged;
            // 
            // cmbLocalidad
            // 
            cmbLocalidad.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbLocalidad.FormattingEnabled = true;
            cmbLocalidad.Location = new Point(196, 489);
            cmbLocalidad.Name = "cmbLocalidad";
            cmbLocalidad.Size = new Size(233, 31);
            cmbLocalidad.TabIndex = 12;
            // 
            // btnRegistrarusuario
            // 
            btnRegistrarusuario.BackColor = Color.DarkOrchid;
            btnRegistrarusuario.FlatAppearance.BorderSize = 0;
            btnRegistrarusuario.FlatStyle = FlatStyle.Flat;
            btnRegistrarusuario.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRegistrarusuario.ForeColor = Color.White;
            btnRegistrarusuario.Location = new Point(142, 665);
            btnRegistrarusuario.Name = "btnRegistrarusuario";
            btnRegistrarusuario.Size = new Size(230, 46);
            btnRegistrarusuario.TabIndex = 18;
            btnRegistrarusuario.Text = "REGISTRAR";
            btnRegistrarusuario.UseVisualStyleBackColor = false;
            btnRegistrarusuario.Click += btnRegistrar_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.BackColor = Color.Transparent;
            lblMensaje.Location = new Point(338, 642);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(0, 20);
            lblMensaje.TabIndex = 29;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.DarkOrchid;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(628, 666);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(230, 44);
            btnVolver.TabIndex = 19;
            btnVolver.Text = "VOLVER";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblCodigoPostal
            // 
            lblCodigoPostal.AutoSize = true;
            lblCodigoPostal.BackColor = Color.Transparent;
            lblCodigoPostal.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblCodigoPostal.ForeColor = Color.Indigo;
            lblCodigoPostal.Location = new Point(470, 497);
            lblCodigoPostal.Name = "lblCodigoPostal";
            lblCodigoPostal.Size = new Size(127, 23);
            lblCodigoPostal.TabIndex = 31;
            lblCodigoPostal.Text = "COD. POST.:";
            // 
            // lblCalle
            // 
            lblCalle.AutoSize = true;
            lblCalle.BackColor = Color.Transparent;
            lblCalle.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblCalle.ForeColor = Color.Indigo;
            lblCalle.Location = new Point(47, 546);
            lblCalle.Name = "lblCalle";
            lblCalle.Size = new Size(75, 23);
            lblCalle.TabIndex = 32;
            lblCalle.Text = "CALLE:";
            // 
            // lblAltura
            // 
            lblAltura.AutoSize = true;
            lblAltura.BackColor = Color.Transparent;
            lblAltura.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblAltura.ForeColor = Color.Indigo;
            lblAltura.Location = new Point(470, 546);
            lblAltura.Name = "lblAltura";
            lblAltura.Size = new Size(88, 23);
            lblAltura.TabIndex = 33;
            lblAltura.Text = "ALTURA:";
            // 
            // lblPiso
            // 
            lblPiso.AutoSize = true;
            lblPiso.BackColor = Color.Transparent;
            lblPiso.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblPiso.ForeColor = Color.Indigo;
            lblPiso.Location = new Point(47, 602);
            lblPiso.Name = "lblPiso";
            lblPiso.Size = new Size(60, 23);
            lblPiso.TabIndex = 34;
            lblPiso.Text = "PISO:";
            // 
            // lblDepartamento
            // 
            lblDepartamento.AutoSize = true;
            lblDepartamento.BackColor = Color.Transparent;
            lblDepartamento.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblDepartamento.ForeColor = Color.Indigo;
            lblDepartamento.Location = new Point(470, 602);
            lblDepartamento.Name = "lblDepartamento";
            lblDepartamento.Size = new Size(169, 23);
            lblDepartamento.TabIndex = 35;
            lblDepartamento.Text = "DEPARTAMENTO:";
            // 
            // txtCodigoPostal
            // 
            txtCodigoPostal.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtCodigoPostal.Location = new Point(673, 494);
            txtCodigoPostal.Name = "txtCodigoPostal";
            txtCodigoPostal.Size = new Size(234, 32);
            txtCodigoPostal.TabIndex = 13;
            // 
            // txtCalle
            // 
            txtCalle.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtCalle.Location = new Point(196, 537);
            txtCalle.Name = "txtCalle";
            txtCalle.Size = new Size(233, 32);
            txtCalle.TabIndex = 14;
            // 
            // txtAltura
            // 
            txtAltura.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtAltura.Location = new Point(674, 543);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(233, 32);
            txtAltura.TabIndex = 15;
            // 
            // txtPiso
            // 
            txtPiso.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtPiso.Location = new Point(196, 593);
            txtPiso.Name = "txtPiso";
            txtPiso.Size = new Size(233, 32);
            txtPiso.TabIndex = 16;
            // 
            // txtDepartamento
            // 
            txtDepartamento.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtDepartamento.Location = new Point(674, 593);
            txtDepartamento.Name = "txtDepartamento";
            txtDepartamento.Size = new Size(234, 32);
            txtDepartamento.TabIndex = 17;
            // 
            // frmRegistrarusuario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 753);
            Controls.Add(txtDepartamento);
            Controls.Add(txtPiso);
            Controls.Add(txtAltura);
            Controls.Add(txtCalle);
            Controls.Add(txtCodigoPostal);
            Controls.Add(lblDepartamento);
            Controls.Add(lblPiso);
            Controls.Add(lblAltura);
            Controls.Add(lblCalle);
            Controls.Add(lblCodigoPostal);
            Controls.Add(btnVolver);
            Controls.Add(lblMensaje);
            Controls.Add(btnRegistrarusuario);
            Controls.Add(cmbLocalidad);
            Controls.Add(cmbMunicipio);
            Controls.Add(cmbProvincia);
            Controls.Add(cmbNacionalidad);
            Controls.Add(dtpFechanacimiento);
            Controls.Add(cmbEstacionamientoasignado);
            Controls.Add(cmbTipousuario);
            Controls.Add(cmbGenero);
            Controls.Add(lblLocalidad);
            Controls.Add(lblMunicipio);
            Controls.Add(lblProvincia);
            Controls.Add(lblNacionalidad);
            Controls.Add(lblFechanacimiento);
            Controls.Add(lblEstacionamientoasignado);
            Controls.Add(lblTipousuario);
            Controls.Add(lblGenero);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefono);
            Controls.Add(txtDni);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(lblEmail);
            Controls.Add(lblTelefono);
            Controls.Add(lblDni);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmRegistrarusuario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegistrarUsuario";
            Load += frmRegistrarusuario_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblDni;
        private Label lblTelefono;
        private Label lblEmail;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtDni;
        private TextBox txtTelefono;
        private TextBox txtEmail;
        private Label lblGenero;
        private Label lblTipousuario;
        private Label lblEstacionamientoasignado;
        private Label lblFechanacimiento;
        private Label lblNacionalidad;
        private Label lblProvincia;
        private Label lblMunicipio;
        private Label lblLocalidad;
        private ComboBox cmbGenero;
        private ComboBox cmbTipousuario;
        private ComboBox cmbEstacionamientoasignado;
        private DateTimePicker dtpFechanacimiento;
        private ComboBox cmbNacionalidad;
        private ComboBox cmbProvincia;
        private ComboBox cmbMunicipio;
        private ComboBox cmbLocalidad;
        private Button btnRegistrarusuario;
        private Label lblMensaje;
        private Button btnVolver;
        private Label lblCodigoPostal;
        private Label lblCalle;
        private Label lblAltura;
        private Label lblPiso;
        private Label lblDepartamento;
        private TextBox txtCodigoPostal;
        private TextBox txtCalle;
        private TextBox txtAltura;
        private TextBox txtPiso;
        private TextBox txtDepartamento;
    }
}