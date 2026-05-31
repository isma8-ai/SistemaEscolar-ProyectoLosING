using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace SistemaEscolarLosInges
{

    public partial class Form1 : Form

    {
        bool mostrarPassword = false;
        public Form1()
        {
            InitializeComponent();

            txtUsuario.Text = "Usuario";
            txtUsuario.ForeColor = Color.Gray;

            txtPassword.Text = "Contraseña";
            txtPassword.ForeColor = Color.Gray;
        }


        private void txtUsuario_Enter(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "Usuario")
            {
                txtUsuario.Clear();
                txtUsuario.ForeColor = Color.Black;
            }
        }

        private void txtUsuario_Leave(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "")
            {
                txtUsuario.Text = "Usuario";
                txtUsuario.ForeColor = Color.Gray;
            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Contraseña")
            {
                txtPassword.Clear();
                txtPassword.ForeColor = Color.Black;
                txtPassword.PasswordChar = '*';
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (txtPassword.Text == "")
            {
                txtPassword.PasswordChar = '\0';
                txtPassword.Text = "Contraseña";
                txtPassword.ForeColor = Color.Gray;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                Conexion cn = new Conexion();
                SqlConnection con = cn.Conectar();
                MessageBox.Show("Base conectada: " + con.Database + "\nServidor: " + con.DataSource);

                string consulta = "SELECT COUNT(*) FROM Usuarios WHERE Usuario=@usuario AND Password=@password";

                SqlCommand cmd = new SqlCommand(consulta, con);

                cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                int resultado = (int)cmd.ExecuteScalar();

                if (resultado > 0)
                {
                    MessageBox.Show("Bienvenido");
                    Form2 menu = new Form2();
                    menu.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void text_TextChanged(object sender, EventArgs e)
        {

        }

        private void picOjo_Click(object sender, EventArgs e)
        {
            mostrarPassword = !mostrarPassword;

            if (mostrarPassword)
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                if (txtPassword.Text != "Contraseña")
                    txtPassword.PasswordChar = '*';
            }
        }
    }
}
