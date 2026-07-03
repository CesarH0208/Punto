using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Punto.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el usuario.");
                txtUser.Focus();
                return;
            }

            if (txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese la contraseña.");
                txtPassword.Focus();
                return;
            }

            try
            {
                Conexion conexion = new Conexion();

                using (MySqlConnection con = conexion.ObtenerConexion())
                {
                    string consulta = @"SELECT nombre_completo
                                        FROM usuarios
                                        WHERE username=@usuario
                                        AND password=@password";

                    MySqlCommand cmd = new MySqlCommand(consulta, con);

                    cmd.Parameters.AddWithValue("@usuario", txtUser.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());

                    MySqlDataReader lector = cmd.ExecuteReader();

                    if (lector.Read())
                    {
                        MessageBox.Show("Bienvenido " + lector["nombre_completo"].ToString());

                        frmPrincipal principal = new frmPrincipal();
                        this.Hide();
                        principal.Show();
                    }
                    else
                    {
                        MessageBox.Show("Usuario o contraseña incorrectos.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión:\n" + ex.Message);
            }
        }
    }
}