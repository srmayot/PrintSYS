using PrintSYS.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrintSYS.Formularios
{
    public partial class frmUsuarios : Form
    {
        public frmUsuarios()
        {
            InitializeComponent();
        }

        // Carga (o recarga) la grilla con todos los usuarios
        private void cargarUsuarios()
        {
            try
            {
                ReclamadoPor datos = new ReclamadoPor();
                dgvUsuarios.DataSource = datos.listarUsuarios();
                dgvUsuarios.Columns["IdReclamadoPor"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los usuarios: " + ex.Message,
                    "PrintSYS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            cargarUsuarios();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            using (frmAgregarReclamadorPor formulario = new frmAgregarReclamadorPor())
            {
                // Solo si se guardó (OK) recargamos la grilla
                if (formulario.ShowDialog(this) == DialogResult.OK)
                {
                    cargarUsuarios();
                }
            }
        }
    }
}
