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
                m.Cantidad,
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtCodigo.Text.Trim() == "" ||
                    txtNombre.Text.Trim() == "" ||
                    txtPrecio.Text.Trim() == "" ||
                    txtCantidad.Text.Trim() == "" ||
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

                if (!int.TryParse(txtCantidad.Text, out int cantidad))
                {
                    MessageBox.Show("Ingresa una cantidad válida.");
                    return;
                }

                string consulta = @"
                INSERT INTO Mercancia
                (Id_Productos, Nombre, Precio, Id_Categoria, Cantidad)
                VALUES
                (@Codigo, @Nombre, @Precio, @Categoria, @Cantidad)";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@Codigo", txtCodigo.Text.Trim());
                    comando.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                    comando.Parameters.AddWithValue("@Precio", precio);
                    comando.Parameters.AddWithValue("@Categoria", cmbCategoria.SelectedValue);
                    comando.Parameters.AddWithValue("@Cantidad", cantidad);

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

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtCodigo.Text.Trim() == "" ||
                    txtNombre.Text.Trim() == "" ||
                    txtPrecio.Text.Trim() == "" ||
                    txtCantidad.Text.Trim() == "" ||
                    cmbCategoria.SelectedValue == null)
                {
                    MessageBox.Show("Selecciona un producto y completa todos los campos.");
                    return;
                }

                if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
                {
                    MessageBox.Show("Ingresa un precio válido.");
                    return;
                }
                
                if (!int.TryParse(txtCantidad.Text, out int cantidad))
                {
                    MessageBox.Show("Ingresa una cantidad válida.");
                    return;
                }
                string consulta = @"
            UPDATE Mercancia
            SET Nombre = @Nombre,
                Precio = @Precio,
                Id_Categoria = @Categoria,
                Cantidad = @Cantidad,
            WHERE Id_Productos = @Codigo";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))

                {
                    comando.Parameters.AddWithValue("@Codigo", txtCodigo.Text.Trim());
                    comando.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                    comando.Parameters.AddWithValue("@Precio", precio);
                    comando.Parameters.AddWithValue("@Categoria", cmbCategoria.SelectedValue);
                    comando.Parameters.AddWithValue("@Cantidad", cantidad);
                    comando.Parameters.AddWithValue("@Codigo", txtCodigo.Text.Trim());

                    conexion.Open();

                    int filas = comando.ExecuteNonQuery();

                    conexion.Close();

                    if (filas > 0)
                    {
                        MessageBox.Show("Producto actualizado correctamente.");
                        CargarProductos();
                    }
                    else
                    {
                        MessageBox.Show("No se encontró el producto.");
                    }
                }
            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open)
                    conexion.Close();

                MessageBox.Show("Error al actualizar el producto: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtCodigo.Text.Trim() == "")
                {
                    MessageBox.Show("Selecciona un producto para eliminar.");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Estás seguro de que deseas eliminar este producto?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.No)
                {
                    return;
                }

                string consulta = @"
            DELETE FROM Mercancia
            WHERE Id_Productos = @Codigo";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue(
                        "@Codigo", txtCodigo.Text.Trim());

                    conexion.Open();

                    int filas = comando.ExecuteNonQuery();

                    conexion.Close();

                    if (filas > 0)
                    {
                        MessageBox.Show("Producto eliminado correctamente.");
                CargarProductos();

                        txtCodigo.Clear();
                        txtNombre.Clear();
                        txtPrecio.Clear();
                        txtCantidad.Clear();
                        cmbCategoria.SelectedIndex = -1;
                    }
                    else
                    {
                        MessageBox.Show("No se encontró el producto.");
                    }
                }
            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open)
                    conexion.Close();

                MessageBox.Show("Error al eliminar el producto: " + ex.Message);
            }
            }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();

            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = -1;

            dgvProductos.ClearSelection();
            txtCodigo.Focus();

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}


