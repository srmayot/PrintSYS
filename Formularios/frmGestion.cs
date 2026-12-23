using ClosedXML.Excel;
using PrintSYS.Datos;
using System;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PrintSYS.Formularios
{
    public partial class frmGestion : Form
    {
        int idImpresora = 0;
        public frmGestion()
        {
            InitializeComponent();
        }

        // Ultimo texto consultado, para no repetir la misma busqueda
        private string ultimaBusqueda = null;

        #region "METODOS"
        //Cargar Reclamos en el Dgv
        private void cargarReclamos(string cBusqueda)
        {
            ultimaBusqueda = cBusqueda;
            Impresora reclamos = new Impresora();
            dgvLista.DataSource = reclamos.listarReclamos(cBusqueda);

            // OCULTAR IDS en el dgv
            dgvLista.Columns["Id_Suc"].Visible = false;
            dgvLista.Columns["Id_Cargo"].Visible = false;
            dgvLista.Columns["Id_ReclamadoA"].Visible = false;
            dgvLista.Columns["Id_ReclamadoPor"].Visible = false;
            dgvLista.Columns["Id_MedioRec"].Visible = false;
            dgvLista.Columns["Id_Reserva"].Visible = false;
            dgvLista.Columns["Id_Estado"].Visible = false;
        }

        private void limpiarFormulario()
        {
            cmbModelo.SelectedIndex = -1;
            txtSerial.Clear();
            cargarSucursal(); // Recarga solo activas (saca la inactiva que se agregó al editar)
            txtDetalles.Clear();
            txtIP.Clear();
            txtNroTicket.Clear();
            txtNombrContc.Clear();
            txtTelContc.Clear();
            cmbCargoContc.SelectedIndex = -1;
            cmbReclamadoA.SelectedIndex = -1;
            cmbMedioRec.SelectedIndex = -1;
            cargarReclamadoPor();
            cmbReclamdoPor.SelectedValue = Sesion.IdUsuario; // Por defecto, quien usa la app
            cmbImpReserva.SelectedIndex = -1;
            cmbEstadoReclamo.SelectedIndex = -1;
            txtObs.Clear();
            txtDiasAtraso.Clear();

            dtpFechaInicio.Value = DateTime.Today;
            dtpFechaFin.Value = DateTime.Today;
            dtpFechaFin.Checked = false;
            dtpFechaFin.Format = DateTimePickerFormat.Custom;
            idImpresora = 0; // Vuelve a modo "nuevo": si estaba editando, Guardar ya no sobrescribe ese reclamo
        }

        //Formato de la lista del Dgv
        private void formatoListaReclamos()
        {
            // Encabezados legibles (se ven en la grilla y se copian al Excel)
            dgvLista.Columns["NroSerial"].HeaderText = "Nro. serie";
            dgvLista.Columns["DetalleProblema"].HeaderText = "Detalle del problema";
            dgvLista.Columns["NroTicket"].HeaderText = "Nro. ticket";
            dgvLista.Columns["Nombre"].HeaderText = "Contacto";
            dgvLista.Columns["Telefono"].HeaderText = "Teléfono";
            dgvLista.Columns["Reclamado_A"].HeaderText = "Reclamado a";
            dgvLista.Columns["MedioReclamo"].HeaderText = "Medio de reclamo";
            dgvLista.Columns["Reclamado_Por"].HeaderText = "Reclamado por";
            dgvLista.Columns["Fecha_Inicio_Rec"].HeaderText = "Fecha inicio";
            dgvLista.Columns["Reserva"].HeaderText = "Imp. reserva";
            dgvLista.Columns["Fecha_Fin_Rec"].HeaderText = "Fecha fin";
            dgvLista.Columns["Observacion"].HeaderText = "Observación";
            dgvLista.Columns["DiasAtrasados"].HeaderText = "Días atrasados";

            // Ancho según el contenido (se calcula después de poner los encabezados,
            // porque el encabezado también cuenta para el ancho)
            dgvLista.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            // Tope para las columnas de texto largo, así no ocupan media pantalla
            limitarAncho("DetalleProblema", 300);
            limitarAncho("Observacion", 250);
        }

        // Si la columna quedó más ancha que el máximo, la achica al máximo
        private void limitarAncho(string columna, int maximo)
        {
            if (dgvLista.Columns[columna].Width > maximo)
            {
                dgvLista.Columns[columna].Width = maximo;
            }
        }

        //Cargar Modelos CMB
        private void cargarModelo()
        {
            ModeloImp dato = new ModeloImp();
            cmbModelo.DataSource = dato.listarModelos();
            cmbModelo.ValueMember = "IdModelo";
            cmbModelo.DisplayMember = "Modelo";
            cmbModelo.SelectedIndex = -1;
        }

        //Cargar Sucursal CMB
        private void cargarSucursal(int? idIncluir = null)
        {
            Sucursal dato = new Sucursal();
            cmbSucursal.DataSource = dato.listarSucursal(idIncluir);
            cmbSucursal.ValueMember = "IdSuc";
            cmbSucursal.DisplayMember = "Sucursal";
            cmbSucursal.SelectedIndex = -1;
        }
        //Cargar Cargos CMB
        private void cargarCargos()
        {
            Cargos dato = new Cargos();
            cmbCargoContc.DataSource = dato.listarCargos();
            cmbCargoContc.ValueMember = "IdCargo";
            cmbCargoContc.DisplayMember = "Cargo";
            cmbCargoContc.SelectedIndex = -1;
            ;
        }
        //Cargar Reclamado A ComboBox
        public void cargarReclamadoA()
        {
            ReclamadoA dato = new ReclamadoA();
            cmbReclamadoA.DataSource = dato.listarReclamadoA();
            cmbReclamadoA.ValueMember = "IdReclamadoA";
            cmbReclamadoA.DisplayMember = "ReclamadoA";
            cmbReclamadoA.SelectedIndex = -1;
        }
        //Cargar MedioReclamo CMB
        public void cargarMedioReclamo()
        {
            MedioRec medio = new MedioRec();
            cmbMedioRec.DataSource = medio.listarMedioReclamo();
            cmbMedioRec.ValueMember = "IdMedio";
            cmbMedioRec.DisplayMember = "MedioReclamo";
            cmbMedioRec.SelectedIndex = -1;
        }
        //Cargar Reclamado/por CMB
        public void cargarReclamadoPor(int? idIncluir = null)
        {
            ReclamadoPor dato = new ReclamadoPor();
            cmbReclamdoPor.DataSource = dato.listarReclamadoPor(idIncluir);
            cmbReclamdoPor.ValueMember = "IdReclamadoPor";
            cmbReclamdoPor.DisplayMember = "ReclamadoPor";
            cmbReclamdoPor.SelectedIndex = -1;
        }


        #endregion

        private void frmGestion_Load(object sender, EventArgs e)
        {
            // El menú Administración solo lo ve el admin (TL)
            usuariosToolStripMenuItem.Visible = Sesion.EsAdmin;

            // Versión instalada por ClickOnce (desde Visual Studio no existe)
            string version = Environment.GetEnvironmentVariable("ClickOnce_CurrentVersion");
            toolStripStatusLabel1.Text = version != null
                ? "Versión " + version
                : "Versión de desarrollo - BD de PRUEBAS";

            cargarReclamos("%");
            formatoListaReclamos();

            cargarModelo();
            cargarSucursal();
            cargarCargos();
            cargarReclamadoA();
            cargarMedioReclamo();
            cargarReclamadoPor();
            cmbReclamdoPor.SelectedValue = Sesion.IdUsuario; // Por defecto, quien usa la app
            configurarOrdenTab();

            dtpFechaInicio.CustomFormat = "dd/MM/yyyy";
            dtpFechaInicio.Format = DateTimePickerFormat.Custom;

            // --- CONFIGURACIÓN CORRECTA DE LA FECHA DE FIN ---
            dtpFechaFin.ShowCheckBox = true; // 1. Obligatorio para permitir que quede "vacío" (desmarcado)
            dtpFechaFin.Format = DateTimePickerFormat.Custom;
            dtpFechaFin.CustomFormat = "dd/MM/yyyy";
            dtpFechaFin.Checked = false; // 2. Arranca desmarcado por defecto (reclamo abierto)
                                         // ------------------------------------------------

            DataTable dt = new DataTable();
            dt.Columns.Add("Id");
            dt.Columns.Add("Texto");

            dt.Rows.Add(1, "SI");
            dt.Rows.Add(2, "NO");

            cmbImpReserva.DataSource = dt;
            cmbImpReserva.DisplayMember = "Texto";
            cmbImpReserva.ValueMember = "Id";
            cmbImpReserva.SelectedIndex = -1;

            Estado obj = new Estado();
            cmbEstadoReclamo.DataSource = obj.listarEstado();
            cmbEstadoReclamo.ValueMember = "IdEstado";
            cmbEstadoReclamo.DisplayMember = "Estado";
            cmbEstadoReclamo.SelectedIndex = -1;

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Abre la cola de Znuny (URL configurada en App.config)
        private void linkOtrs_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string url = ConfigurationManager.AppSettings["ZnunyURL"];

            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri uri) ||
        (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                MessageBox.Show("No está configurada la URL de Znuny (clave 'ZnunyUrl' en el archivo de configuración).",
                    "PrintSYS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = uri.AbsoluteUri,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir el enlace: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // =========================
            // VALIDACIONES BÁSICAS
            // =========================
            string errores = "";

            // OBLIGATORIOS PRINCIPALES
            if (cmbSucursal.SelectedIndex == -1)
                errores += "- Sucursal\n";

            if (cmbModelo.SelectedIndex == -1)
                errores += "- Modelo\n";

            if (string.IsNullOrWhiteSpace(txtSerial.Text))
                errores += "- Nro Serial\n";

            if (string.IsNullOrWhiteSpace(txtDetalles.Text))
                errores += "- Detalle del problema\n";

            if (cmbEstadoReclamo.SelectedIndex == -1)
                errores += "- Estado\n";

            // FOREIGN KEYS OBLIGATORIOS
            if (cmbReclamadoA.SelectedIndex == -1)
                errores += "- Reclamado A\n";

            if (cmbReclamdoPor.SelectedIndex == -1)
                errores += "- Reclamado Por\n";

            if (cmbMedioRec.SelectedIndex == -1)
                errores += "- Medio de Reclamo\n";

            if (cmbCargoContc.SelectedIndex == -1)
                errores += "- Cargo\n";

            if (cmbImpReserva.SelectedIndex == -1)
                errores += "- Reserva\n";

            // DATOS DE CONTACTO
            if (string.IsNullOrWhiteSpace(txtNombrContc.Text))
                errores += "- Nombre de contacto\n";

            if (string.IsNullOrWhiteSpace(txtTelContc.Text))
                errores += "- Teléfono\n";

            // --- VALIDACIONES DE CONTENIDO TÉCNICO Y FECHAS ---

            // 1. Validar formato de IP
            if (string.IsNullOrWhiteSpace(txtIP.Text))
            {
                errores += "- IP (Campo vacío)\n";
            }
            else if (!System.Net.IPAddress.TryParse(txtIP.Text.Trim(), out _))
            {
                errores += "- IP (Formato inválido)\n";
            }

            // 2. Validar N° de Ticket (exactamente 8 dígitos numéricos)
            string ticketValidacion = txtNroTicket.Text.Trim();
            if (string.IsNullOrWhiteSpace(ticketValidacion))
            {
                errores += "- N° Ticket (Campo vacío)\n";
            }
            else if (ticketValidacion.Length != 8 || !ticketValidacion.All(char.IsDigit))
            {
                errores += "- N° Ticket (Debe tener exactamente 8 dígitos numéricos)\n";
            }

            // 3. Validar Fechas (Fecha de fin no puede ser menor a la de inicio si está activada)
            if (dtpFechaFin.Checked)
            {
                if (dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date)
                {
                    errores += "- Fechas (La fecha de fin no puede ser anterior a la de inicio)\n";
                }
            }

            if (errores != "")
            {
                MessageBox.Show("Complete los siguientes campos:\n\n" + errores,
                                "Validación",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // =========================
            // PROCESO GUARDAR
            // =========================
            try
            {
                Impresora imp = new Impresora();

                int reserva = Convert.ToInt32(cmbImpReserva.SelectedValue);
                int estado = Convert.ToInt32(cmbEstadoReclamo.SelectedValue);

                DateTime? fechaFin = null;

                if (dtpFechaFin.Checked)
                {
                    fechaFin = dtpFechaFin.Value;
                }

                bool guardado;

                // INSERTAR
                if (idImpresora == 0)
                {
                    guardado = imp.insertarReclamo(
                        Convert.ToInt32(cmbModelo.SelectedValue),
                        txtSerial.Text.Trim(),
                        Convert.ToInt32(cmbSucursal.SelectedValue),
                        txtDetalles.Text.Trim(),
                        txtIP.Text.Trim(),
                        txtNroTicket.Text.Trim(),
                        txtNombrContc.Text.Trim(),
                        txtTelContc.Text.Trim(),
                        Convert.ToInt32(cmbCargoContc.SelectedValue),
                        Convert.ToInt32(cmbReclamadoA.SelectedValue),
                        Convert.ToInt32(cmbMedioRec.SelectedValue),
                        Convert.ToInt32(cmbReclamdoPor.SelectedValue),
                        dtpFechaInicio.Value,
                        fechaFin,
                        reserva,
                        estado,
                        txtObs.Text.Trim()
                    );
                }
                // ACTUALIZAR
                else
                {
                    guardado = imp.actualizarReclamo(
                        idImpresora,
                        Convert.ToInt32(cmbModelo.SelectedValue),
                        txtSerial.Text.Trim(),
                        Convert.ToInt32(cmbSucursal.SelectedValue),
                        txtDetalles.Text.Trim(),
                        txtIP.Text.Trim(),
                        txtNroTicket.Text.Trim(),
                        txtNombrContc.Text.Trim(),
                        txtTelContc.Text.Trim(),
                        Convert.ToInt32(cmbCargoContc.SelectedValue),
                        Convert.ToInt32(cmbReclamadoA.SelectedValue),
                        Convert.ToInt32(cmbMedioRec.SelectedValue),
                        Convert.ToInt32(cmbReclamdoPor.SelectedValue),
                        dtpFechaInicio.Value,
                        fechaFin,
                        reserva,
                        estado,
                        txtObs.Text.Trim()
                    );
                }

                // =========================
                // RESULTADO
                // =========================
                if (guardado)
                {
                    MessageBox.Show("Operación realizada correctamente.",
                                    "PrintSYS",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    cargarReclamos("%");
                    formatoListaReclamos();
                    limpiarFormulario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message,
                                "PrintSYS",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            limpiarFormulario();
        }

        //Cuadro de texto buscar: reinicia el timer en cada tecla y la consulta
        //se hace una sola vez, 300ms despues de que el usuario deja de escribir
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            tmrBuscar.Stop();
            tmrBuscar.Start();
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            if (dgvLista.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.", "PrintSYS",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel (*.xlsx)|*.xlsx";
                sfd.FileName = "Reclamos_" + DateTime.Today.ToString("yyyy-MM-dd") + ".xlsx";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    exportarExcel(sfd.FileName);
                    MessageBox.Show("Excel exportado correctamente.", "PrintSYS",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (IOException)
                {
                    MessageBox.Show("No se pudo guardar el archivo. ¿Está abierto en Excel?\nCerralo y probá de nuevo.",
                        "PrintSYS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar: " + ex.Message, "PrintSYS",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Arma el Excel con el mismo formato que la planilla BD_Reclamos del equipo
        private void exportarExcel(string ruta)
        {
            // Mismo orden y nombres que la planilla original; al final, los datos extra de PrintSYS
            string[] encabezados =
            {
                "Mod. Impresora", "Serie Nº", "Sucursal", "Detalles del Problema",
                "Fecha.Reclamo", "Antigüedad (días)", "Año_Mes_Reclamo", "Mes",
                "Fec. Solu.", "Año_Mes_Solu.", "Estado de reclamo", "Observación",
                "Nro. ticket", "IP", "Contacto", "Teléfono", "Cargo",
                "Reclamado a", "Reclamado por", "Medio de reclamo", "Imp. reserva"
            };

            using (XLWorkbook libro = new XLWorkbook())
            {
                IXLWorksheet hoja = libro.Worksheets.Add("BD_Reclamos");

                // Fila 1: encabezados
                for (int c = 0; c < encabezados.Length; c++)
                {
                    hoja.Cell(1, c + 1).Value = encabezados[c];
                }

                // Desde la fila 2: un reclamo por fila (exporta lo que se ve en la grilla)
                int fila = 2;
                foreach (DataGridViewRow r in dgvLista.Rows)
                {
                    DateTime? inicio = leerFecha(r, "Fecha_Inicio_Rec");
                    DateTime? fin = leerFecha(r, "Fecha_Fin_Rec");

                    object[] valores =
                    {
                        r.Cells["Modelo"].Value, r.Cells["NroSerial"].Value,
                        r.Cells["Sucursal"].Value, r.Cells["DetalleProblema"].Value,
                        inicio, r.Cells["DiasAtrasados"].Value,
                        inicio?.ToString("yyyy-MM"), nombreMes(inicio),
                        fin, fin?.ToString("yyyy-MM"),
                        r.Cells["Estado"].Value, r.Cells["Observacion"].Value,
                        r.Cells["NroTicket"].Value, r.Cells["IP"].Value,
                        r.Cells["Nombre"].Value, r.Cells["Telefono"].Value, r.Cells["Cargo"].Value,
                        r.Cells["Reclamado_A"].Value, r.Cells["Reclamado_Por"].Value,
                        r.Cells["MedioReclamo"].Value, r.Cells["Reserva"].Value
                    };

                    for (int c = 0; c < valores.Length; c++)
                    {
                        object valor = valores[c];
                        if (valor != null && valor != DBNull.Value)
                        {
                            hoja.Cell(fila, c + 1).Value = XLCellValue.FromObject(valor);
                        }
                    }
                    fila++;
                }

                // Convertir el rango en Tabla de Excel: filtros, filas alternadas y el mismo estilo azul
                IXLTable tabla = hoja.Range(1, 1, fila - 1, encabezados.Length).CreateTable("Reclamos");
                tabla.Theme = XLTableTheme.TableStyleMedium9;

                // Fila de total al final: cuenta los reclamos
                tabla.ShowTotalsRow = true;
                tabla.Field(0).TotalsRowLabel = "Total";
                tabla.Field(2).TotalsRowFunction = XLTotalsRowFunction.Count;

                // Fechas como dd/MM/yyyy
                hoja.Column(5).Style.DateFormat.Format = "dd/MM/yyyy";
                hoja.Column(9).Style.DateFormat.Format = "dd/MM/yyyy";

                // Encabezado fijo al bajar, y anchos según el contenido
                hoja.SheetView.FreezeRows(1);
                hoja.Columns().AdjustToContents();

                // Tope para las columnas de texto largo
                if (hoja.Column(4).Width > 50) hoja.Column(4).Width = 50;
                if (hoja.Column(12).Width > 45) hoja.Column(12).Width = 45;

                libro.SaveAs(ruta);
            }
        }
        // Lee una fecha de la grilla; devuelve null si la celda está vacía
        private static DateTime? leerFecha(DataGridViewRow fila, string columna)
        {
            object valor = fila.Cells[columna].Value;
            if (valor == null || valor == DBNull.Value) return null;
            return Convert.ToDateTime(valor);
        }

        // Nombre del mes en español con mayúscula inicial ("Marzo"); null si no hay fecha
        private static string nombreMes(DateTime? fecha)
        {
            if (!fecha.HasValue) return null;
            string mes = fecha.Value.ToString("MMMM", new CultureInfo("es-ES"));
            return char.ToUpper(mes[0]) + mes.Substring(1);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {

            if (dgvLista.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un registro.", "PrintSYS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            idImpresora = Convert.ToInt32(dgvLista.CurrentRow.Cells["ID"].Value);

            txtSerial.Text = dgvLista.CurrentRow.Cells["NroSerial"].Value?.ToString();
            txtDetalles.Text = dgvLista.CurrentRow.Cells["DetalleProblema"].Value?.ToString();
            txtIP.Text = dgvLista.CurrentRow.Cells["IP"].Value?.ToString();
            txtNroTicket.Text = dgvLista.CurrentRow.Cells["NroTicket"].Value?.ToString();
            txtNombrContc.Text = dgvLista.CurrentRow.Cells["Nombre"].Value?.ToString();
            txtTelContc.Text = dgvLista.CurrentRow.Cells["Telefono"].Value?.ToString();
            txtObs.Text = dgvLista.CurrentRow.Cells["Observacion"].Value?.ToString();


            var fechaInicio = dgvLista.CurrentRow.Cells["Fecha_Inicio_Rec"].Value;
            if (fechaInicio != null && fechaInicio != DBNull.Value)
            {
                dtpFechaInicio.Format = DateTimePickerFormat.Custom;
                dtpFechaInicio.CustomFormat = "dd/MM/yyyy";
                dtpFechaInicio.Value = Convert.ToDateTime(fechaInicio);
            }

            var fechaFin = dgvLista.CurrentRow.Cells["Fecha_Fin_Rec"].Value;
            dtpFechaFin.Enabled = true;

            if (fechaFin != null && fechaFin != DBNull.Value && fechaFin.ToString() != "")
            {
                dtpFechaFin.Format = DateTimePickerFormat.Custom;
                dtpFechaFin.CustomFormat = "dd/MM/yyyy";
                dtpFechaFin.Checked = true;
                dtpFechaFin.Value = Convert.ToDateTime(fechaFin);
            }
            else
            {
                dtpFechaFin.Value = DateTime.Today;
                dtpFechaFin.Checked = false;
            }

            // COMBOS POR ID
            // Recargamos incluyendo la sucursal del reclamo, por si hoy está inactiva
            int idSuc = Convert.ToInt32(dgvLista.CurrentRow.Cells["Id_Suc"].Value);
            cargarSucursal(idSuc);
            cmbSucursal.SelectedValue = idSuc;
            cmbCargoContc.SelectedValue = dgvLista.CurrentRow.Cells["Id_Cargo"].Value;
            cmbReclamadoA.SelectedValue = dgvLista.CurrentRow.Cells["Id_ReclamadoA"].Value;
            cmbMedioRec.SelectedValue = dgvLista.CurrentRow.Cells["Id_MedioRec"].Value;
            // Recargamos incluyendo a quien reclamó, por si hoy está inactivo
            int idReclamadoPor = Convert.ToInt32(dgvLista.CurrentRow.Cells["Id_ReclamadoPor"].Value);
            cargarReclamadoPor(idReclamadoPor);
            cmbReclamdoPor.SelectedValue = idReclamadoPor;
            cmbImpReserva.SelectedValue = dgvLista.CurrentRow.Cells["Id_Reserva"].Value;
            cmbEstadoReclamo.SelectedValue = dgvLista.CurrentRow.Cells["Id_Estado"].Value;

            // MODELO POR TEXTO
            cmbModelo.Text = dgvLista.CurrentRow.Cells["Modelo"].Value?.ToString();

            MessageBox.Show("Modo edición activado. Modificá los campos y presioná Guardar.", "PrintSYS", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            if (dgvLista.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un registro.");
                return;
            }

            DialogResult r = MessageBox.Show(
                "¿Seguro que desea eliminar este reclamo?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (r == DialogResult.No)
                return;

            try
            {
                int id = Convert.ToInt32(dgvLista.CurrentRow.Cells["ID"].Value);

                Impresora imp = new Impresora();
                bool eliminado = imp.eliminarReclamo(id);

                if (eliminado)
                {
                    MessageBox.Show("Reclamo eliminado correctamente.");

                    cargarReclamos("%");
                    formatoListaReclamos();
                    limpiarFormulario();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            cargarReclamos("%");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            limpiarFormulario();
            dtpFechaFin.CustomFormat = " "; // Muestra la fecha de fin vacía

            MessageBox.Show("Formulario listo para nuevo registro.");
        }
        private Control[] ordenTab;

        private void configurarOrdenTab()
        {
            ordenTab = new Control[]
            {
        cmbModelo,
        txtSerial,
        cmbSucursal,
        txtDetalles,
        txtIP,
        txtNroTicket,
        txtNombrContc,
        txtTelContc,
        cmbCargoContc,
        cmbReclamadoA,
        cmbMedioRec,
        cmbReclamdoPor,
        dtpFechaInicio,
        dtpFechaFin,
        cmbImpReserva,
        cmbEstadoReclamo,
        txtObs,
        txtDiasAtraso
            };
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Barra espaciadora sobre un combo: abre la lista de opciones
            if (keyData == Keys.Space && ActiveControl is ComboBox combo && !combo.DroppedDown)
            {
                combo.DroppedDown = true;
                return true;
            }

            if (ordenTab == null) return base.ProcessCmdKey(ref msg, keyData);

            if (keyData == Keys.Tab || keyData == (Keys.Tab | Keys.Shift))
            {

                int actual = -1;
                for (int i = 0; i < ordenTab.Length; i++)
                {
                    if (ordenTab[i].Focused ||
                        (ordenTab[i] is ComboBox && ((ComboBox)ordenTab[i]).DroppedDown))
                    {
                        actual = i;
                        break;
                    }
                }

                if (actual >= 0)
                {
                    int siguiente;
                    if (keyData == (Keys.Tab | Keys.Shift))
                        siguiente = (actual - 1 + ordenTab.Length) % ordenTab.Length;
                    else
                        siguiente = (actual + 1) % ordenTab.Length;

                    ordenTab[siguiente].Focus();
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void cmbModelo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tmrBuscar_Tick(object sender, EventArgs e)
        {
            tmrBuscar.Stop();

            string busqueda = txtBuscar.Text.Trim();
            if (busqueda.Length == 0) busqueda = "%";

            // Si el texto no cambio desde la ultima consulta, no vuelve a ir a la BD
            if (busqueda == ultimaBusqueda) return;

            cargarReclamos(busqueda);
            formatoListaReclamos();
        }

        private void mnuAdministrarUsuarios_Click(object sender, EventArgs e)
        {
            using (frmUsuarios formulario = new frmUsuarios())
            {
                formulario.ShowDialog(this);
            }

            // Al volver, recargamos el combo por si se agregó o desactivó a alguien,
            // sin perder lo que estaba elegido
            object seleccionado = cmbReclamdoPor.SelectedValue;
            cargarReclamadoPor();
            if (seleccionado != null)
            {
                cmbReclamdoPor.SelectedValue = seleccionado;
            }
        }

        private void mnuAdministrarSucursales_Click(object sender, EventArgs e)
        {
            using (frmSucursales formulario = new frmSucursales())
            {
                formulario.ShowDialog(this);
            }

            // Al volver, recargamos el combo por si se agregó o desactivó alguna,
            // sin perder lo que estaba elegido
            object seleccionado = cmbSucursal.SelectedValue;
            cargarSucursal();
            if (seleccionado != null)
            {
                cmbSucursal.SelectedValue = seleccionado;
            }
        }
    }
}
