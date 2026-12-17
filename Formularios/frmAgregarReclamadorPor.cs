using System;
using System.Windows.Forms;
using PrintSYS.Datos;

namespace PrintSYS.Formularios
{
    public partial class frmAgregarReclamadorPor : Form
    {
        // Id del reclamador recién creado. Lo lee frmGestion para seleccionarlo en el combo.
        public int IdNuevoReclamador { get; private set; }

        public frmAgregarReclamadorPor()
        {
            InitializeComponent();
            txtNombre.MaxLength = ReclamadoPor.LargoMaximoNombre;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string usuarioWindows = txtUsuarioWindows.Text.Trim();

            // 1. Validar que no esté vacío
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Ingrese el nombre del reclamador.", "PrintSYS",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            try
            {
                ReclamadoPor datos = new ReclamadoPor();

                // 2. Evitar duplicados
                if (datos.existeReclamadoPor(nombre))
                {
                    MessageBox.Show("Ya existe un reclamador con el nombre \"" + nombre + "\".", "PrintSYS",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.SelectAll();
                    txtNombre.Focus();
                    return;
                }

                // 2b. Evitar que dos personas tengan el mismo usuario de Windows
                if (usuarioWindows.Length > 0 && datos.existeUsuarioWindows(usuarioWindows))
                {
                    MessageBox.Show("El usuario de Windows \"" + usuarioWindows + "\" ya está asignado a otra persona.", "PrintSYS",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsuarioWindows.SelectAll();
                    txtUsuarioWindows.Focus();
                    return;
                }

                // 3. Guardar y devolver el resultado a quien abrió el formulario
                IdNuevoReclamador = datos.insertarReclamadoPor(nombre, usuarioWindows, chkEsAdmin.Checked);

                MessageBox.Show("Reclamador agregado correctamente.", "PrintSYS",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;   // cierra el formulario e indica "se guardó"
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar el reclamador: " + ex.Message, "PrintSYS",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
