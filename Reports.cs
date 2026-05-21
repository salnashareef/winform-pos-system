using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace FirstBillingSoftware
{
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            LoadSales();
            LoadStock();
            LoadCustomers();
        }

        // ================= SALES =================
        private void LoadSales()
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT B.BillId, B.BillDate, 
                       D.ProductId, D.Quantity, D.Total
                FROM Bills B
                INNER JOIN BillDetails D ON B.BillId = D.BillId",
                DBConnection.con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridSales.DataSource = dt;

            decimal total = 0;
            foreach (DataRow row in dt.Rows)
                total += Convert.ToDecimal(row["Total"]);

            lblTotalSales.Text = "Total Sales: " + total;
        }

        // ================= STOCK =================
        private void LoadStock()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT ProductName, StockQty FROM Products",
                DBConnection.con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridStock.DataSource = dt;

            int totalStock = 0;
            foreach (DataRow row in dt.Rows)
                totalStock += Convert.ToInt32(row["StockQty"]);

            lblStock.Text = "Total Stock: " + totalStock;
        }

        // ================= CUSTOMERS =================
        private void LoadCustomers()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT CustomerName, Phone FROM Customers",
                DBConnection.con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridCustomers.DataSource = dt;

            lblCustomers.Text = "Total Customers: " + dt.Rows.Count;
        }
    }
}