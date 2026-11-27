using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SistemaTienda
{
    public partial class FrmConsultarProductos : Form
    {
        private string cadenaConexion = "Server=localhost;Database=registro de productos;User Id=sa;Password=dayana24;Encrypt=False;TrustServerCertificate=True;";

        public FrmConsultarProductos()
        {
            InitializeComponent();
            CargarProductos();
        }

        private void CargarProductos()
        {
            try
            {
                using (SqlConnection conexion =
                    new SqlConnection(cadenaConexion))
                {
                    string consulta = @"
                        SELECT
                            m.Id_Productos AS Codigo,
                            m.Nombre,
                            m.Precio,
                            m.Cantidad,
                            c.Nombre AS Categoria
                        FROM Mercancia m
                        INNER JOIN Categoria c
                            ON m.Id_Categoria = c.Id_Categoria";

                    SqlDataAdapter adaptador =
                        new SqlDataAdapter(consulta, conexion);

                    DataTable tabla = new DataTable();

                    adaptador.Fill(tabla);

                    dgvConsulta.DataSource = tabla;
                    dgvConsulta.ReadOnly = true;
                    dgvConsulta.AllowUserToAddRows = false;
                    dgvConsulta.AllowUserToDeleteRows = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al consultar productos: " + ex.Message);
            }
        }

        private void btnRegresar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
