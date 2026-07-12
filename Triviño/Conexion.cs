using System;
using System.Configuration;

namespace Triviño

{
    public class Conexion
    {
        public static string CadenaConexion
        {
            get { return ConfigurationManager.ConnectionStrings["DBExamen"].ConnectionString; }
        }
    }
}