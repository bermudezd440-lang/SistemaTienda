namespace SistemaTienda
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnGestionProductos = new Button();
            btnConsultar = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.ForestGreen;
            label1.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(30, 25);
            label1.Name = "label1";
            label1.Size = new Size(820, 70);
            label1.TabIndex = 0;
            label1.Text = "\tSISTEMA DE GESTIÓN DE UNA TIENDA";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnGestionProductos
            // 
            btnGestionProductos.BackColor = Color.Teal;
            btnGestionProductos.FlatStyle = FlatStyle.Flat;
            btnGestionProductos.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGestionProductos.Location = new Point(310, 126);
            btnGestionProductos.Name = "btnGestionProductos";
            btnGestionProductos.Size = new Size(336, 65);
            btnGestionProductos.TabIndex = 1;
            btnGestionProductos.Text = "GESTIÓN DE PRODUCTOS";
            btnGestionProductos.UseVisualStyleBackColor = false;
            btnGestionProductos.Click += btnGestionProductos_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.Teal;
            btnConsultar.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultar.Location = new Point(310, 245);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(336, 65);
            btnConsultar.TabIndex = 2;
            btnConsultar.Text = "CONSULTAR PRODUCTOS";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Orange;
            btnSalir.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(310, 360);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(336, 65);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "SALIR DEL SISTEMA";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(878, 544);
            Controls.Add(btnSalir);
            Controls.Add(btnConsultar);
            Controls.Add(btnGestionProductos);
            Controls.Add(label1);
            ForeColor = Color.White;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Gestión de una Tienda";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button btnGestionProductos;
        private Button btnConsultar;
        private Button btnSalir;
    }
}
