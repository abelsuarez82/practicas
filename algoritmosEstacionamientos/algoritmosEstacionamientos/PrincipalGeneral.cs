using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace algoritmosEstacionamientos
{
    public partial class frmPrincipalGeneral : Form
    {

        private string usuarioLogueado;
        public frmPrincipalGeneral(string usuario)
        {
            InitializeComponent();
            usuarioLogueado = usuario;
        }

        private void frmPrincipalGeneral_Load(object sender, EventArgs e)
        {
            lblBienvenido.Text = "Bienvenido, " + usuarioLogueado;
        }

        private void btnCerrarsesion_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }

        private void btnEditarperfil_Click(object sender, EventArgs e)
        {
            frmEditarPerfil editar = new frmEditarPerfil(usuarioLogueado,true);
            editar.Show();
            this.Hide();
        }
    }
}
