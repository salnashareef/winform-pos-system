namespace FirstBillingSoftware
{
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlChart;

        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnBilling;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnLogout;

        private System.Windows.Forms.Label lblTodaySales;
        private System.Windows.Forms.Label lblMonthSales;
        private System.Windows.Forms.Label lblProducts;
        private System.Windows.Forms.Label lblCustomers;
        private System.Windows.Forms.Label lblLowStock;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlChart = new System.Windows.Forms.Panel();

            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnBilling = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();

            this.lblTodaySales = new System.Windows.Forms.Label();
            this.lblMonthSales = new System.Windows.Forms.Label();
            this.lblProducts = new System.Windows.Forms.Label();
            this.lblCustomers = new System.Windows.Forms.Label();
            this.lblLowStock = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // FORM
            this.Text = "POS Dashboard";
            this.ClientSize = new System.Drawing.Size(1300, 750);

            // SIDEBAR
            pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            pnlSidebar.Width = 200;
            pnlSidebar.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);

            SetupButton(btnDashboard, "Dashboard", 50);
            SetupButton(btnCustomers, "Customers", 110);
            SetupButton(btnProducts, "Products", 170);
            SetupButton(btnBilling, "Billing", 230);
            SetupButton(btnReports, "Reports", 290);
            SetupButton(btnLogout, "Logout", 380);

            pnlSidebar.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                btnDashboard, btnCustomers, btnProducts, btnBilling, btnReports, btnLogout
            });

            // EVENTS
            btnDashboard.Click += btnDashboard_Click;
            btnCustomers.Click += btnCustomers_Click;
            btnProducts.Click += btnProducts_Click;
            btnBilling.Click += btnBilling_Click;
            btnReports.Click += btnReports_Click;
            btnLogout.Click += btnLogout_Click;

            // MAIN
            pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlMain.BackColor = System.Drawing.Color.White;

            // TOP STATS
            pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTop.Height = 120;

            SetupCard(lblTodaySales, "Today Sales: 0", 20);
            SetupCard(lblMonthSales, "Monthly Sales: 0", 260);
            SetupCard(lblProducts, "Products: 0", 500);
            SetupCard(lblCustomers, "Customers: 0", 740);
            SetupCard(lblLowStock, "Low Stock: 0", 980);

            pnlTop.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblTodaySales, lblMonthSales, lblProducts, lblCustomers, lblLowStock
            });

            // CHART PANEL
            pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlChart.BackColor = System.Drawing.Color.WhiteSmoke;

            pnlMain.Controls.Add(pnlChart);
            pnlMain.Controls.Add(pnlTop);

            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlSidebar);

            this.ResumeLayout(false);
        }

        private void SetupButton(System.Windows.Forms.Button btn, string text, int top)
        {
            btn.Text = text;
            btn.Width = 170;
            btn.Height = 40;
            btn.Left = 15;
            btn.Top = top;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.ForeColor = System.Drawing.Color.White;
            btn.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
        }

        private void SetupCard(System.Windows.Forms.Label lbl, string text, int left)
        {
            lbl.Text = text;
            lbl.Left = left;
            lbl.Top = 40;
            lbl.Width = 200;
            lbl.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
        }
    }
}