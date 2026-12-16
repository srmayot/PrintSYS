using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using PrintSYS.Datos;

namespace PrintSYS.Formularios
{
    public partial class frmInicio : Form
    {
        public frmInicio()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Normal;
        }

        private void frmInicio_Load(object sender, EventArgs e)
        {
            // Pre-calienta la conexion a la BD en segundo plano mientras el usuario
            // esta en esta pantalla. La primera conexion es la lenta (carga de SqlClient,
            // login, handshake); al cerrarla queda en el pool y frmGestion la reutiliza.
            Task.Run(() =>
            {
                try
                {
                    using (var cn = PrintSYS.Datos.ConexionBD.creaInstancia().ConnectBD()) { }
                }
                catch
                {
                    // Si falla, frmGestion mostrara el error al cargar normalmente
                }
            });
        }

        private void btnEmpezar_Click(object sender, EventArgs e)
        {
            /*frmGestion form2 = new frmGestion();
            this.Hide();    //Oculta el form1
            form2.ShowDialog();
            this.Close();   //Cierra el form1 luego de abrir el 2*/

            // 1. Preguntar a la BD quién es el usuario de Windows actual
            DataRow usuario;
            try
            {
                ReclamadoPor datos = new ReclamadoPor();
                usuario = datos.obtenerUsuarioActual();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar a la base de datos:\n" + ex.Message,
                    "PrintSYS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Si no está en la tabla o está dado de baja, no entra
            if (usuario == null)
            {
                MessageBox.Show("Tu usuario de Windows no tiene acceso a PrintSYS.\n" +
                    "Pedile al administrador que te dé de alta.",
                    "PrintSYS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Guardar quién es, para que lo usen los demás forms
            Sesion.IdUsuario = Convert.ToInt32(usuario["IdReclamadoPor"]);
            Sesion.Nombre = usuario["ReclamadoPor"].ToString();
            Sesion.EsAdmin = Convert.ToBoolean(usuario["EsAdmin"]);

            //Cierra el form sin animación
            frmGestion form2 = new frmGestion();
            form2.FormClosed += (s, args) => this.Close();
            form2.Show();
            this.Hide();
        }
    }
}
