namespace Restaurante.Presentacion.Administracion.Usuarios
{
    partial class FrmUsuarios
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
            dgvUsuarios = new DataGridView();
            colUsuario = new DataGridViewTextBoxColumn();
            colNombreCompleto = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colRol = new DataGridViewTextBoxColumn();
            colActivo = new DataGridViewCheckBoxColumn();
            pnlEdicion = new Panel();
            lblUsuario = new Label();
            lblNombre = new Label();
            lblEmail = new Label();
            lblRol = new Label();
            lblClave = new Label();
            lblAyudaClave = new Label();
            txtUsuario = new TextBox();
            txtNombre = new TextBox();
            txtEmail = new TextBox();
            cmbRol = new ComboBox();
            txtClave = new TextBox();
            chkActivo = new CheckBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            pnlEdicion.SuspendLayout();
            SuspendLayout();
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Columns.AddRange(new DataGridViewColumn[] { colUsuario, colNombreCompleto, colEmail, colRol, colActivo });
            dgvUsuarios.Dock = DockStyle.Fill;
            dgvUsuarios.Location = new Point(0, 0);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(595, 430);
            dgvUsuarios.TabIndex = 0;
            dgvUsuarios.SelectionChanged += dgvUsuarios_SelectionChanged;
            // 
            // colUsuario
            // 
            colUsuario.DataPropertyName = "NombreUsuario";
            colUsuario.FillWeight = 18F;
            colUsuario.HeaderText = "Usuario";
            colUsuario.Name = "colUsuario";
            colUsuario.ReadOnly = true;
            // 
            // colNombreCompleto
            // 
            colNombreCompleto.DataPropertyName = "NombreCompleto";
            colNombreCompleto.FillWeight = 28F;
            colNombreCompleto.HeaderText = "Nombre completo";
            colNombreCompleto.Name = "colNombreCompleto";
            colNombreCompleto.ReadOnly = true;
            // 
            // colEmail
            // 
            colEmail.DataPropertyName = "Email";
            colEmail.FillWeight = 28F;
            colEmail.HeaderText = "Correo";
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            // 
            // colRol
            // 
            colRol.DataPropertyName = "NombreRol";
            colRol.FillWeight = 16F;
            colRol.HeaderText = "Rol";
            colRol.Name = "colRol";
            colRol.ReadOnly = true;
            // 
            // colActivo
            // 
            colActivo.DataPropertyName = "Activo";
            colActivo.FillWeight = 10F;
            colActivo.HeaderText = "Activo";
            colActivo.Name = "colActivo";
            colActivo.ReadOnly = true;
            // 
            // pnlEdicion
            // 
            pnlEdicion.BackColor = Color.FromArgb(128, 128, 255);
            pnlEdicion.Controls.Add(lblUsuario);
            pnlEdicion.Controls.Add(lblNombre);
            pnlEdicion.Controls.Add(lblEmail);
            pnlEdicion.Controls.Add(lblRol);
            pnlEdicion.Controls.Add(lblClave);
            pnlEdicion.Controls.Add(lblAyudaClave);
            pnlEdicion.Controls.Add(txtUsuario);
            pnlEdicion.Controls.Add(txtNombre);
            pnlEdicion.Controls.Add(txtEmail);
            pnlEdicion.Controls.Add(cmbRol);
            pnlEdicion.Controls.Add(txtClave);
            pnlEdicion.Controls.Add(chkActivo);
            pnlEdicion.Controls.Add(btnNuevo);
            pnlEdicion.Controls.Add(btnGuardar);
            pnlEdicion.Controls.Add(btnEliminar);
            pnlEdicion.Dock = DockStyle.Right;
            pnlEdicion.Location = new Point(595, 0);
            pnlEdicion.Name = "pnlEdicion";
            pnlEdicion.Size = new Size(305, 430);
            pnlEdicion.TabIndex = 1;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.Location = new Point(15, 10);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(67, 20);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario ";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(15, 65);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(151, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombres completos";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(15, 120);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(137, 20);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Correo Electronico";
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRol.Location = new Point(15, 175);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(88, 20);
            lblRol.TabIndex = 3;
            lblRol.Text = "Tipo de Rol";
            // 
            // lblClave
            // 
            lblClave.AutoSize = true;
            lblClave.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClave.Location = new Point(15, 230);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(88, 20);
            lblClave.TabIndex = 4;
            lblClave.Text = "Contraseña";
            // 
            // lblAyudaClave
            // 
            lblAyudaClave.AutoSize = true;
            lblAyudaClave.ForeColor = Color.DimGray;
            lblAyudaClave.Location = new Point(15, 275);
            lblAyudaClave.Name = "lblAyudaClave";
            lblAyudaClave.Size = new Size(0, 15);
            lblAyudaClave.TabIndex = 5;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(15, 30);
            txtUsuario.MaxLength = 50;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(270, 23);
            txtUsuario.TabIndex = 6;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(15, 85);
            txtNombre.MaxLength = 100;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(270, 23);
            txtNombre.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(15, 140);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(270, 23);
            txtEmail.TabIndex = 8;
            // 
            // cmbRol
            // 
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(15, 204);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(270, 23);
            cmbRol.TabIndex = 9;
            cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
            // 
            // txtClave
            // 
            txtClave.Location = new Point(15, 253);
            txtClave.MaxLength = 100;
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(270, 23);
            txtClave.TabIndex = 10;
            txtClave.UseSystemPasswordChar = true;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Location = new Point(15, 300);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(60, 19);
            chkActivo.TabIndex = 11;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.Lime;
            btnNuevo.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevo.Location = new Point(15, 335);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(130, 32);
            btnNuevo.TabIndex = 12;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.Chartreuse;
            btnGuardar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(155, 335);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(130, 32);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(192, 0, 0);
            btnEliminar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.Black;
            btnEliminar.Location = new Point(15, 375);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(270, 32);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 430);
            Controls.Add(dgvUsuarios);
            Controls.Add(pnlEdicion);
            MaximizeBox = false;
            Name = "FrmUsuarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Usuarios";
            Load += FrmUsuarios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            pnlEdicion.ResumeLayout(false);
            pnlEdicion.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvUsuarios;
        private DataGridViewTextBoxColumn colUsuario;
        private DataGridViewTextBoxColumn colNombreCompleto;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colRol;
        private DataGridViewCheckBoxColumn colActivo;
        private Panel pnlEdicion;
        private Label lblUsuario;
        private Label lblNombre;
        private Label lblEmail;
        private Label lblRol;
        private Label lblClave;
        private Label lblAyudaClave;
        private TextBox txtUsuario;
        private TextBox txtNombre;
        private TextBox txtEmail;
        private ComboBox cmbRol;
        private TextBox txtClave;
        private CheckBox chkActivo;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEliminar;
    }
}
