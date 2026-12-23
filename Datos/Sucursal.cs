using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrintSYS.Datos
{
    public class Sucursal
    {
        public DataTable listarSucursal(int? idIncluir = null)
        {
            SqlDataReader resultado;
            DataTable tabla = new DataTable();
            SqlConnection sqlcon = new SqlConnection();

            try
            {
                sqlcon = ConexionBD.creaInstancia().ConnectBD();
                SqlCommand comando = new SqlCommand("SP_LISTAR_SUCURSALES", sqlcon);
                comando.CommandType = CommandType.StoredProcedure;

                // Opcional: incluir esta sucursal aunque esté inactiva (para reclamos viejos)
                comando.Parameters.Add("@IdIncluir", SqlDbType.Int).Value =
                    idIncluir.HasValue ? (object)idIncluir.Value : DBNull.Value;

                //sqlcon.Open();

                resultado = comando.ExecuteReader();
                tabla.Load(resultado);

                return tabla;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en cargar la Lista " + ex.Message, "PrintSYS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
            finally
            {
                if (sqlcon.State == ConnectionState.Open)
                {
                    sqlcon.Close();
                }
            }
        }

        // Máximo de letras que acepta la columna Sucursal en la BD
        public const int LargoMaximoNombre = 50;

        // Lista TODAS las sucursales (activas e inactivas) para la pantalla de administración
        public DataTable listarTodasSucursales()
        {
            using (SqlConnection sqlcon = ConexionBD.creaInstancia().ConnectBD())
            using (SqlCommand cmd = new SqlCommand("SP_LISTAR_TODAS_SUCURSALES", sqlcon))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                DataTable tabla = new DataTable();
                tabla.Load(cmd.ExecuteReader());
                return tabla;
            }
        }

        // Agrega una sucursal y devuelve su Id.
        // Si el nombre ya existe, la BD lanza el error 50001 y el formulario lo muestra.
        public int insertarSucursal(string nombre)
        {
            using (SqlConnection sqlcon = ConexionBD.creaInstancia().ConnectBD())
            using (SqlCommand cmd = new SqlCommand("SP_INSERTAR_SUCURSAL", sqlcon))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Sucursal", SqlDbType.VarChar, LargoMaximoNombre).Value = nombre;
                return (int)cmd.ExecuteScalar();
            }
        }

        // Activa (true) o desactiva (false) una sucursal
        public void cambiarActivo(int idSuc, bool activo)
        {
            using (SqlConnection sqlcon = ConexionBD.creaInstancia().ConnectBD())
            using (SqlCommand cmd = new SqlCommand("SP_CAMBIAR_ACTIVO_SUCURSAL", sqlcon))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IdSuc", SqlDbType.Int).Value = idSuc;
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
