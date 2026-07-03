using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Punto.Forms
{
    public partial class frmProductos : Form
    {
        public frmProductos()
        {
            InitializeComponent();
        }

        Conexion conexion = new Conexion();

        private void frmProductos_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void CargarProductos()
        {
            try
            {
                using (MySqlConnection con = conexion.ObtenerConexion())
                {
                    string sql = @"SELECT
                                   producto_id AS ID,
                                   codigo AS Código,
                                   descripcion AS Descripción,
                                   precio AS Precio,
                                   stock AS Stock
                                   FROM productos";

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvProductos.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            decimal precio;
            int stock;

            if (txtCodigo.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el código del producto.");
                txtCodigo.Focus();
                return;
            }

            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese la descripción del producto.");
                txtNombre.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Precio inválido.");
                txtPrecio.Focus();
                return;
            }

            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("Stock inválido.");
                txtStock.Focus();
                return;
            }

            try
            {
                using (MySqlConnection con = conexion.ObtenerConexion())
                {
                    string sql = @"INSERT INTO productos
                           (codigo, descripcion, precio, stock)
                           VALUES
                           (@codigo, @descripcion, @precio, @stock)";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text.Trim());
                    cmd.Parameters.AddWithValue("@descripcion", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.Parameters.AddWithValue("@stock", stock);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Producto guardado correctamente.");

                    CargarProductos();

                    txtCodigo.Clear();
                    txtNombre.Clear();
                    txtPrecio.Clear();
                    txtStock.Clear();

                    txtCodigo.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar.\n\n" + ex.Message);
            }
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dgvProductos.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                txtCodigo.Text = dgvProductos.Rows[e.RowIndex].Cells["Código"].Value.ToString();
                txtNombre.Text = dgvProductos.Rows[e.RowIndex].Cells["Descripción"].Value.ToString();
                txtPrecio.Text = dgvProductos.Rows[e.RowIndex].Cells["Precio"].Value.ToString();
                txtStock.Text = dgvProductos.Rows[e.RowIndex].Cells["Stock"].Value.ToString();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            decimal precio;
            int stock;

            if (txtId.Text == "")
            {
                MessageBox.Show("Seleccione un producto para editar.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Precio inválido.");
                return;
            }

            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("Stock inválido.");
                return;
            }

            try
            {
                using (MySqlConnection con = conexion.ObtenerConexion())
                {
                    string sql = @"UPDATE productos
                           SET codigo=@codigo,
                               descripcion=@descripcion,
                               precio=@precio,
                               stock=@stock
                           WHERE producto_id=@id";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text.Trim());
                    cmd.Parameters.AddWithValue("@descripcion", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@id", txtId.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Producto actualizado correctamente.");

                    CargarProductos();

                    txtId.Clear();
                    txtCodigo.Clear();
                    txtNombre.Clear();
                    txtPrecio.Clear();
                    txtStock.Clear();

                    txtCodigo.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Desea eliminar este producto?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection con = conexion.ObtenerConexion())
                    {
                        string sql = "DELETE FROM productos WHERE producto_id=@id";

                        MySqlCommand cmd = new MySqlCommand(sql, con);

                        cmd.Parameters.AddWithValue("@id", txtId.Text);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Producto eliminado correctamente.");

                        CargarProductos();

                        txtId.Clear();
                        txtCodigo.Clear();
                        txtNombre.Clear();
                        txtPrecio.Clear();
                        txtStock.Clear();

                        txtCodigo.Focus();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = conexion.ObtenerConexion())
                {
                    string sql = @"SELECT
                           producto_id AS ID,
                           codigo AS Código,
                           descripcion AS Descripción,
                           precio AS Precio,
                           stock AS Stock
                           FROM productos
                           WHERE codigo LIKE @buscar
                           OR descripcion LIKE @buscar";

                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@buscar", "%" + txtBusqueda.Text.Trim() + "%");

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvProductos.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    
}