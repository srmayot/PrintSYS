using PrintSYS.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace PrintSYS.Formularios
{
    public partial class frmSucursales : Form
    {
        public frmSucursales()
        {
            InitializeComponent();
            txtNombre.MaxLength = Sucursal.LargoMaximoNombre;
        }

        private void cargarSucursales()
        {
            try
            {
                Sucursal datos = new Sucursal();
                dgvSucursales.DataSource = datos.listarTodasSucursales();
                dgvSucursales.Columns["IdSuc"].Visible = false;
                aplicarFiltro();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las sucursales: " + ex.Message,
                    "PrintSYS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Filtra la grilla según lo escrito en txtNombre (en memoria, sin ir a la BD)
        private void aplicarFiltro()
        {
            DataTable tabla = dgvSucursales.DataSource as DataTable;
            if (tabla == null) return;

            // Quitamos caracteres que el filtro interpreta como especiales
            string texto = txtNombre.Text.Trim()
                .Replace("'", "''")
                .Replace("[", "").Replace("]", "")
                .Replace("*", "").Replace("%", "");

            tabla.DefaultView.RowFilter = texto.Length == 0
                ? ""
                : "Sucursal LIKE '%" + texto + "%'";
        }

        private void frmSucursales_Load(object sender, EventArgs e)
        {
            cargarSucursales();
        }

        private void dgvSucursales_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSucursales.CurrentRow == null)
            {
                btnActivarDesactivar.Enabled = false;
                return;
            }

            bool activo = Convert.ToBoolean(dgvSucursales.CurrentRow.Cells["Activo"].Value);
            btnActivarDesactivar.Enabled = true;
            btnActivarDesactivar.Text = activo ? "Desactivar" : "Activar";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();

            if (nombre.Length == 0)
            {
                MessageBox.Show("Ingrese el nombre de la sucursal.", "PrintSYS",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            try
            {
                Sucursal datos = new Sucursal();
                datos.insertarSucursal(nombre);

                txtNombre.Clear();
                cargarSucursales();
            }
            catch (SqlException ex) when (ex.Number >= 50000)
            {
                // El nombre ya existe: es el THROW que pusimos en SP_INSERTAR_SUCURSAL
                MessageBox.Show(ex.Message, "PrintSYS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.SelectAll();
                txtNombre.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar la sucursal: " + ex.Message, "PrintSYS",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActivarDesactivar_Click(object sender, EventArgs e)
        {
            if (dgvSucursales.CurrentRow == null) return;

            DataGridViewRow fila = dgvSucursales.CurrentRow;
            int id = Convert.ToInt32(fila.Cells["IdSuc"].Value);
            string nombre = fila.Cells["Sucursal"].Value.ToString();
            bool activo = Convert.ToBoolean(fila.Cells["Activo"].Value);

            // Preguntar antes, por si fue un clic sin querer
            string accion = activo ? "desactivar" : "activar";
            if (MessageBox.Show("¿Seguro que querés " + accion + " la sucursal " + nombre + "?", "PrintSYS",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Sucursal datos = new Sucursal();
                datos.cambiarActivo(id, !activo);
                cargarSucursales();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cambiar el estado: " + ex.Message, "PrintSYS",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            aplicarFiltro();
        }
    }
}
