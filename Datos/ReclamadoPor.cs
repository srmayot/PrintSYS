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
    public class ReclamadoPor
    {
        public DataTable listarReclamadoPor(int? idIncluir = null)
        {
            SqlDataReader resultado;
            DataTable tabla = new DataTable();
            SqlConnection sqlcon = new SqlConnection();

            try
            {
                sqlcon = ConexionBD.creaInstancia().ConnectBD();
                SqlCommand comando = new SqlCommand("SP_LISTAR_RECLAMADO_POR", sqlcon);
                comando.CommandType = CommandType.StoredProcedure;
                // Opcional: incluir a esta persona aunque esté inactiva (para reclamos viejos)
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

        // Largo máximo de la columna ReclamadoPor (varchar(50) en la BD)
        public const int LargoMaximoNombre = 50;

        // Largo máximo de la columna UsuarioWindows (varchar(100) en la BD)
        public const int LargoMaximoUsuarioWindows = 100;

        // Devuelve true si ya existe un reclamador con ese nombre.
        // La intercalación de la columna (Modern_Spanish_CI_AS) no distingue
        // mayúsculas: "sergio mayot" y "Sergio Mayot" se consideran iguales.
        public bool existeReclamadoPor(string nombre)
        {
            using (SqlConnection sqlcon = ConexionBD.creaInstancia().ConnectBD())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM TB_ReclamadoPor WHERE ReclamadoPor = @Nombre", sqlcon))
            {
                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, LargoMaximoNombre).Value = nombre;
                int cantidad = (int)cmd.ExecuteScalar();
                return cantidad > 0;
            }
        }

        // Devuelve true si ese usuario de Windows ya está asignado a alguien
        // (activo o no: el índice único de la BD no permite repetirlo).
        public bool existeUsuarioWindows(string usuarioWindows)
        {
            using (SqlConnection sqlcon = ConexionBD.creaInstancia().ConnectBD())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM TB_ReclamadoPor WHERE UsuarioWindows = @UsuarioWindows", sqlcon))
            {
                cmd.Parameters.Add("@UsuarioWindows", SqlDbType.VarChar, LargoMaximoUsuarioWindows).Value = usuarioWindows;
                int cantidad = (int)cmd.ExecuteScalar();
                return cantidad > 0;
            }
        }

        // Inserta un nuevo usuario/reclamador y devuelve el Id generado por la BD.
        // usuarioWindows es opcional: si viene vacío se guarda NULL.
        // Si algo falla lanza la excepción: el formulario decide qué mostrar.
        public int insertarReclamadoPor(string nombre, string usuarioWindows = null, bool esAdmin = false)
        {
            using (SqlConnection sqlcon = ConexionBD.creaInstancia().ConnectBD())
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO TB_ReclamadoPor (ReclamadoPor, UsuarioWindows, EsAdmin) " +
                "OUTPUT INSERTED.IdReclamadoPor " +
                "VALUES (@Nombre, @UsuarioWindows, @EsAdmin)", sqlcon))
            {
                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, LargoMaximoNombre).Value = nombre;

                // Vacío -> NULL: el índice único admite varios NULL pero no dos ''
                cmd.Parameters.Add("@UsuarioWindows", SqlDbType.VarChar, LargoMaximoUsuarioWindows).Value =
                    string.IsNullOrWhiteSpace(usuarioWindows) ? (object)DBNull.Value : usuarioWindows.Trim();

                cmd.Parameters.Add("@EsAdmin", SqlDbType.Bit).Value = esAdmin;

                return (int)cmd.ExecuteScalar();
            }
        }

        // Busca al usuario de Windows que está usando la app.
        // Devuelve su fila si existe y está activo; si no, devuelve null.
        public DataRow obtenerUsuarioActual()
        {
            using (SqlConnection sqlcon = ConexionBD.creaInstancia().ConnectBD())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT IdReclamadoPor, ReclamadoPor, EsAdmin " +
                "FROM TB_ReclamadoPor " +
                "WHERE UsuarioWindows = SUSER_SNAME() AND Activo = 1", sqlcon))
            {
                DataTable tabla = new DataTable();
                tabla.Load(cmd.ExecuteReader());

                if (tabla.Rows.Count == 1)
                    return tabla.Rows[0];

                return null;
            }
        }
        // Lista TODOS los usuarios (activos e inactivos) para la pantalla de administración.
        public DataTable listarUsuarios()
        {
            using (SqlConnection sqlcon = ConexionBD.creaInstancia().ConnectBD())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT IdReclamadoPor, ReclamadoPor AS Nombre, UsuarioWindows, EsAdmin, Activo " +
                "FROM TB_ReclamadoPor " +
                "ORDER BY Activo DESC, ReclamadoPor", sqlcon))
            {
                DataTable tabla = new DataTable();
                tabla.Load(cmd.ExecuteReader());
                return tabla;
            }
        }
        // Activa (true) o desactiva (false) a un usuario. Es baja lógica: no se borra nada.
        public void cambiarActivo(int idReclamadoPor, bool activo)
        {
            using (SqlConnection sqlcon = ConexionBD.creaInstancia().ConnectBD())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE TB_ReclamadoPor SET Activo = @Activo WHERE IdReclamadoPor = @Id", sqlcon))
            {
                cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idReclamadoPor;
                cmd.ExecuteNonQuery();
            }
        }

        // Cuenta cuántos administradores activos hay. Sirve para no dejar la app sin admin.
        public int contarAdminsActivos()
        {
            using (SqlConnection sqlcon = ConexionBD.creaInstancia().ConnectBD())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM TB_ReclamadoPor WHERE EsAdmin = 1 AND Activo = 1", sqlcon))
            {
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
