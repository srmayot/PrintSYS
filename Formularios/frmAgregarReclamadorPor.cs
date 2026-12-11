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

                // 3. Guardar y devolver el resultado a quien abrió el formulario
                IdNuevoReclamador = datos.insertarReclamadoPor(nombre);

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
