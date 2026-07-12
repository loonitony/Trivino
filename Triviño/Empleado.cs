using System.Data;
using System.Data.SqlClient;
using System;


namespace Triviño
{
    public class Empleado
    {
        public string Rut { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Sueldo { get; set; }
        public int Bono { get; set; }

        public int CalcularBono(int sueldo)
        {
            if (sueldo < 1000000)
            {
                return (int)(sueldo * 0.20); 
            }
            else
            {
                return (int)(sueldo * 0.10); 
            }
        }

        public bool InsertarEmpleado()
        {
            if (string.IsNullOrEmpty(Rut) || string.IsNullOrEmpty(Nombre) || string.IsNullOrEmpty(Apellido) || Sueldo <= 0)
            {
                return false;
            }

            this.Bono = CalcularBono(this.Sueldo);

            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                string query = "INSERT INTO EMPLEADO (RUT, NOMBRE, APELLIDO, SUELDO, BONO) VALUES (@Rut, @Nombre, @Apellido, @Sueldo, @Bono)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Rut", this.Rut);
                    cmd.Parameters.AddWithValue("@Nombre", this.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", this.Apellido);
                    cmd.Parameters.AddWithValue("@Sueldo", this.Sueldo);
                    cmd.Parameters.AddWithValue("@Bono", this.Bono);

                    con.Open();
                    int filasAfectadas = cmd.ExecuteNonQuery();
                    return filasAfectadas > 0;
                }
            }
        }

        public DataTable BuscarPorNombre(string nombreBusqueda)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.CadenaConexion))
            {
                string query = "SELECT RUT, NOMBRE, APELLIDO, SUELDO, BONO FROM EMPLEADO WHERE NOMBRE LIKE @Nombre + '%'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", nombreBusqueda);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }
    }
}