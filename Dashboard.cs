using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace FirstBillingSoftware
{
    public partial class Dashboard : Form
    {
        Timer timer = new Timer();

        public Dashboard()
        {
            InitializeComponent();
            this.Load += Dashboard_Load;
        }

        // ================= LOAD =================
        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboard();

            timer.Interval = 5000;
            timer.Tick += (s, e2) => LoadDashboard();
            timer.Start();
        }

        // ================= MAIN LOAD =================
        private void LoadDashboard()
        {
            LoadStats();
            LoadChart();
        }

        // ================= STATS =================
        private void LoadStats()
        {
            DBConnection.con.Open();

            lblTodaySales.Text = "Today Sales: " + GetValue(@"
                SELECT ISNULL(SUM(TotalAmount),0)
                FROM Bills
                WHERE CAST(BillDate AS DATE)=CAST(GETDATE() AS DATE)");

            lblMonthSales.Text = "Monthly Sales: " + GetValue(@"
                SELECT ISNULL(SUM(TotalAmount),0)
                FROM Bills
                WHERE MONTH(BillDate)=MONTH(GETDATE())
                AND YEAR(BillDate)=YEAR(GETDATE())");

            lblProducts.Text = "Products: " + GetValue("SELECT COUNT(*) FROM Products");
            lblCustomers.Text = "Customers: " + GetValue("SELECT COUNT(*) FROM Customers");
            lblLowStock.Text = "Low Stock: " + GetValue("SELECT COUNT(*) FROM Products WHERE StockQty < 5");

            DBConnection.con.Close();
        }

        // ================= SIMPLE BAR CHART =================
        private void LoadChart()
        {
            pnlChart.Controls.Clear();

            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT TOP 6 
                    DATENAME(MONTH, BillDate) AS MonthName,
                    SUM(TotalAmount) AS TotalSales
                FROM Bills
                GROUP BY DATENAME(MONTH, BillDate), MONTH(BillDate)
                ORDER BY MONTH(BillDate)", DBConnection.con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            int x = 40;

            foreach (DataRow row in dt.Rows)
            {
                int value = Convert.ToInt32(row["TotalSales"]);

                Panel bar = new Panel();
                bar.Width = 50;
                bar.Height = Math.Min(value / 10, 250);
                bar.Left = x;
                bar.Top = 300 - bar.Height;
                bar.BackColor = Color.SteelBlue;

                Label lbl = new Label();
                lbl.Text = row["MonthName"].ToString();
                lbl.Left = x;
                lbl.Top = 310;
                lbl.Width = 70;

                pnlChart.Controls.Add(bar);
                pnlChart.Controls.Add(lbl);

                x += 90;
            }
        }

        // ================= HELPER =================
        private string GetValue(string query)
        {
            SqlCommand cmd = new SqlCommand(query, DBConnection.con);
            return cmd.ExecuteScalar().ToString();
        }

        // ================= NAV =================
        private void btnDashboard_Click(object sender, EventArgs e) => LoadDashboard();
        private void btnCustomers_Click(object sender, EventArgs e) => LoadForm(new CustomerForm());
        private void btnProducts_Click(object sender, EventArgs e) => LoadForm(new ProductForm());
        private void btnBilling_Click(object sender, EventArgs e) => LoadForm(new BillingForm());
        private void btnReports_Click(object sender, EventArgs e) => LoadForm(new ReportForm());

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            new LoginForm().Show();
        }

        private void LoadForm(Form f)
        {
            pnlMain.Controls.Clear();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(f);
            f.Show();
        }
    }
}