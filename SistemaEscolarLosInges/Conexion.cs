using System.Data.SqlClient;

namespace SistemaEscolarLosInges
{
    internal class Conexion
    {
        string cadena = @"Server=.\SQLEXPRESS;Database=Escuela;Integrated Security=True;TrustServerCertificate=True";

        public SqlConnection Conectar()
        {
            SqlConnection con = new SqlConnection(cadena);
            con.Open();
            return con;
        }
    }
}