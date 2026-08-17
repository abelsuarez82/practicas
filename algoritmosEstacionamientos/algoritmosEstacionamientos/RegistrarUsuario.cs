using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace algoritmosEstacionamientos
{
    public partial class frmRegistrarusuario : Form
    {
        public frmRegistrarusuario()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtApellido.Text == "" || txtDni.Text == "" || txtTelefono.Text == "" || txtEmail.Text == "" || cmbGenero.Text == "" || cmbTipousuario.Text == "")
            {
                lblMensaje.Text = "Debe completar todos los campos son obligatorios";
                return;
            }

            if (txtDni.Text.Length != 8)
            {
                lblMensaje.Text = "El dni debe tener 8 digitos numericos";
                return;
            }

            if (txtTelefono.Text.Length != 10)
            {
                lblMensaje.Text = "El telefono debe tener 10 digitos numericos";
                return;
            }

            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                lblMensaje.Text = "Ingrese el Email con formato valido";
                return;
            }

            if (cmbTipousuario.Text == "Abonado" && cmbEstacionamientoasignado.Text == "")
            {
                lblMensaje.Text = "Debe seleccionar un estacionamiento para el abonado";
                return;
            }

            if (dtpFechanacimiento.Value.Date > DateTime.Today)
            {
                lblMensaje.Text = "La fecha de nacimiento no puede ser futura";
                return;
            }

            string inicialNombre = txtNombre.Text.Substring(0, 1).ToLower();
            string apellidoMinuscula = txtApellido.Text.ToLower();
            string ultimostresDni = txtDni.Text.Substring(txtDni.Text.Length - 3, 3);
            string usuarioGenerado = inicialNombre + apellidoMinuscula + ultimostresDni;
            //MessageBox.Show("Usuario Generado: " + usuarioGenerado);

            int contador = 2;
            string usuarioFinal = usuarioGenerado;
            while (frmLogin.nombreusuario.Contains(usuarioFinal))
            {
                usuarioFinal = usuarioGenerado + "-" + contador;
                contador++;
            }

            string caracteres = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            string contrasenaGenerada = "";

            for (int i = 0; i < 8; i++)
            {
                int posicionAleatoria = random.Next(0, caracteres.Length);
                contrasenaGenerada = contrasenaGenerada + caracteres[posicionAleatoria];
            }

            frmLogin.nombreusuario.Add(usuarioFinal);
            frmLogin.contraseña.Add(contrasenaGenerada);
            frmLogin.nombre.Add(txtNombre.Text);
            frmLogin.apellido.Add(txtApellido.Text);
            frmLogin.dni.Add(txtDni.Text);
            frmLogin.telefono.Add(txtTelefono.Text);
            frmLogin.email.Add(txtEmail.Text);
            frmLogin.genero.Add(cmbGenero.Text);
            frmLogin.tipoUsuario.Add(cmbTipousuario.Text);
            frmLogin.estacionamientos.Add(cmbEstacionamientoasignado.Text);
            frmLogin.fechaNacimiento.Add(dtpFechanacimiento.Value);
            frmLogin.primerIngreso.Add(true);


            MessageBox.Show("El usuario se registro de manera exitosa.\n\n Usuario: " + usuarioFinal + "\nContraseña: " + contrasenaGenerada, "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblMensaje.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtDni.Text = "";
            txtTelefono.Text = "";
            txtEmail.Text = "";
            cmbGenero.Text = "";
            cmbTipousuario.Text = "";
            cmbEstacionamientoasignado.Text = "";
            dtpFechanacimiento.Value = DateTime.Today;


        }

        private void frmRegistrarusuario_Load(object sender, EventArgs e)
        {
            cmbGenero.Items.Add("Masculino");
            cmbGenero.Items.Add("Femenino");
            cmbGenero.Items.Add("No binario");

            cmbTipousuario.Items.Add("Administrador");
            cmbTipousuario.Items.Add("Abonado");

            cmbEstacionamientoasignado.Items.Add("Techado");
            cmbEstacionamientoasignado.Items.Add("SemiTechado");
            cmbEstacionamientoasignado.Items.Add("Descubierto");

            cmbEstacionamientoasignado.Enabled = false;

            cmbNacionalidad.Items.Add("Argentina");
            cmbNacionalidad.Items.Add("Chile");
            cmbNacionalidad.Items.Add("Uruguay");

            cmbProvincia.Items.Add("Buenos Aires");
            cmbProvincia.Items.Add("Cordoba");
            cmbProvincia.Items.Add("Santa Fe");

            cmbMunicipio.Enabled = false;
            cmbLocalidad.Enabled = false;

        }

        private void cmbTipousuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipousuario.Text == "Abonado")
            {
                cmbEstacionamientoasignado.Enabled = true;
            }

            else
            {
                cmbEstacionamientoasignado.Enabled = false;
                cmbEstacionamientoasignado.Text = "";
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }

        private void cmbProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbMunicipio.Items.Clear();
            cmbMunicipio.Text = "";
            cmbMunicipio.Enabled = true;

            cmbLocalidad.Items.Clear();
            cmbLocalidad.Text = "";
            cmbLocalidad.Enabled = false;

            if (cmbProvincia.Text == "Buenos Aires")
            {
                cmbMunicipio.Items.Add("Lomas de Zamora");
                cmbMunicipio.Items.Add("La Matanza");
                cmbMunicipio.Items.Add("Almirante Brown");
            }

            else if (cmbProvincia.Text == "Cordoba")
            {
                cmbMunicipio.Items.Add("Capital");
                cmbMunicipio.Items.Add("Rio cuarto");
            }

            else if (cmbProvincia.Text == "Santa Fe")
            {
                cmbMunicipio.Items.Add("Rosario");
                cmbMunicipio.Items.Add("Santa fe _ Capital");
            }
        }

        private void cmbMunicipio_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbLocalidad.Items.Clear();
            cmbLocalidad.Text = "";
            cmbLocalidad.Enabled = true;

            if(cmbMunicipio.Text=="Lomas de Zamora")
            {
                cmbLocalidad.Items.Add("Lomas de Zamora");
                cmbLocalidad.Items.Add("Temperley");
            }

            else if (cmbMunicipio.Text == "La Matanza")
            {
                cmbLocalidad.Items.Add("San Justo");
                cmbLocalidad.Items.Add("Tablada");
            }

            else if (cmbMunicipio.Text == "Almirante Brown")
            {
                cmbLocalidad.Items.Add("Burzacoo");
                cmbLocalidad.Items.Add("Adrogue");
            }

            else if (cmbMunicipio.Text == "Capital")
            {
                cmbLocalidad.Items.Add("Nueva Cordoba");
                cmbLocalidad.Items.Add("Alta Cordoba");
            }

            else if (cmbMunicipio.Text == "Rio Cuarto")
            {
                cmbLocalidad.Items.Add("Centro");
                
            }

            else if (cmbMunicipio.Text == "Rosario")
            {
                cmbLocalidad.Items.Add("Centro Rosario");

            }

            else if (cmbMunicipio.Text == "Santa Fe _ Capital")
            {
                cmbLocalidad.Items.Add("Guadalupe");

            }


        }
    }
}
