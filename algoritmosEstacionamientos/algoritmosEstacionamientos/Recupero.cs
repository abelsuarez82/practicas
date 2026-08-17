using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace algoritmosEstacionamientos
{
    public partial class frmRecupero : Form
    {
        public frmRecupero()
        {
            InitializeComponent();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Close();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "")
            {
                MessageBox.Show("Primero debe ingresar el usuario", "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool usuarioExiste = false;

            for (int i = 0; i < frmLogin.nombreusuario.Count; i++)
            {
                if (frmLogin.nombreusuario[i] == txtUsuario.Text)
                {
                    usuarioExiste = true;
                    break;
                }
            }

            if (usuarioExiste == false)
            {
                lblestado.Text = "El usuario ingresdo no es correcto.";
                return;
            }

            lblestado.Text = "Se envio un codigo a tu Email regsitrado";
            txtCodigo.Enabled = true;
            btnValidarcodigo.Enabled = true;
        }

        private void btnValidarcodigo_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "")

            {
                MessageBox.Show("Debe ingresar el codigo que se envio", "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtCodigo.Text != "1234")
            {
                lblestado.Text = "El codigo es incorrecto. intentelo nuevamente";
                return;
            }
            lblestado.Text = "Codigo valido. Establece nueva contraseña";
            txtNuevacontraseña.Enabled = true;
            txtConfirmarcontraseña.Enabled = true;
            btnGuardar.Enabled = true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNuevacontraseña.Text == "" || txtConfirmarcontraseña.Text == "")
            {
                lblestado.Text = "Debe completar ambos campos";
                return;
            }

            if (txtConfirmarcontraseña.Text.Length < 8)
            {
                lblestado.Text = "Debe tener al menos 8 carracteres";
                return;
            }

            if (txtNuevacontraseña.Text != txtConfirmarcontraseña.Text)
            {
                lblestado.Text = "Las contraseñas no coinciden";
                return;
            }

            int posicion = -1;

            for (int i = 0; i < frmLogin.nombreusuario.Count; i++)
            {
                if (frmLogin.nombreusuario[i] == txtUsuario.Text)
                {
                    posicion = i;
                    break;
                }
            }

            frmLogin.contraseña[posicion] = txtNuevacontraseña.Text;
            MessageBox.Show("La contraseña se actualizo correctamente", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }
    }
}
