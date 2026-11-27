namespace SistemaTienda
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnGestionProductos_Click(object sender, EventArgs e)
        {

            FrmProductos productos = new FrmProductos();
            productos.ShowDialog();

        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            FrmConsultarProductos Consulta = new FrmConsultarProductos();
            Consulta.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {           
          FrmAcceso acceso = new FrmAcceso();
            acceso.Show();
            this.Close();
            
        }
    }
}
