namespace PrintSYS.Formularios
{
    partial class frmAgregarReclamadorPor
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
            lblNombre = new System.Windows.Forms.Label();
            txtNombre = new System.Windows.Forms.TextBox();
            btnAgregar = new System.Windows.Forms.Button();
            btnCancelar = new System.Windows.Forms.Button();
            lblUsuarioWindows = new System.Windows.Forms.Label();
            txtUsuarioWindows = new System.Windows.Forms.TextBox();
            chkEsAdmin = new System.Windows.Forms.CheckBox();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblNombre.Location = new System.Drawing.Point(12, 45);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new System.Drawing.Size(57, 17);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new System.Drawing.Point(124, 40);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new System.Drawing.Size(226, 22);
            txtNombre.TabIndex = 1;
            // 
            // btnAgregar
            // 
            btnAgregar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnAgregar.Location = new System.Drawing.Point(191, 174);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new System.Drawing.Size(70, 25);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnCancelar.Location = new System.Drawing.Point(280, 174);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new System.Drawing.Size(70, 25);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // lblUsuarioWindows
            // 
            lblUsuarioWindows.AutoSize = true;
            lblUsuarioWindows.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblUsuarioWindows.Location = new System.Drawing.Point(12, 93);
            lblUsuarioWindows.Name = "lblUsuarioWindows";
            lblUsuarioWindows.Size = new System.Drawing.Size(110, 17);
            lblUsuarioWindows.TabIndex = 0;
            lblUsuarioWindows.Text = "Usuario Windows";
            // 
            // txtUsuarioWindows
            // 
            txtUsuarioWindows.Location = new System.Drawing.Point(124, 88);
            txtUsuarioWindows.MaxLength = 100;
            txtUsuarioWindows.Name = "txtUsuarioWindows";
            txtUsuarioWindows.PlaceholderText = "INVERFIN\\usuario";
            txtUsuarioWindows.Size = new System.Drawing.Size(226, 22);
            txtUsuarioWindows.TabIndex = 2;
            // 
            // chkEsAdmin
            // 
            chkEsAdmin.AutoSize = true;
            chkEsAdmin.Location = new System.Drawing.Point(124, 127);
            chkEsAdmin.Name = "chkEsAdmin";
            chkEsAdmin.Size = new System.Drawing.Size(99, 17);
            chkEsAdmin.TabIndex = 3;
            chkEsAdmin.Text = "Administrador";
            chkEsAdmin.UseVisualStyleBackColor = true;
            // 
            // frmAgregarReclamadorPor
            // 
            AcceptButton = btnAgregar;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new System.Drawing.Size(362, 220);
            Controls.Add(chkEsAdmin);
            Controls.Add(txtUsuarioWindows);
            Controls.Add(lblUsuarioWindows);
            Controls.Add(btnCancelar);
            Controls.Add(btnAgregar);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAgregarReclamadorPor";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Agregar usuario";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblUsuarioWindows;
        private System.Windows.Forms.TextBox txtUsuarioWindows;
        private System.Windows.Forms.CheckBox chkEsAdmin;
    }
}