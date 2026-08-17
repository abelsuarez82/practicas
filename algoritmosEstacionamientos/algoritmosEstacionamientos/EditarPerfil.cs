using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace algoritmosEstacionamientos
{


    public partial class frmEditarPerfil : Form
    {
        private string usuarioAEditar;
        private bool esPerfilpropio;
        private int posicion;

        public frmEditarPerfil(string usuario, bool Propio)
        {
            InitializeComponent();
            usuarioAEditar = usuario;
            esPerfilpropio = Propio;

        }

        private void frmEditarPerfil_Load(object sender, EventArgs e)
        {
            cmbGenero.Items.Add("Masculino");
            cmbGenero.Items.Add("Femenino");
            cmbGenero.Items.Add("No binario");

            cmbTipousuario.Items.Add("Administrador");
            cmbTipousuario.Items.Add("Abonado");

            cmbEstacionamientoasignado.Items.Add("Techado");
            cmbEstacionamientoasignado.Items.Add("Semitechado");
            cmbEstacionamientoasignado.Items.Add("Descubierto");


            posicion = -1;
            //MessageBox.Show("Entré al Load. Usuario a buscar: " + usuarioAEditar);
            for (int i = 0; i < frmLogin.nombreusuario.Count; i++)
            {
                if (frmLogin.nombreusuario[i] == usuarioAEditar)
                {
                    posicion = i;
                    break;
                }
            }
            if (posicion != -1)
            {
                txtNombreusuario.Text = frmLogin.nombreusuario[posicion];
                txtNombre.Text = frmLogin.nombre[posicion];
                txtApellido.Text = frmLogin.apellido[posicion];
                txtDni.Text = frmLogin.dni[posicion];
                txtTelefono.Text = frmLogin.telefono[posicion];
                txtEmail.Text = frmLogin.email[posicion];
                cmbGenero.Text = frmLogin.genero[posicion];
                cmbTipousuario.Text = frmLogin.tipoUsuario[posicion];
                cmbEstacionamientoasignado.Text = frmLogin.estacionamientos[posicion];
                dtpFechanacimiento.Value = frmLogin.fechaNacimiento[posicion];
            }
            txtNombreusuario.Enabled = false;

            if (esPerfilpropio == true)
            {
                txtDni.Enabled = false;
                cmbTipousuario.Enabled = false;
            }
            else
            {
                txtDni.Enabled = true;
                cmbTipousuario.Enabled = true;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();

        }

        private void btnGuardarcambios_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtApellido.Text == "" || txtDni.Text == "" || txtTelefono.Text == "" || txtEmail.Text == "")
            {
                MessageBox.Show("Debe completar los campos que son obligatorios", "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtDni.Text.Length != 8)
            {
                MessageBox.Show("El DNI debe contener 8 carracteres nuemricos");
                return;
            }

            if (txtTelefono.Text.Length != 10)
            {
                MessageBox.Show("El numero de Telefono debe tener 10 carracteres numericos");
                return;
            }

            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Ingrese un Email");
                return;
            }

            frmLogin.nombre[posicion] = txtNombre.Text;
            frmLogin.apellido[posicion] = txtApellido.Text;
            frmLogin.dni[posicion] = txtDni.Text;
            frmLogin.telefono[posicion] = txtTelefono.Text;
            frmLogin.email[posicion] = txtEmail.Text;
            frmLogin.genero[posicion] = cmbGenero.Text;
            frmLogin.tipoUsuario[posicion] = cmbTipousuario.Text;
            frmLogin.estacionamientos[posicion] = cmbEstacionamientoasignado.Text;
            frmLogin.fechaNacimiento[posicion] = dtpFechanacimiento.Value;

            MessageBox.Show("Los datos se guardaron correctamente", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnCambiarcontraseña_Click(object sender, EventArgs e)
        {
            frmRecupero recuperar = new frmRecupero();
            recuperar.Show();
            this.Hide();
        }

        private void cmbEstacionamientoasignado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
