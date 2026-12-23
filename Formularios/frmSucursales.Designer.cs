namespace PrintSYS.Formularios
{
    partial class frmSucursales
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
            txtNombre = new System.Windows.Forms.TextBox();
            btnAgregar = new System.Windows.Forms.Button();
            dgvSucursales = new System.Windows.Forms.DataGridView();
            btnActivarDesactivar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvSucursales).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtNombre.Location = new System.Drawing.Point(12, 14);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre de la sucursal";
            txtNombre.Size = new System.Drawing.Size(380, 23);
            txtNombre.TabIndex = 0;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // btnAgregar
            // 
            btnAgregar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnAgregar.Location = new System.Drawing.Point(398, 12);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new System.Drawing.Size(90, 27);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // dgvSucursales
            // 
            dgvSucursales.AllowUserToAddRows = false;
            dgvSucursales.AllowUserToDeleteRows = false;
            dgvSucursales.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvSucursales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvSucursales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSucursales.Location = new System.Drawing.Point(12, 47);
            dgvSucursales.MultiSelect = false;
            dgvSucursales.Name = "dgvSucursales";
            dgvSucursales.ReadOnly = true;
            dgvSucursales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSucursales.Size = new System.Drawing.Size(476, 408);
            dgvSucursales.TabIndex = 2;
            dgvSucursales.SelectionChanged += dgvSucursales_SelectionChanged;
            // 
            // btnActivarDesactivar
            // 
            btnActivarDesactivar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnActivarDesactivar.Location = new System.Drawing.Point(12, 463);
            btnActivarDesactivar.Name = "btnActivarDesactivar";
            btnActivarDesactivar.Size = new System.Drawing.Size(90, 27);
            btnActivarDesactivar.TabIndex = 3;
            btnActivarDesactivar.Text = "Desactivar";
            btnActivarDesactivar.UseVisualStyleBackColor = true;
            btnActivarDesactivar.Click += btnActivarDesactivar_Click;
            // 
            // frmSucursales
            // 
            AcceptButton = btnAgregar;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(500, 500);
            Controls.Add(btnActivarDesactivar);
            Controls.Add(dgvSucursales);
            Controls.Add(btnAgregar);
            Controls.Add(txtNombre);
            MinimumSize = new System.Drawing.Size(400, 400);
            Name = "frmSucursales";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Administrar sucursales";
            Load += frmSucursales_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSucursales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.DataGridView dgvSucursales;
        private System.Windows.Forms.Button btnActivarDesactivar;
    }
}