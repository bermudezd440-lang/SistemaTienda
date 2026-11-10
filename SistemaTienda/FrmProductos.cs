using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SistemaTienda
{
    public partial class FrmProductos : Form
    {
    
        private string cadenaConexion = "Server=localhost;Database=registro de productos;User Id=sa;Password=dayana24;Encrypt=False;TrustServerCertificate=True;";
        private SqlConnection conexion = null!;
        
        public FrmProductos()
        {
            InitializeComponent();

            conexion = new SqlConnection(cadenaConexion);

            ProbarConexion();

            CargarProductos();

            CargarCategorias();
        }

        private void CargarCategorias()
        {
            try
            {
                string consulta = "SELECT Id_Categoria, Nombre FROM Categoria";

                SqlDataAdapter adaptador =
                    new SqlDataAdapter(consulta, conexion);

                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                cmbCategoria.DataSource = tabla;
                cmbCategoria.DisplayMember = "Nombre";
                cmbCategoria.ValueMember = "Id_Categoria";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message);
            }
        }

        private void CargarProductos()
        {
            try
            {
                string consulta = @"
            SELECT
                m.Id_Productos,
                m.Nombre,
                m.Precio,
                c.Nombre AS Categoria
            FROM Mercancia m
            INNER JOIN Categoria c
                ON m.Id_Categoria = c.Id_Categoria";

                SqlDataAdapter adaptador =
                    new SqlDataAdapter(consulta, conexion);

                DataTable tabla = new DataTable();

                adaptador.Fill(tabla);

                dgvProductos.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar productos: " + ex.Message);
            }
        }


        private void ProbarConexion()
        {
            try
            {
                conexion.Open();

                MessageBox.Show("Conexión exitosa con SQL Server",
                    "SistemaTienda",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtCodigo.Text.Trim() == "" ||
                    txtNombre.Text.Trim() == "" ||
                    txtPrecio.Text.Trim() == "" ||
                    cmbCategoria.SelectedValue == null)
                {
                    MessageBox.Show("Por favor, completa todos los campos.");
                    return;
                }

                if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
                {
                    MessageBox.Show("Ingresa un precio válido.");
                    return;
                }

                string consulta = @"
            INSERT INTO Mercancia
            (Id_Productos, Nombre, Precio, Id_Categoria)
            VALUES
            (@Codigo, @Nombre, @Precio, @Categoria)";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@Codigo", txtCodigo.Text.Trim());
                    comando.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                    comando.Parameters.AddWithValue("@Precio", precio);
                    comando.Parameters.AddWithValue("@Categoria", cmbCategoria.SelectedValue);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                    conexion.Close();
                }

                MessageBox.Show("Producto guardado correctamente.");

                CargarProductos();
            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open)
                    conexion.Close();

                MessageBox.Show("Error al guardar el producto: " + ex.Message);
            }
        }

    }

}


