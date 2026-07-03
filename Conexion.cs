using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Punto
{
    internal class Conexion
    {
        private string cadenaConexion =
            "Server=localhost;" +
            "Database=PuntoDB;" +
            "User ID=root;" +
            "Password=;" +
            "Port=3306;" +
            "SslMode=None;";

        public MySqlConnection ObtenerConexion()
        {
            MySqlConnection conexion = new MySqlConnection(cadenaConexion);
            conexion.Open();
            return conexion;
        }
    }
}
