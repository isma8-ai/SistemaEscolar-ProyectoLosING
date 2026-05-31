using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace SistemaEscolarLosInges
{
    public partial class Form2 : Form
    {

        string tablaActual = "";
        string idSeleccionado = "";
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();

            Form1 login = new Form1();
            login.Show();
        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {

        }

        private void catalogosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void CargarTabla(string nombreTabla)
        {
            try
            {
                Conexion cn = new Conexion();
                SqlConnection con = cn.Conectar();

                string consulta = "SELECT * FROM " + nombreTabla;

                SqlDataAdapter da = new SqlDataAdapter(consulta, con);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvDatos.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void escuelasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tablaActual = "Escuelas";

            lblCampo1.Text = "ID Escuela";
            lblCampo2.Text = "Nombre";

            lblCampo3.Visible = false;
            lblCampo4.Visible = false;
            lblCampo5.Visible = false;

            txtCampo3.Visible = false;
            txtCampo4.Visible = false;
            txtCampo5.Visible = false;

            CargarTabla("Escuelas");
        }

        private void carrerasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tablaActual = "Carreras";

            lblCampo1.Text = "ID Carrera";
            lblCampo2.Text = "ID Escuela";
            lblCampo3.Text = "Nombre";

            lblCampo3.Visible = true;
            txtCampo3.Visible = true;

            lblCampo4.Visible = false;
            lblCampo5.Visible = false;

            txtCampo4.Visible = false;
            txtCampo5.Visible = false;

            CargarTabla("Carreras");
        }

        private void materiasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tablaActual = "Materias";

            lblCampo1.Text = "ID Materia";
            lblCampo2.Text = "ID Carrera";
            lblCampo3.Text = "Nombre";

            lblCampo3.Visible = true;
            txtCampo3.Visible = true;

            lblCampo4.Visible = false;
            lblCampo5.Visible = false;

            txtCampo4.Visible = false;
            txtCampo5.Visible = false;

            CargarTabla("Materias");
        }

        private void profesoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tablaActual = "Profesores";

            lblCampo1.Text = "ID Profesor";
            lblCampo2.Text = "Nombre";
            lblCampo3.Text = "Telefono";
            lblCampo4.Text = "Correo";

            lblCampo3.Visible = true;
            lblCampo4.Visible = true;

            txtCampo3.Visible = true;
            txtCampo4.Visible = true;

            lblCampo5.Visible = false;
            txtCampo5.Visible = false;

            CargarTabla("Profesores");
        }

        private void alumnosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tablaActual = "Alumnos";

            lblCampo1.Text = "Matricula";
            lblCampo2.Text = "Nombre";
            lblCampo3.Text = "Telefono";
            lblCampo4.Text = "Correo";
            lblCampo5.Text = "ID Carrera";

            lblCampo3.Visible = true;
            lblCampo4.Visible = true;
            lblCampo5.Visible = true;

            txtCampo3.Visible = true;
            txtCampo4.Visible = true;
            txtCampo5.Visible = true;

            CargarTabla("Alumnos");
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (tablaActual == "")
            {
                MessageBox.Show("Seleccione un catálogo.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCampo1.Text))
            {
                MessageBox.Show("Complete el Campo 1.");
                txtCampo1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCampo2.Text))
            {
                MessageBox.Show("Complete el Campo 2.");
                txtCampo2.Focus();
                return;
            }

            try
            {
                if (tablaActual == "Escuelas")
                {
                    Conexion cn = new Conexion();
                    SqlConnection con = cn.Conectar();

                    string consulta = "INSERT INTO Escuelas(IdEscuela, Nombre) VALUES(@id, @nombre)";

                    SqlCommand cmd = new SqlCommand(consulta, con);

                    cmd.Parameters.AddWithValue("@id", txtCampo1.Text);
                    cmd.Parameters.AddWithValue("@nombre", txtCampo2.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Escuela guardada correctamente");

                    CargarTabla("Escuelas");

                    txtCampo1.Clear();
                    txtCampo2.Clear();

                    con.Close();


                }
                else if (tablaActual == "Carreras")
                {
                    Conexion cn = new Conexion();
                    SqlConnection con = cn.Conectar();

                    string consulta = "INSERT INTO Carreras(IdCarrera, IdEscuela, Nombre) VALUES(@idCarrera, @idEscuela, @nombre)";

                    SqlCommand cmd = new SqlCommand(consulta, con);

                    cmd.Parameters.AddWithValue("@idCarrera", txtCampo1.Text);
                    cmd.Parameters.AddWithValue("@idEscuela", txtCampo2.Text);
                    cmd.Parameters.AddWithValue("@nombre", txtCampo3.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Carrera guardada correctamente");

                    CargarTabla("Carreras");

                    txtCampo1.Clear();
                    txtCampo2.Clear();
                    txtCampo3.Clear();

                    con.Close();
                }
                else if (tablaActual == "Materias")
                {
                    Conexion cn = new Conexion();
                    SqlConnection con = cn.Conectar();

                    string consulta = "INSERT INTO Materias(IdMateria, IdCarrera, Nombre) VALUES(@idMateria, @idCarrera, @nombre)";

                    SqlCommand cmd = new SqlCommand(consulta, con);

                    cmd.Parameters.AddWithValue("@idMateria", txtCampo1.Text);
                    cmd.Parameters.AddWithValue("@idCarrera", txtCampo2.Text);
                    cmd.Parameters.AddWithValue("@nombre", txtCampo3.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Materia guardada correctamente");

                    CargarTabla("Materias");

                    txtCampo1.Clear();
                    txtCampo2.Clear();
                    txtCampo3.Clear();

                    con.Close();
                }
                else if (tablaActual == "Profesores")
                {
                    Conexion cn = new Conexion();
                    SqlConnection con = cn.Conectar();

                    string consulta = "INSERT INTO Profesores(Nombre, Telefono, Correo) VALUES(@nombre, @telefono, @correo)";

                    SqlCommand cmd = new SqlCommand(consulta, con);

                    cmd.Parameters.AddWithValue("@nombre", txtCampo2.Text);
                    cmd.Parameters.AddWithValue("@telefono", txtCampo3.Text);
                    cmd.Parameters.AddWithValue("@correo", txtCampo4.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Profesor guardado correctamente");

                    CargarTabla("Profesores");

                    txtCampo1.Clear();
                    txtCampo2.Clear();
                    txtCampo3.Clear();
                    txtCampo4.Clear();

                    con.Close();
                }
                else if (tablaActual == "Alumnos")
                {
                    Conexion cn = new Conexion();
                    SqlConnection con = cn.Conectar();

                    string consulta = @"INSERT INTO Alumnos
                       (Matricula, Nombre, Telefono, Correo, IdCarrera)
                       VALUES
                       (@matricula, @nombre, @telefono, @correo, @idCarrera)";

                    SqlCommand cmd = new SqlCommand(consulta, con);

                    cmd.Parameters.AddWithValue("@matricula", txtCampo1.Text);
                    cmd.Parameters.AddWithValue("@nombre", txtCampo2.Text);
                    cmd.Parameters.AddWithValue("@telefono", txtCampo3.Text);
                    cmd.Parameters.AddWithValue("@correo", txtCampo4.Text);
                    cmd.Parameters.AddWithValue("@idCarrera", txtCampo5.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Alumno guardado correctamente");

                    CargarTabla("Alumnos");

                    txtCampo1.Clear();
                    txtCampo2.Clear();
                    txtCampo3.Clear();
                    txtCampo4.Clear();
                    txtCampo5.Clear();

                    con.Close();
                }
            }




            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvDatos.Rows[e.RowIndex];
                idSeleccionado = fila.Cells[0].Value?.ToString();

                txtCampo1.Text = fila.Cells[0].Value?.ToString();
                txtCampo2.Text = fila.Cells[1].Value?.ToString();

                if (fila.Cells.Count > 2)
                    txtCampo3.Text = fila.Cells[2].Value?.ToString();

                if (fila.Cells.Count > 3)
                    txtCampo4.Text = fila.Cells[3].Value?.ToString();

                if (fila.Cells.Count > 4)
                    txtCampo5.Text = fila.Cells[4].Value?.ToString();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (tablaActual == "")
                {
                    MessageBox.Show("Selecciona un catálogo primero.");
                    return;
                }

                if (idSeleccionado == "")
                {
                    MessageBox.Show("Selecciona una fila primero.");
                    return;
                }

                Conexion cn = new Conexion();
                SqlConnection con = cn.Conectar();

                string consulta = "";

                if (tablaActual == "Escuelas")
                    consulta = "UPDATE Escuelas SET Nombre=@c2 WHERE IdEscuela=@id";

                else if (tablaActual == "Carreras")
                    consulta = "UPDATE Carreras SET IdEscuela=@c2, Nombre=@c3 WHERE IdCarrera=@id";

                else if (tablaActual == "Materias")
                    consulta = "UPDATE Materias SET IdCarrera=@c2, Nombre=@c3 WHERE IdMateria=@id";

                else if (tablaActual == "Profesores")
                    consulta = "UPDATE Profesores SET Nombre=@c2, Telefono=@c3, Correo=@c4 WHERE IdProfesor=@id";

                else if (tablaActual == "Alumnos")
                    consulta = "UPDATE Alumnos SET Nombre=@c2, Telefono=@c3, Correo=@c4, IdCarrera=@c5 WHERE Matricula=@id";

                SqlCommand cmd = new SqlCommand(consulta, con);

                cmd.Parameters.AddWithValue("@id", idSeleccionado);
                cmd.Parameters.AddWithValue("@c2", txtCampo2.Text.Trim());
                cmd.Parameters.AddWithValue("@c3", txtCampo3.Text.Trim());
                cmd.Parameters.AddWithValue("@c4", txtCampo4.Text.Trim());
                cmd.Parameters.AddWithValue("@c5", txtCampo5.Text.Trim());

                int filas = cmd.ExecuteNonQuery();

                con.Close();

                if (filas > 0)
                {
                    MessageBox.Show("Registro modificado correctamente.");
                    CargarTabla(tablaActual);
                }
                else
                {
                    MessageBox.Show("No se modificó ningún registro.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (tablaActual == "")
                {
                    MessageBox.Show("Selecciona un catálogo primero.");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Deseas eliminar este registro?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta == DialogResult.No)
                    return;

                Conexion cn = new Conexion();
                SqlConnection con = cn.Conectar();

                string consulta = "";

                if (tablaActual == "Escuelas")
                    consulta = "DELETE FROM Escuelas WHERE IdEscuela = @id";

                else if (tablaActual == "Carreras")
                    consulta = "DELETE FROM Carreras WHERE IdCarrera = @id";

                else if (tablaActual == "Materias")
                    consulta = "DELETE FROM Materias WHERE IdMateria = @id";

                else if (tablaActual == "Profesores")
                    consulta = "DELETE FROM Profesores WHERE IdProfesor = @id";

                else if (tablaActual == "Alumnos")
                    consulta = "DELETE FROM Alumnos WHERE Matricula = @id";

                SqlCommand cmd = new SqlCommand(consulta, con);

                cmd.Parameters.AddWithValue("@id", txtCampo1.Text.Trim());

                int filas = cmd.ExecuteNonQuery();

                if (filas > 0)
                {
                    MessageBox.Show("Registro eliminado correctamente");

                    CargarTabla(tablaActual);

                    txtCampo1.Clear();
                    txtCampo2.Clear();
                    txtCampo3.Clear();
                    txtCampo4.Clear();
                    txtCampo5.Clear();
                }
                else
                {
                    MessageBox.Show("No se encontró el registro.");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}