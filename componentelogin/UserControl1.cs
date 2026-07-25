namespace componentelogin
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (usuario.Length > 0)
            {

                if (pass.Length > 0)
                {
                    if (usuario == "admin" && pass == "1234")
                    {
                        // Abrimos la siguiente ventana (FrmDirectorioTelefonico)
                        // MisFunciones.mensajeAlerta("Bienvenido al sistemas");
                        txtUsuario.Clear();
                        txtPassword.Clear();
                        

                        this.Hide();// ocultar login
                       
                    }
                    else
                    {
                        MisFunciones.mensajeAlerta("Verifica tus datos");
                        txtUsuario.Text = "";
                        txtPassword.Text = "";
                        txtUsuario.Focus();
                    }
                }
                else
                {
                    MisFunciones.mensajeAlerta("Agrega tu contraseña");
                    txtPassword.Focus();
                }
            }
            else
            {
                MisFunciones.mensajeAlerta("Agrega tu usuario");
                txtUsuario.Focus();
            }
        }
    }
}
