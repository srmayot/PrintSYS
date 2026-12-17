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
            using (frmAgregarReclamadoPor formulario = new frmAgregarReclamadoPor())
            {
                // Solo si se guardó (OK) recargamos la grilla
                if (formulario.ShowDialog(this) == DialogResult.OK)
                {
                    cargarUsuarios();
                }
            }
        }

        private void btnActivarDesactivar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null) return;

            DataGridViewRow fila = dgvUsuarios.CurrentRow;
            int id = Convert.ToInt32(fila.Cells["IdReclamadoPor"].Value);
            string nombre = fila.Cells["Nombre"].Value.ToString();
            bool activo = Convert.ToBoolean(fila.Cells["Activo"].Value);
            bool esAdmin = Convert.ToBoolean(fila.Cells["EsAdmin"].Value);

            // Preguntar antes, por si fue un clic sin querer
            string accion = activo ? "desactivar" : "activar";
            if (MessageBox.Show("¿Seguro que querés " + accion + " a " + nombre + "?", "PrintSYS",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                ReclamadoPor datos = new ReclamadoPor();

                // Red de seguridad: nunca dejar la app sin admin
                if (activo && esAdmin && datos.contarAdminsActivos() <= 1)
                {
                    MessageBox.Show("No se puede desactivar al último administrador.", "PrintSYS",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                datos.cambiarActivo(id, !activo);
                cargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cambiar el estado: " + ex.Message, "PrintSYS",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            // Si no hay ninguna fila elegida, el botón no tiene sentido
            if (dgvUsuarios.CurrentRow == null)
            {
                btnActivarDesactivar.Enabled = false;
                return;
            }

            bool activo = Convert.ToBoolean(dgvUsuarios.CurrentRow.Cells["Activo"].Value);

            // Nadie puede desactivarse a sí mismo (evita quedarse afuera de la app)
            int idElegido = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["IdReclamadoPor"].Value);
            btnActivarDesactivar.Enabled = idElegido != Sesion.IdUsuario;
            btnActivarDesactivar.Text = activo ? "Desactivar" : "Activar";
        }
    }
}
