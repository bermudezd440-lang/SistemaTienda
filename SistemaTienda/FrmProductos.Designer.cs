namespace SistemaTienda
{
    partial class FrmProductos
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
            lblTitulo = new Label();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblCategoria = new Label();
            cmbCategoria = new ComboBox();
            dgvProductos = new DataGridView();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnRegresar = new Button();
            lblPrecio = new Label();
            txtPrecio = new TextBox();
            label1 = new Label();
            txtCantidad = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Green;
            lblTitulo.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(159, 30);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(507, 43);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "REGISTRO DE PRODUCTOS";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.BackColor = Color.MintCream;
            lblCodigo.Location = new Point(64, 107);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(115, 25);
            lblCodigo.TabIndex = 1;
            lblCodigo.Text = "Id productos";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(227, 101);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(180, 31);
            txtCodigo.TabIndex = 2;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.BackColor = Color.MintCream;
            lblNombre.Location = new Point(16, 160);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(186, 25);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre del producto";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(227, 160);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(180, 31);
            txtNombre.TabIndex = 4;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.BackColor = Color.MintCream;
            lblCategoria.Location = new Point(79, 221);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(88, 25);
            lblCategoria.TabIndex = 5;
            lblCategoria.Text = "Categoria";
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(227, 218);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(180, 33);
            cmbCategoria.TabIndex = 6;
            // 
            // dgvProductos
            // 
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(433, 96);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 62;
            dgvProductos.Size = new Size(421, 277);
            dgvProductos.TabIndex = 9;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.PaleGreen;
            btnGuardar.Location = new Point(64, 431);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(123, 34);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.LightGreen;
            btnActualizar.Location = new Point(302, 507);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(123, 34);
            btnActualizar.TabIndex = 12;
            btnActualizar.Text = "ACTUALIZAR";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.PaleGreen;
            btnEliminar.Location = new Point(64, 507);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(123, 34);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.LightGreen;
            btnLimpiar.Location = new Point(302, 431);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(123, 34);
            btnLimpiar.TabIndex = 14;
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.BackColor = Color.Tomato;
            btnRegresar.Location = new Point(604, 448);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(166, 80);
            btnRegresar.TabIndex = 15;
            btnRegresar.Text = "REGRESAR";
            btnRegresar.UseVisualStyleBackColor = false;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.BackColor = Color.MintCream;
            lblPrecio.Location = new Point(93, 286);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(60, 25);
            lblPrecio.TabIndex = 16;
            lblPrecio.Text = "Precio";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(227, 280);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(180, 31);
            txtPrecio.TabIndex = 17;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Snow;
            label1.Location = new Point(79, 338);
            label1.Name = "label1";
            label1.Size = new Size(83, 25);
            label1.TabIndex = 18;
            label1.Text = "Cantidad";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(227, 338);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(180, 31);
            txtCantidad.TabIndex = 19;
            // 
            // FrmProductos
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSeaGreen;
            ClientSize = new Size(878, 594);
            Controls.Add(txtCantidad);
            Controls.Add(label1);
            Controls.Add(txtPrecio);
            Controls.Add(lblPrecio);
            Controls.Add(btnRegresar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvProductos);
            Controls.Add(cmbCategoria);
            Controls.Add(lblCategoria);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(txtCodigo);
            Controls.Add(lblCodigo);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmProductos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "REGISTRO DE PRODUCTOS";
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblCategoria;
        private ComboBox cmbCategoria;
        private DataGridView dgvProductos;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Button btnRegresar;
        private Label lblPrecio;
        private TextBox txtPrecio;
        private Label label1;
        private TextBox txtCantidad;
    }
}