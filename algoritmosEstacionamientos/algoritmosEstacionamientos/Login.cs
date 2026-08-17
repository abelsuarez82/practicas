using algoritmosEstacionamientos;

namespace algoritmosEstacionamientos
{
    public partial class frmLogin : Form
    {
        public static List<string> nombreusuario = new List<string> { "admin001", "egolbert", "lulazarte" };
        public static List<string> contraseña = new List<string> { "admin123", "1234", "5678" };
        public static List<string> tipoUsuario = new List<string> { "Administrador", "Abonado", "Abonado" };
        public static List<bool> primerIngreso = new List<bool> { false, true, false };
        public static List<string> nombre = new List<string> { "Admin", "Emiliano", "Luciana" };
        public static List<string> apellido = new List<string> { "Sistema", "Golbert", "Lazarte" };
        public static List<string> dni = new List<string> { "00000000", "32007141", "32007141" };
        public static List<string> telefono = new List<string> { "1111122222", "3333344444", "5555566666" };
        public static List<string> email = new List<string> { "AdminEstacionamiento@gmail.com", "Emiliano@gmail.com", "Luciana@gmail.com" };
        public static List<string> genero = new List<string> { "masculino", "masculino", "femenino" };
        public static List<string> estacionamientos = new List<string> {"", "Techado", "Semitechado", "Descubierto" };
        public static List<DateTime> fechaNacimiento = new List<DateTime> { new DateTime(1985, 1, 1), new DateTime(1986, 5, 20), new DateTime(1987, 11, 3) };

        public frmLogin()
        {
            InitializeComponent();
        }

        private void lnkRecuperar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmRecupero recupero = new frmRecupero();
            recupero.Show();
            this.Hide();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "")
            {
                MessageBox.Show("Debe ingresar el Nombre", "Atencion", MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtUsuario.Text))
            {
                MessageBox.Show("Debe ingresar el Nombre");
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtContraseña.Text))
            {
                MessageBox.Show("Debe ingresar el Apellido");
                txtContraseña.Focus();
                return;
            }
            string usuarioingresado = txtUsuario.Text.ToLower();

            bool usuarioExiste = false;

            for (int i = 0; i < nombreusuario.Count; i++)
            {
                if (nombreusuario[i] == usuarioingresado)
                {
                    usuarioExiste = true;
                    if (contraseña[i] != txtContraseña.Text)
                    {
                        MessageBox.Show("Contraseña incorrecta", "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtContraseña.Text = "";
                        txtContraseña.Focus();
                        return;
                    }

                    if (primerIngreso[i] == true)
                    {
                        frmCambioContraseña cambio = new frmCambioContraseña(usuarioingresado);
                        cambio.Show();
                        this.Hide();
                    }

                    else if (tipoUsuario[i] == "Administrador")
                    {
                        frmAdministrador administrador = new frmAdministrador(usuarioingresado);
                        administrador.Show();
                        this.Hide();
                    }
                    else
                    {
                        frmPrincipalGeneral general = new frmPrincipalGeneral(usuarioingresado);
                        general.Show();
                        this.Hide();
                    }

                    break;
                }
            }

            if (usuarioExiste == false)
            {
                MessageBox.Show("El usuario ingresado no existe", "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
            }

        }


        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {

            if (chkMostrar.Checked == true)
            {
                if (txtUsuario.Text == "")
                {
                    MessageBox.Show("Debe ingresar el usuario", "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    chkMostrar.Checked = false;
                    txtUsuario.Focus();
                    return;
                }

                txtContraseña.PasswordChar = '\0';

                for (int i = 0; i < nombreusuario.Count; i++)
                {
                    if (nombreusuario[i] == txtUsuario.Text)
                    {
                        txtContraseña.Text = contraseña[i];
                        break;
                    }
                }
            }

            else
            {
                txtContraseña.PasswordChar = '\0';
            }
        }
    }
}
