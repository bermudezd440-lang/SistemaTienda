namespace SistemaTienda
{
    partial class FrmAcceso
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
            lblUsuario = new Label();
            lblContraseña = new Label();
            txtUsuario = new TextBox();
            txtContraseña = new TextBox();
            btnIngresar = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.White;
            lblTitulo.Location = new Point(309, 45);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(163, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = " INICIO DE SESIÓN";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.BackColor = Color.MintCream;
            lblUsuario.Location = new Point(130, 132);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(92, 25);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "USUARIO:";
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.BackColor = Color.MintCream;
            lblContraseña.Location = new Point(113, 214);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(130, 25);
            lblContraseña.TabIndex = 2;
            lblContraseña.Text = "CONTRASEÑA:";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(288, 127);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(210, 31);
            txtUsuario.TabIndex = 3;
            // 
            // txtContraseña
            // 
            txtContraseña.Location = new Point(288, 214);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(210, 31);
            txtContraseña.TabIndex = 4;
            txtContraseña.UseSystemPasswordChar = true;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.SpringGreen;
            btnIngresar.Location = new Point(158, 310);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(152, 82);
            btnIngresar.TabIndex = 5;
            btnIngresar.Text = "INGRESAR";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Coral;
            btnSalir.Location = new Point(474, 310);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(129, 82);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // FrmAcceso
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSeaGreen;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnIngresar);
            Controls.Add(txtContraseña);
            Controls.Add(txtUsuario);
            Controls.Add(lblContraseña);
            Controls.Add(lblUsuario);
            Controls.Add(lblTitulo);
            Name = "FrmAcceso";
            Text = "FrmAcceso";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblUsuario;
        private Label lblContraseña;
        private TextBox txtUsuario;
        private TextBox txtContraseña;
        private Button btnIngresar;
        private Button btnSalir;
    }
}