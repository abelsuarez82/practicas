using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace algoritmosEstacionamientos
{
    public partial class frmCambioContraseña : Form
    {
        private string usuarioLogueado;
        public frmCambioContraseña(string usuario)
        {
            InitializeComponent();
            usuarioLogueado = usuario;
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (txtNuevacontraseña.Text == "" || txtConfirmarcontraseña.Text == "")
            {
                lblMensaje.Text = "Debe completar ambos campos";
                return;
            }

            if (txtNuevacontraseña.Text.Length < 8)
            {
                lblMensaje.Text = "La contraseña debe tener 8 carracteres";
                return;
            }

            if (txtNuevacontraseña.Text != txtConfirmarcontraseña.Text)
            {
                lblMensaje.Text = "La contraseña no coicide";
                return;
            }
            int posicion = -1;

            for (int i = 0; i < frmLogin.nombreusuario.Count; i++)
            {
                if (frmLogin.nombreusuario[i] == usuarioLogueado)
                {
                    posicion = i;
                    break;
                }
            }
            frmLogin.contraseña[posicion] = txtNuevacontraseña.Text;
            frmLogin.primerIngreso[posicion] = false;

            MessageBox.Show("La contraseña se actualizo correctamente", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (frmLogin.tipoUsuario[posicion] == "Administrador")
            {
                frmAdministrador administrador = new frmAdministrador(usuarioLogueado);
                administrador.Show();
                this.Hide();
            }

            else
            {
                frmPrincipalGeneral general = new frmPrincipalGeneral(usuarioLogueado);
                general.Show();
                this.Hide();
            }
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMostrar.Checked == true)
            {
                txtNuevacontraseña.PasswordChar = '\0';
                txtConfirmarcontraseña.PasswordChar= '\0';
            }

            else 
            {
                txtNuevacontraseña.PasswordChar = '•';
                txtConfirmarcontraseña.PasswordChar = '•';
            }
        }
    }
}
