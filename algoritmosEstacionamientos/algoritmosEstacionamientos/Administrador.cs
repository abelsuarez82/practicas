using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace algoritmosEstacionamientos
{
    public partial class frmAdministrador : Form
    {
        private string usuarioLogueado;
        public frmAdministrador(string usuario)
        {
            InitializeComponent();
            usuarioLogueado = usuario;
        }

        private void frmAdministrador_Load(object sender, EventArgs e)
        {
            lblBienvenido.Text = " Bienvenido " + usuarioLogueado;
            for (int i = 0; i < frmLogin.nombreusuario.Count; i++)
            {
                if (frmLogin.nombreusuario[i] != usuarioLogueado)
                {
                    cmbUsuarios.Items.Add(frmLogin.nombreusuario[i]);
                }
            }
        }

        private void btnCerrarsesion_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }

        private void btnEditarperfil_Click(object sender, EventArgs e)
        {
            frmEditarPerfil editar = new frmEditarPerfil(usuarioLogueado, true);
            editar.Show();
            this.Hide();
        }

        private void btnEditarusuario_Click(object sender, EventArgs e)
        {
            if (cmbUsuarios.Text == "")
            {
                MessageBox.Show("Seleccione un usuario", "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmEditarPerfil editar = new frmEditarPerfil(cmbUsuarios.Text, false);
            editar.Show();
            this.Hide();
        }

        private void btnRegistrarusuario_Click(object sender, EventArgs e)
        {
            frmRegistrarusuario registrar = new frmRegistrarusuario();
            registrar.Show();
            this.Hide();
        }
    }
}
