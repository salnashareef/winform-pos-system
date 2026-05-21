namespace FirstBillingSoftware
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblCustomers;

        private System.Windows.Forms.DataGridView dataGridSales;
        private System.Windows.Forms.DataGridView dataGridStock;
        private System.Windows.Forms.DataGridView dataGridCustomers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();

            this.lblTotalSales = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblCustomers = new System.Windows.Forms.Label();

            this.dataGridSales = new System.Windows.Forms.DataGridView();
            this.dataGridStock = new System.Windows.Forms.DataGridView();
            this.dataGridCustomers = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridSales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridCustomers)).BeginInit();

            this.SuspendLayout();

            // ---------------- TITLE ----------------
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Text = "DASHBOARD REPORT";

            // ---------------- LABELS ----------------
            this.lblTotalSales.Location = new System.Drawing.Point(20, 50);
            this.lblTotalSales.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblStock.Location = new System.Drawing.Point(250, 50);
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblCustomers.Location = new System.Drawing.Point(450, 50);
            this.lblCustomers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            // ---------------- SALES GRID ----------------
            this.dataGridSales.Location = new System.Drawing.Point(20, 90);
            this.dataGridSales.Size = new System.Drawing.Size(300, 200);

            // ---------------- STOCK GRID ----------------
            this.dataGridStock.Location = new System.Drawing.Point(340, 90);
            this.dataGridStock.Size = new System.Drawing.Size(300, 200);

            // ---------------- CUSTOMER GRID ----------------
            this.dataGridCustomers.Location = new System.Drawing.Point(20, 310);
            this.dataGridCustomers.Size = new System.Drawing.Size(300, 200);

            // ---------------- FORM ----------------
            this.ClientSize = new System.Drawing.Size(700, 550);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblTotalSales);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.lblCustomers);

            this.Controls.Add(this.dataGridSales);
            this.Controls.Add(this.dataGridStock);
            this.Controls.Add(this.dataGridCustomers);

            this.Text = "Report Dashboard";
            this.Load += new System.EventHandler(this.ReportForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridSales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridCustomers)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}