namespace SistemaTienda
{
    partial class FrmConsultarProductos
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
            dgvConsulta = new DataGridView();
            btnRegresar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvConsulta).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.MintCream;
            lblTitulo.Location = new Point(256, 29);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(234, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "CONSULTA DE PRODUCTOS";
            // 
            // dgvConsulta
            // 
            dgvConsulta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConsulta.Location = new Point(96, 67);
            dgvConsulta.Name = "dgvConsulta";
            dgvConsulta.RowHeadersWidth = 62;
            dgvConsulta.Size = new Size(605, 312);
            dgvConsulta.TabIndex = 1;
            // 
            // btnRegresar
            // 
            btnRegresar.BackColor = Color.LightGreen;
            btnRegresar.Location = new Point(305, 385);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(171, 56);
            btnRegresar.TabIndex = 2;
            btnRegresar.Text = "REGRESAR";
            btnRegresar.UseVisualStyleBackColor = false;
            btnRegresar.Click += btnRegresar_Click_1;
            // 
            // FrmConsultarProductos
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSeaGreen;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRegresar);
            Controls.Add(dgvConsulta);
            Controls.Add(lblTitulo);
            Name = "FrmConsultarProductos";
            Text = "FrmConsultarProductos";
            ((System.ComponentModel.ISupportInitialize)dgvConsulta).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dgvConsulta;
        private Button btnRegresar;
    }
}