using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaTienda
{
    public partial class FrmAcceso : Form
    {
        public FrmAcceso()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = "contraseña";
            string contraseña = "1234";

            if (txtUsuario.Text == usuario && txtContraseña.Text == contraseña)
            {
                MessageBox.Show("Ingreso exitoso.", "Bienvenido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form1 menu = new Form1();
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                txtContraseña.Clear();
                txtUsuario.Clear();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
