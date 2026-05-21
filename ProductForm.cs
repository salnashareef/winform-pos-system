using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace FirstBillingSoftware
{
    public partial class ProductForm : Form
    {
        int selectedProductID = 0;

        public ProductForm()
        {
            InitializeComponent();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Products", DBConnection.con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProducts.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                DBConnection.con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Products (ProductName, Price, StockQty) VALUES (@name,@price,@qty)",
                    DBConnection.con);

                cmd.Parameters.AddWithValue("@name", txtProductName.Text);
                cmd.Parameters.AddWithValue("@price", txtPrice.Text);
                cmd.Parameters.AddWithValue("@qty", txtQuantity.Text);

                cmd.ExecuteNonQuery();
                DBConnection.con.Close();

                MessageBox.Show("Product Saved");

                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                DBConnection.con.Close();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductID == 0)
            {
                MessageBox.Show("Select a product first");
                return;
            }

            try
            {
                DBConnection.con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Products SET ProductName=@name, Price=@price, StockQty=@qty WHERE ProductID=@id",
                    DBConnection.con);

                cmd.Parameters.AddWithValue("@id", selectedProductID);
                cmd.Parameters.AddWithValue("@name", txtProductName.Text);
                cmd.Parameters.AddWithValue("@price", txtPrice.Text);
                cmd.Parameters.AddWithValue("@qty", txtQuantity.Text);

                cmd.ExecuteNonQuery();
                DBConnection.con.Close();

                MessageBox.Show("Product Updated");

                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                DBConnection.con.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductID == 0)
            {
                MessageBox.Show("Select a product first");
                return;
            }

            try
            {
                DBConnection.con.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Products WHERE ProductID=@id",
                    DBConnection.con);

                cmd.Parameters.AddWithValue("@id", selectedProductID);

                cmd.ExecuteNonQuery();
                DBConnection.con.Close();

                MessageBox.Show("Product Deleted");

                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                DBConnection.con.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        void ClearFields()
        {
            txtProductName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            selectedProductID = 0;
        }

        // Added missing label click handlers referenced by Designer.
        private void lblProductName_Click(object sender, EventArgs e)
        {
            // No action required for label click; method present to satisfy Designer event hookup.
        }

        private void lblQuantity_Click(object sender, EventArgs e)
        {
            // No action required for label click; method present to satisfy Designer event hookup.
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedProductID = Convert.ToInt32(
                    dgvProducts.Rows[e.RowIndex].Cells["ProductID"].Value);

                txtProductName.Text =
                    dgvProducts.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();

                txtPrice.Text =
                    dgvProducts.Rows[e.RowIndex].Cells["Price"].Value.ToString();

                txtQuantity.Text =
                    dgvProducts.Rows[e.RowIndex].Cells["StockQty"].Value.ToString();
            }
        }

        // Added missing handler that was referenced in the Designer file.
        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Reuse existing logic: forward to CellClick handler.
            dgvProducts_CellClick(sender, e);
        }
    }
}