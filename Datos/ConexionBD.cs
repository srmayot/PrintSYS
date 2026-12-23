using System;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace PrintSYS.Datos
{
    public class ConexionBD
    {
        private static ConexionBD conn = null;

        // Desde Visual Studio (Debug) se usa la base de PRUEBAS;
        // la app publicada (Release) usa la base REAL.
#if DEBUG
        private const string NombreConexion = "PrintSYS.cn.pruebas";
#else
        private const string NombreConexion = "PrintSYS.cn";
#endif

        public ConexionBD() { }

        public SqlConnection ConnectBD()
        {
            SqlConnection conexionSQL = new SqlConnection();

            string cadena = ConfigurationManager
                .ConnectionStrings[NombreConexion].ConnectionString;

            conexionSQL.ConnectionString = cadena;
            conexionSQL.Open();

            return conexionSQL;
        }

        public static ConexionBD creaInstancia()
        {
            if (conn == null)
                conn = new ConexionBD();
            return conn;
        }
    }
}