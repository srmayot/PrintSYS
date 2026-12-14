namespace PrintSYS.Formularios
{
    partial class frmGestion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGestion));
            btnSalir = new System.Windows.Forms.Button();
            panel1 = new System.Windows.Forms.Panel();
            btnReporte = new System.Windows.Forms.Button();
            btnEliminar = new System.Windows.Forms.Button();
            btnNuevo = new System.Windows.Forms.Button();
            btnEditar = new System.Windows.Forms.Button();
            pnlTitulo = new System.Windows.Forms.Panel();
            lblTitulo = new System.Windows.Forms.Label();
            linkOtrs = new System.Windows.Forms.LinkLabel();
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            usuariosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            agregarUsuarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            agregarUsuarioToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            desactivarUsuarioToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            desactivarUsuarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            agregarSucursalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            desactivarSucursalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            lblSerial = new System.Windows.Forms.Label();
            lblModelo = new System.Windows.Forms.Label();
            lblSucursal = new System.Windows.Forms.Label();
            cmbModelo = new System.Windows.Forms.ComboBox();
            txtIP = new System.Windows.Forms.TextBox();
            lblDetalle = new System.Windows.Forms.Label();
            txtDetalles = new System.Windows.Forms.TextBox();
            cmbSucursal = new System.Windows.Forms.ComboBox();
            label10 = new System.Windows.Forms.Label();
            dtpFechaFin = new System.Windows.Forms.DateTimePicker();
            lblContacto = new System.Windows.Forms.Label();
            txtNombrContc = new System.Windows.Forms.TextBox();
            label13 = new System.Windows.Forms.Label();
            txtTelContc = new System.Windows.Forms.TextBox();
            label14 = new System.Windows.Forms.Label();
            cmbCargoContc = new System.Windows.Forms.ComboBox();
            label16 = new System.Windows.Forms.Label();
            lblObservacion = new System.Windows.Forms.Label();
            txtObs = new System.Windows.Forms.TextBox();
            txtNroTicket = new System.Windows.Forms.TextBox();
            lblCargo = new System.Windows.Forms.Label();
            label19 = new System.Windows.Forms.Label();
            txtDiasAtraso = new System.Windows.Forms.TextBox();
            label20 = new System.Windows.Forms.Label();
            label21 = new System.Windows.Forms.Label();
            label22 = new System.Windows.Forms.Label();
            cmbReclamadoA = new System.Windows.Forms.ComboBox();
            cmbReclamdoPor = new System.Windows.Forms.ComboBox();
            cmbMedioRec = new System.Windows.Forms.ComboBox();
            lblBuscar = new System.Windows.Forms.Label();
            txtBuscar = new System.Windows.Forms.TextBox();
            dgvLista = new System.Windows.Forms.DataGridView();
            label7 = new System.Windows.Forms.Label();
            txtSerial = new System.Windows.Forms.TextBox();
            btnActualizar = new System.Windows.Forms.Button();
            cmbEstadoReclamo = new System.Windows.Forms.ComboBox();
            label12 = new System.Windows.Forms.Label();
            cmbImpReserva = new System.Windows.Forms.ComboBox();
            label15 = new System.Windows.Forms.Label();
            dtpFechaInicio = new System.Windows.Forms.DateTimePicker();
            label9 = new System.Windows.Forms.Label();
            btnGuardar = new System.Windows.Forms.Button();
            btnCancelar = new System.Windows.Forms.Button();
            statusStrip1 = new System.Windows.Forms.StatusStrip();
            toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            pnlPrincipal = new System.Windows.Forms.Panel();
            tmrBuscar = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            pnlTitulo.SuspendLayout();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLista).BeginInit();
            statusStrip1.SuspendLayout();
            pnlPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // btnSalir
            // 
            btnSalir.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSalir.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnSalir.ForeColor = System.Drawing.Color.Red;
            btnSalir.Image = (System.Drawing.Image)resources.GetObject("btnSalir.Image");
            btnSalir.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            btnSalir.Location = new System.Drawing.Point(22, 586);
            btnSalir.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new System.Drawing.Size(200, 58);
            btnSalir.TabIndex = 29;
            btnSalir.Text = "Salir";
            btnSalir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // panel1
            // 
            panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            panel1.BackColor = System.Drawing.Color.CadetBlue;
            panel1.Controls.Add(btnReporte);
            panel1.Controls.Add(btnEliminar);
            panel1.Controls.Add(btnNuevo);
            panel1.Controls.Add(btnEditar);
            panel1.Controls.Add(btnSalir);
            panel1.Location = new System.Drawing.Point(1279, 0);
            panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(241, 676);
            panel1.TabIndex = 2;
            // 
            // btnReporte
            // 
            btnReporte.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnReporte.BackColor = System.Drawing.SystemColors.ButtonFace;
            btnReporte.Cursor = System.Windows.Forms.Cursors.Hand;
            btnReporte.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnReporte.Image = (System.Drawing.Image)resources.GetObject("btnReporte.Image");
            btnReporte.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            btnReporte.Location = new System.Drawing.Point(22, 463);
            btnReporte.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new System.Drawing.Size(200, 60);
            btnReporte.TabIndex = 28;
            btnReporte.Text = "Reporte";
            btnReporte.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnReporte.UseVisualStyleBackColor = false;
            btnReporte.Click += btnReporte_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnEliminar.BackColor = System.Drawing.SystemColors.ButtonFace;
            btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEliminar.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnEliminar.Image = (System.Drawing.Image)resources.GetObject("btnEliminar.Image");
            btnEliminar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            btnEliminar.Location = new System.Drawing.Point(22, 330);
            btnEliminar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new System.Drawing.Size(200, 60);
            btnEliminar.TabIndex = 27;
            btnEliminar.Text = "Eliminar";
            btnEliminar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnNuevo.BackColor = System.Drawing.SystemColors.ButtonFace;
            btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNuevo.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnNuevo.Image = (System.Drawing.Image)resources.GetObject("btnNuevo.Image");
            btnNuevo.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            btnNuevo.Location = new System.Drawing.Point(22, 210);
            btnNuevo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new System.Drawing.Size(200, 60);
            btnNuevo.TabIndex = 25;
            btnNuevo.Text = "Nuevo";
            btnNuevo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += button2_Click;
            // 
            // btnEditar
            // 
            btnEditar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnEditar.BackColor = System.Drawing.SystemColors.ButtonFace;
            btnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEditar.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnEditar.Image = (System.Drawing.Image)resources.GetObject("btnEditar.Image");
            btnEditar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            btnEditar.Location = new System.Drawing.Point(22, 95);
            btnEditar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new System.Drawing.Size(200, 60);
            btnEditar.TabIndex = 26;
            btnEditar.Text = "Editar";
            btnEditar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // pnlTitulo
            // 
            pnlTitulo.BackColor = System.Drawing.SystemColors.ButtonShadow;
            pnlTitulo.Controls.Add(lblTitulo);
            pnlTitulo.Controls.Add(linkOtrs);
            pnlTitulo.Controls.Add(menuStrip1);
            pnlTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTitulo.Location = new System.Drawing.Point(0, 0);
            pnlTitulo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pnlTitulo.Name = "pnlTitulo";
            pnlTitulo.Size = new System.Drawing.Size(1520, 65);
            pnlTitulo.TabIndex = 3;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            lblTitulo.Location = new System.Drawing.Point(622, 28);
            lblTitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(237, 32);
            lblTitulo.TabIndex = 14;
            lblTitulo.Text = "Reclamos Impresoras";
            // 
            // linkOtrs
            // 
            linkOtrs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            linkOtrs.AutoSize = true;
            linkOtrs.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            linkOtrs.Location = new System.Drawing.Point(1348, 32);
            linkOtrs.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            linkOtrs.Name = "linkOtrs";
            linkOtrs.Size = new System.Drawing.Size(131, 13);
            linkOtrs.TabIndex = 12;
            linkOtrs.TabStop = true;
            linkOtrs.Text = "Verificar Ticket en Znuny";
            linkOtrs.LinkClicked += linkOtrs_LinkClicked;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { usuariosToolStripMenuItem });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            menuStrip1.Size = new System.Drawing.Size(1520, 24);
            menuStrip1.TabIndex = 15;
            menuStrip1.Text = "menuStrip1";
            // 
            // usuariosToolStripMenuItem
            // 
            usuariosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { agregarUsuarioToolStripMenuItem, desactivarUsuarioToolStripMenuItem });
            usuariosToolStripMenuItem.Name = "usuariosToolStripMenuItem";
            usuariosToolStripMenuItem.Size = new System.Drawing.Size(100, 20);
            usuariosToolStripMenuItem.Text = "Administracion";
            // 
            // agregarUsuarioToolStripMenuItem
            // 
            agregarUsuarioToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { agregarUsuarioToolStripMenuItem1, desactivarUsuarioToolStripMenuItem1 });
            agregarUsuarioToolStripMenuItem.Name = "agregarUsuarioToolStripMenuItem";
            agregarUsuarioToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            agregarUsuarioToolStripMenuItem.Text = "Reclamadores";
            // 
            // agregarUsuarioToolStripMenuItem1
            // 
            agregarUsuarioToolStripMenuItem1.Name = "agregarUsuarioToolStripMenuItem1";
            agregarUsuarioToolStripMenuItem1.Size = new System.Drawing.Size(179, 22);
            agregarUsuarioToolStripMenuItem1.Text = "Agregar reclamador";
            agregarUsuarioToolStripMenuItem1.Click += agregarUsuarioToolStripMenuItem1_Click;
            // 
            // desactivarUsuarioToolStripMenuItem1
            // 
            desactivarUsuarioToolStripMenuItem1.Name = "desactivarUsuarioToolStripMenuItem1";
            desactivarUsuarioToolStripMenuItem1.Size = new System.Drawing.Size(179, 22);
            desactivarUsuarioToolStripMenuItem1.Text = "Desactivar usuario";
            // 
            // desactivarUsuarioToolStripMenuItem
            // 
            desactivarUsuarioToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { agregarSucursalToolStripMenuItem, desactivarSucursalToolStripMenuItem });
            desactivarUsuarioToolStripMenuItem.Name = "desactivarUsuarioToolStripMenuItem";
            desactivarUsuarioToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            desactivarUsuarioToolStripMenuItem.Text = "Sucursales";
            // 
            // agregarSucursalToolStripMenuItem
            // 
            agregarSucursalToolStripMenuItem.Name = "agregarSucursalToolStripMenuItem";
            agregarSucursalToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            agregarSucursalToolStripMenuItem.Text = "Agregar sucursal";
            // 
            // desactivarSucursalToolStripMenuItem
            // 
            desactivarSucursalToolStripMenuItem.Name = "desactivarSucursalToolStripMenuItem";
            desactivarSucursalToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            desactivarSucursalToolStripMenuItem.Text = "Desactivar sucursal";
            // 
            // lblSerial
            // 
            lblSerial.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblSerial.AutoSize = true;
            lblSerial.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblSerial.Location = new System.Drawing.Point(428, 82);
            lblSerial.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblSerial.Name = "lblSerial";
            lblSerial.Size = new System.Drawing.Size(64, 17);
            lblSerial.TabIndex = 4;
            lblSerial.Text = "Nro Serie";
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblModelo.Location = new System.Drawing.Point(10, 82);
            lblModelo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new System.Drawing.Size(54, 17);
            lblModelo.TabIndex = 4;
            lblModelo.Text = "Modelo";
            // 
            // lblSucursal
            // 
            lblSucursal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            lblSucursal.AutoSize = true;
            lblSucursal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblSucursal.Location = new System.Drawing.Point(882, 82);
            lblSucursal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblSucursal.Name = "lblSucursal";
            lblSucursal.Size = new System.Drawing.Size(56, 17);
            lblSucursal.TabIndex = 4;
            lblSucursal.Text = "Sucursal";
            // 
            // cmbModelo
            // 
            cmbModelo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbModelo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbModelo.FormattingEnabled = true;
            cmbModelo.Location = new System.Drawing.Point(168, 82);
            cmbModelo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cmbModelo.Name = "cmbModelo";
            cmbModelo.Size = new System.Drawing.Size(222, 25);
            cmbModelo.TabIndex = 1;
            cmbModelo.SelectedIndexChanged += cmbModelo_SelectedIndexChanged;
            // 
            // txtIP
            // 
            txtIP.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            txtIP.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtIP.Location = new System.Drawing.Point(769, 126);
            txtIP.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtIP.Name = "txtIP";
            txtIP.Size = new System.Drawing.Size(199, 25);
            txtIP.TabIndex = 5;
            // 
            // lblDetalle
            // 
            lblDetalle.AutoSize = true;
            lblDetalle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblDetalle.Location = new System.Drawing.Point(10, 135);
            lblDetalle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new System.Drawing.Size(130, 17);
            lblDetalle.TabIndex = 4;
            lblDetalle.Text = "Detalle del Problema";
            // 
            // txtDetalles
            // 
            txtDetalles.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtDetalles.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtDetalles.Location = new System.Drawing.Point(168, 126);
            txtDetalles.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtDetalles.Name = "txtDetalles";
            txtDetalles.Size = new System.Drawing.Size(551, 25);
            txtDetalles.TabIndex = 4;
            // 
            // cmbSucursal
            // 
            cmbSucursal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            cmbSucursal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbSucursal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbSucursal.FormattingEnabled = true;
            cmbSucursal.Location = new System.Drawing.Point(976, 82);
            cmbSucursal.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cmbSucursal.Name = "cmbSucursal";
            cmbSucursal.Size = new System.Drawing.Size(289, 25);
            cmbSucursal.TabIndex = 3;
            // 
            // label10
            // 
            label10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            label10.AutoSize = true;
            label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label10.Location = new System.Drawing.Point(10, 381);
            label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new System.Drawing.Size(115, 17);
            label10.TabIndex = 4;
            label10.Text = "Fecha Fin Reclamo";
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            dtpFechaFin.CalendarFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dtpFechaFin.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dtpFechaFin.Location = new System.Drawing.Point(180, 377);
            dtpFechaFin.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new System.Drawing.Size(291, 25);
            dtpFechaFin.TabIndex = 14;
            // 
            // lblContacto
            // 
            lblContacto.AutoSize = true;
            lblContacto.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblContacto.ForeColor = System.Drawing.Color.Black;
            lblContacto.Location = new System.Drawing.Point(513, 170);
            lblContacto.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblContacto.Name = "lblContacto";
            lblContacto.Size = new System.Drawing.Size(177, 21);
            lblContacto.TabIndex = 4;
            lblContacto.Text = "Contacto del Reclamo";
            // 
            // txtNombrContc
            // 
            txtNombrContc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtNombrContc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtNombrContc.Location = new System.Drawing.Point(138, 210);
            txtNombrContc.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtNombrContc.Name = "txtNombrContc";
            txtNombrContc.Size = new System.Drawing.Size(290, 25);
            txtNombrContc.TabIndex = 7;
            // 
            // label13
            // 
            label13.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            label13.AutoSize = true;
            label13.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label13.Location = new System.Drawing.Point(558, 213);
            label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new System.Drawing.Size(58, 17);
            label13.TabIndex = 4;
            label13.Text = "Teléfono";
            label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTelContc
            // 
            txtTelContc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            txtTelContc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtTelContc.Location = new System.Drawing.Point(663, 209);
            txtTelContc.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtTelContc.Name = "txtTelContc";
            txtTelContc.Size = new System.Drawing.Size(222, 25);
            txtTelContc.TabIndex = 8;
            // 
            // label14
            // 
            label14.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            label14.AutoSize = true;
            label14.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label14.Location = new System.Drawing.Point(1007, 381);
            label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new System.Drawing.Size(111, 17);
            label14.TabIndex = 4;
            label14.Text = "Antiguedad (dias)";
            // 
            // cmbCargoContc
            // 
            cmbCargoContc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            cmbCargoContc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbCargoContc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbCargoContc.FormattingEnabled = true;
            cmbCargoContc.Location = new System.Drawing.Point(1045, 209);
            cmbCargoContc.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cmbCargoContc.Name = "cmbCargoContc";
            cmbCargoContc.Size = new System.Drawing.Size(220, 25);
            cmbCargoContc.TabIndex = 9;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label16.Location = new System.Drawing.Point(10, 213);
            label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new System.Drawing.Size(57, 17);
            label16.TabIndex = 4;
            label16.Text = "Nombre";
            // 
            // lblObservacion
            // 
            lblObservacion.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblObservacion.AutoSize = true;
            lblObservacion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblObservacion.Location = new System.Drawing.Point(581, 384);
            lblObservacion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblObservacion.Name = "lblObservacion";
            lblObservacion.Size = new System.Drawing.Size(38, 17);
            lblObservacion.TabIndex = 4;
            lblObservacion.Text = "Obs.:";
            // 
            // txtObs
            // 
            txtObs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtObs.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtObs.Location = new System.Drawing.Point(663, 377);
            txtObs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtObs.Name = "txtObs";
            txtObs.Size = new System.Drawing.Size(284, 25);
            txtObs.TabIndex = 17;
            // 
            // txtNroTicket
            // 
            txtNroTicket.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            txtNroTicket.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtNroTicket.Location = new System.Drawing.Point(1097, 126);
            txtNroTicket.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtNroTicket.Name = "txtNroTicket";
            txtNroTicket.Size = new System.Drawing.Size(168, 25);
            txtNroTicket.TabIndex = 6;
            // 
            // lblCargo
            // 
            lblCargo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            lblCargo.AutoSize = true;
            lblCargo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblCargo.Location = new System.Drawing.Point(971, 213);
            lblCargo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblCargo.Name = "lblCargo";
            lblCargo.Size = new System.Drawing.Size(44, 17);
            lblCargo.TabIndex = 4;
            lblCargo.Text = "Cargo";
            // 
            // label19
            // 
            label19.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            label19.AutoSize = true;
            label19.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label19.Location = new System.Drawing.Point(980, 134);
            label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label19.Name = "label19";
            label19.Size = new System.Drawing.Size(68, 17);
            label19.TabIndex = 4;
            label19.Text = "Ticket Nro";
            // 
            // txtDiasAtraso
            // 
            txtDiasAtraso.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            txtDiasAtraso.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtDiasAtraso.Location = new System.Drawing.Point(1155, 377);
            txtDiasAtraso.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtDiasAtraso.Name = "txtDiasAtraso";
            txtDiasAtraso.ReadOnly = true;
            txtDiasAtraso.Size = new System.Drawing.Size(110, 25);
            txtDiasAtraso.TabIndex = 18;
            // 
            // label20
            // 
            label20.Anchor = System.Windows.Forms.AnchorStyles.None;
            label20.AutoSize = true;
            label20.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label20.Location = new System.Drawing.Point(486, 264);
            label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label20.Name = "label20";
            label20.Size = new System.Drawing.Size(119, 17);
            label20.TabIndex = 4;
            label20.Text = "Medio del reclamo";
            // 
            // label21
            // 
            label21.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            label21.AutoSize = true;
            label21.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label21.Location = new System.Drawing.Point(908, 264);
            label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label21.Name = "label21";
            label21.Size = new System.Drawing.Size(98, 17);
            label21.TabIndex = 4;
            label21.Text = "Reclamado por";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label22.Location = new System.Drawing.Point(14, 264);
            label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label22.Name = "label22";
            label22.Size = new System.Drawing.Size(84, 17);
            label22.TabIndex = 4;
            label22.Text = "Reclamado a";
            // 
            // cmbReclamadoA
            // 
            cmbReclamadoA.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            cmbReclamadoA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbReclamadoA.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbReclamadoA.FormattingEnabled = true;
            cmbReclamadoA.Location = new System.Drawing.Point(138, 261);
            cmbReclamadoA.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cmbReclamadoA.Name = "cmbReclamadoA";
            cmbReclamadoA.Size = new System.Drawing.Size(233, 25);
            cmbReclamadoA.TabIndex = 10;
            // 
            // cmbReclamdoPor
            // 
            cmbReclamdoPor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            cmbReclamdoPor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbReclamdoPor.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbReclamdoPor.FormattingEnabled = true;
            cmbReclamdoPor.Location = new System.Drawing.Point(1045, 261);
            cmbReclamdoPor.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cmbReclamdoPor.Name = "cmbReclamdoPor";
            cmbReclamdoPor.Size = new System.Drawing.Size(220, 25);
            cmbReclamdoPor.TabIndex = 12;
            // 
            // cmbMedioRec
            // 
            cmbMedioRec.Anchor = System.Windows.Forms.AnchorStyles.None;
            cmbMedioRec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbMedioRec.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbMedioRec.FormattingEnabled = true;
            cmbMedioRec.Location = new System.Drawing.Point(663, 255);
            cmbMedioRec.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cmbMedioRec.Name = "cmbMedioRec";
            cmbMedioRec.Size = new System.Drawing.Size(222, 25);
            cmbMedioRec.TabIndex = 11;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblBuscar.Location = new System.Drawing.Point(16, 475);
            lblBuscar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.RightToLeft = System.Windows.Forms.RightToLeft.No;
            lblBuscar.Size = new System.Drawing.Size(46, 17);
            lblBuscar.TabIndex = 4;
            lblBuscar.Text = "Buscar";
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtBuscar.Location = new System.Drawing.Point(111, 472);
            txtBuscar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new System.Drawing.Size(536, 25);
            txtBuscar.TabIndex = 21;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // dgvLista
            // 
            dgvLista.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvLista.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLista.Cursor = System.Windows.Forms.Cursors.Hand;
            dgvLista.GridColor = System.Drawing.SystemColors.ActiveCaption;
            dgvLista.Location = new System.Drawing.Point(14, 512);
            dgvLista.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dgvLista.Name = "dgvLista";
            dgvLista.Size = new System.Drawing.Size(1252, 164);
            dgvLista.TabIndex = 24;
            // 
            // label7
            // 
            label7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label7.Location = new System.Drawing.Point(727, 134);
            label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(18, 17);
            label7.TabIndex = 4;
            label7.Text = "IP";
            // 
            // txtSerial
            // 
            txtSerial.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtSerial.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtSerial.Location = new System.Drawing.Point(528, 78);
            txtSerial.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtSerial.Name = "txtSerial";
            txtSerial.Size = new System.Drawing.Size(191, 25);
            txtSerial.TabIndex = 2;
            // 
            // btnActualizar
            // 
            btnActualizar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnActualizar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            btnActualizar.Location = new System.Drawing.Point(1128, 465);
            btnActualizar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new System.Drawing.Size(124, 40);
            btnActualizar.TabIndex = 23;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // cmbEstadoReclamo
            // 
            cmbEstadoReclamo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            cmbEstadoReclamo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbEstadoReclamo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbEstadoReclamo.FormattingEnabled = true;
            cmbEstadoReclamo.Location = new System.Drawing.Point(1045, 328);
            cmbEstadoReclamo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cmbEstadoReclamo.Name = "cmbEstadoReclamo";
            cmbEstadoReclamo.Size = new System.Drawing.Size(220, 25);
            cmbEstadoReclamo.TabIndex = 16;
            // 
            // label12
            // 
            label12.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            label12.AutoSize = true;
            label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label12.Location = new System.Drawing.Point(873, 330);
            label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new System.Drawing.Size(128, 17);
            label12.TabIndex = 4;
            label12.Text = "Estado del Reclamo ";
            // 
            // cmbImpReserva
            // 
            cmbImpReserva.Anchor = System.Windows.Forms.AnchorStyles.None;
            cmbImpReserva.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbImpReserva.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbImpReserva.FormattingEnabled = true;
            cmbImpReserva.Location = new System.Drawing.Point(663, 324);
            cmbImpReserva.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cmbImpReserva.Name = "cmbImpReserva";
            cmbImpReserva.Size = new System.Drawing.Size(100, 25);
            cmbImpReserva.TabIndex = 15;
            // 
            // label15
            // 
            label15.Anchor = System.Windows.Forms.AnchorStyles.None;
            label15.AutoSize = true;
            label15.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label15.Location = new System.Drawing.Point(532, 330);
            label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label15.Name = "label15";
            label15.Size = new System.Drawing.Size(80, 17);
            label15.TabIndex = 4;
            label15.Text = "Imp Reserva";
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.CalendarFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dtpFechaInicio.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dtpFechaInicio.Location = new System.Drawing.Point(180, 324);
            dtpFechaInicio.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new System.Drawing.Size(291, 25);
            dtpFechaInicio.TabIndex = 13;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label9.Location = new System.Drawing.Point(10, 330);
            label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(129, 17);
            label9.TabIndex = 4;
            label9.Text = "Fecha Inicio Reclamo";
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = System.Windows.Forms.AnchorStyles.None;
            btnGuardar.BackColor = System.Drawing.Color.Transparent;
            btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = System.Drawing.Color.Black;
            btnGuardar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            btnGuardar.Location = new System.Drawing.Point(231, 425);
            btnGuardar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new System.Drawing.Size(126, 40);
            btnGuardar.TabIndex = 19;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = System.Windows.Forms.AnchorStyles.None;
            btnCancelar.BackColor = System.Drawing.Color.Transparent;
            btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnCancelar.ForeColor = System.Drawing.Color.Black;
            btnCancelar.Location = new System.Drawing.Point(821, 425);
            btnCancelar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new System.Drawing.Size(126, 40);
            btnCancelar.TabIndex = 20;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new System.Drawing.Point(0, 668);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 16, 0);
            statusStrip1.Size = new System.Drawing.Size(1520, 22);
            statusStrip1.TabIndex = 25;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new System.Drawing.Size(1503, 17);
            toolStripStatusLabel1.Spring = true;
            toolStripStatusLabel1.Text = "Versión 1.0.0";
            toolStripStatusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlPrincipal
            // 
            pnlPrincipal.Controls.Add(label14);
            pnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlPrincipal.Location = new System.Drawing.Point(0, 0);
            pnlPrincipal.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pnlPrincipal.Name = "pnlPrincipal";
            pnlPrincipal.Size = new System.Drawing.Size(1520, 690);
            pnlPrincipal.TabIndex = 26;
            // 
            // tmrBuscar
            // 
            tmrBuscar.Enabled = false;
            tmrBuscar.Interval = 300;
            tmrBuscar.Tick += tmrBuscar_Tick;
            // 
            // frmGestion
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            ClientSize = new System.Drawing.Size(1520, 690);
            Controls.Add(statusStrip1);
            Controls.Add(btnCancelar);
            Controls.Add(label9);
            Controls.Add(btnGuardar);
            Controls.Add(dtpFechaInicio);
            Controls.Add(cmbReclamadoA);
            Controls.Add(label15);
            Controls.Add(btnActualizar);
            Controls.Add(cmbImpReserva);
            Controls.Add(label22);
            Controls.Add(label12);
            Controls.Add(cmbEstadoReclamo);
            Controls.Add(cmbMedioRec);
            Controls.Add(label20);
            Controls.Add(dgvLista);
            Controls.Add(cmbReclamdoPor);
            Controls.Add(dtpFechaFin);
            Controls.Add(label21);
            Controls.Add(label10);
            Controls.Add(txtBuscar);
            Controls.Add(txtDetalles);
            Controls.Add(txtObs);
            Controls.Add(txtDiasAtraso);
            Controls.Add(txtNroTicket);
            Controls.Add(txtTelContc);
            Controls.Add(txtNombrContc);
            Controls.Add(txtSerial);
            Controls.Add(txtIP);
            Controls.Add(cmbCargoContc);
            Controls.Add(cmbSucursal);
            Controls.Add(cmbModelo);
            Controls.Add(lblContacto);
            Controls.Add(lblCargo);
            Controls.Add(lblModelo);
            Controls.Add(label13);
            Controls.Add(label16);
            Controls.Add(lblBuscar);
            Controls.Add(lblDetalle);
            Controls.Add(lblSucursal);
            Controls.Add(lblObservacion);
            Controls.Add(label19);
            Controls.Add(label7);
            Controls.Add(lblSerial);
            Controls.Add(pnlTitulo);
            Controls.Add(panel1);
            Controls.Add(pnlPrincipal);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "frmGestion";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "PrintSYS";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            Load += frmGestion_Load;
            panel1.ResumeLayout(false);
            pnlTitulo.ResumeLayout(false);
            pnlTitulo.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLista).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            pnlPrincipal.ResumeLayout(false);
            pnlPrincipal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblSerial;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.Label lblSucursal;
        private System.Windows.Forms.ComboBox cmbModelo;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.TextBox txtDetalles;
        private System.Windows.Forms.ComboBox cmbSucursal;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker dtpFechaFin;
        private System.Windows.Forms.Label lblContacto;
        private System.Windows.Forms.TextBox txtNombrContc;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtTelContc;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cmbCargoContc;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObs;
        private System.Windows.Forms.TextBox txtNroTicket;
        private System.Windows.Forms.Label lblCargo;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtDiasAtraso;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.ComboBox cmbReclamadoA;
        private System.Windows.Forms.ComboBox cmbReclamdoPor;
        private System.Windows.Forms.ComboBox cmbMedioRec;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvLista;
        private System.Windows.Forms.LinkLabel linkOtrs;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSerial;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.ComboBox cmbEstadoReclamo;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cmbImpReserva;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.DateTimePicker dtpFechaInicio;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnReporte;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem usuariosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarUsuarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem desactivarUsuarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarUsuarioToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem desactivarUsuarioToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem agregarSucursalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem desactivarSucursalToolStripMenuItem;
        private System.Windows.Forms.Timer tmrBuscar;
    }
}