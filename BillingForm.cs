using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace FirstBillingSoftware
{
    public partial class BillingForm : Form
    {
        DataGridViewRow lastDeletedRow;
        PrintDocument printDoc = new PrintDocument();

        public BillingForm()
        {
            InitializeComponent();
            this.Load += BillingForm_Load;
        }

        // ================= LOAD =================
        private void BillingForm_Load(object sender, EventArgs e)
        {
            SetupGrid();
            GenerateBillId();
            LoadCustomers();
            LoadProducts();

            printDoc.PrintPage += PrintPage;
        }

        // ================= GRID =================
        private void SetupGrid()
        {
            dgvBill.Columns.Clear();

            dgvBill.ColumnCount = 5;
            dgvBill.Columns[0].Name = "ProductId";
            dgvBill.Columns[1].Name = "Product";
            dgvBill.Columns[2].Name = "Qty";
            dgvBill.Columns[3].Name = "Price";
            dgvBill.Columns[4].Name = "Total";

            dgvBill.AllowUserToAddRows = false;
            dgvBill.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ================= BILL ID =================
        private void GenerateBillId()
        {
            txtBillId.Text = DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        // ================= LOAD CUSTOMERS =================
        private void LoadCustomers()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT CustomerId, CustomerName FROM Customers",
                DBConnection.con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbCustomer.DataSource = dt;
            cmbCustomer.DisplayMember = "CustomerName";
            cmbCustomer.ValueMember = "CustomerId";
        }

        // ================= LOAD PRODUCTS =================
        private void LoadProducts()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT ProductId, ProductName, Price, StockQty FROM Products",
                DBConnection.con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbProduct.DataSource = dt;
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductId";
        }

        // ================= AUTO PRICE =================
        private void cmbProduct_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataRowView row = (DataRowView)cmbProduct.SelectedItem;
            txtPrice.Text = row["Price"].ToString();
        }

        // ================= ADD ITEM =================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            int productId = Convert.ToInt32(cmbProduct.SelectedValue);
            string productName = cmbProduct.Text;
            int qty = Convert.ToInt32(txtQty.Text);
            decimal price = Convert.ToDecimal(txtPrice.Text);

            // STOCK CHECK
            DBConnection.con.Open();
            SqlCommand stockCmd = new SqlCommand(
                "SELECT StockQty FROM Products WHERE ProductId=@id",
                DBConnection.con);

            stockCmd.Parameters.AddWithValue("@id", productId);
            int stock = Convert.ToInt32(stockCmd.ExecuteScalar());
            DBConnection.con.Close();

            if (qty > stock)
            {
                MessageBox.Show("Not enough stock!");
                return;
            }

            decimal total = qty * price;

            dgvBill.Rows.Add(productId, productName, qty, price, total);
            UpdateTotal();
        }

        // ================= UPDATE ITEM =================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvBill.CurrentRow == null) return;

            int qty = Convert.ToInt32(txtQty.Text);
            decimal price = Convert.ToDecimal(txtPrice.Text);

            DataGridViewRow row = dgvBill.CurrentRow;

            row.Cells[1].Value = cmbProduct.Text;
            row.Cells[2].Value = qty;
            row.Cells[3].Value = price;
            row.Cells[4].Value = qty * price;

            UpdateTotal();
        }

        // ================= DELETE =================
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvBill.CurrentRow == null) return;

            lastDeletedRow = (DataGridViewRow)dgvBill.CurrentRow.Clone();

            for (int i = 0; i < dgvBill.CurrentRow.Cells.Count; i++)
                lastDeletedRow.Cells[i].Value = dgvBill.CurrentRow.Cells[i].Value;

            dgvBill.Rows.Remove(dgvBill.CurrentRow);

            UpdateTotal();
        }

        // ================= UNDO DELETE =================
        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (lastDeletedRow == null)
            {
                MessageBox.Show("Nothing to undo!");
                return;
            }

            dgvBill.Rows.Add(
                lastDeletedRow.Cells[0].Value,
                lastDeletedRow.Cells[1].Value,
                lastDeletedRow.Cells[2].Value,
                lastDeletedRow.Cells[3].Value,
                lastDeletedRow.Cells[4].Value
            );

            lastDeletedRow = null;
            UpdateTotal();
        }

        // ================= TOTAL =================
        private void UpdateTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvBill.Rows)
            {
                if (row.Cells[4].Value != null)
                    total += Convert.ToDecimal(row.Cells[4].Value);
            }

            lblTotal.Text = "Total: " + total;
        }

        // ================= CLEAR =================
        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvBill.Rows.Clear();
            txtQty.Clear();
            txtPrice.Clear();
            GenerateBillId();
            UpdateTotal();
        }

        // ================= SAVE BILL =================
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBill.Rows.Count == 0)
                {
                    MessageBox.Show("No items in bill!");
                    return;
                }

                DBConnection.con.Open();

                decimal grandTotal = Convert.ToDecimal(lblTotal.Text.Replace("Total: ", ""));

                // BILL HEADER
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Bills (CustomerId, TotalAmount) OUTPUT INSERTED.BillId VALUES (@cid,@total)",
                    DBConnection.con);

                cmd.Parameters.AddWithValue("@cid", cmbCustomer.SelectedValue);
                cmd.Parameters.AddWithValue("@total", grandTotal);

                int billId = (int)cmd.ExecuteScalar();

                // BILL DETAILS
                foreach (DataGridViewRow row in dgvBill.Rows)
                {
                    if (row.IsNewRow) continue;

                    int productId = Convert.ToInt32(row.Cells[0].Value);
                    int qty = Convert.ToInt32(row.Cells[2].Value);
                    decimal price = Convert.ToDecimal(row.Cells[3].Value);
                    decimal total = Convert.ToDecimal(row.Cells[4].Value);

                    SqlCommand cmd2 = new SqlCommand(
                        "INSERT INTO BillDetails (BillId, ProductId, Quantity, Price, Total) VALUES (@b,@p,@q,@pr,@t)",
                        DBConnection.con);

                    cmd2.Parameters.AddWithValue("@b", billId);
                    cmd2.Parameters.AddWithValue("@p", productId);
                    cmd2.Parameters.AddWithValue("@q", qty);
                    cmd2.Parameters.AddWithValue("@pr", price);
                    cmd2.Parameters.AddWithValue("@t", total);

                    cmd2.ExecuteNonQuery();

                    // STOCK UPDATE
                    SqlCommand stock = new SqlCommand(
                        "UPDATE Products SET StockQty = StockQty - @q WHERE ProductId=@p",
                        DBConnection.con);

                    stock.Parameters.AddWithValue("@q", qty);
                    stock.Parameters.AddWithValue("@p", productId);

                    stock.ExecuteNonQuery();
                }

                DBConnection.con.Close();

                MessageBox.Show("Bill Saved Successfully!");

                dgvBill.Rows.Clear();
                UpdateTotal();
                GenerateBillId();
            }
            catch (Exception ex)
            {
                DBConnection.con.Close();
                MessageBox.Show(ex.Message);
            }
        }

        // ================= INVOICE =================
        private void btnInvoice_Click(object sender, EventArgs e)
        {
            string invoice = "===== INVOICE =====\n";
            invoice += "Bill ID: " + txtBillId.Text + "\n";
            invoice += "Customer: " + cmbCustomer.Text + "\n\n";

            foreach (DataGridViewRow row in dgvBill.Rows)
            {
                if (row.IsNewRow) continue;

                invoice += row.Cells[1].Value + " x " +
                           row.Cells[2].Value + " = " +
                           row.Cells[4].Value + "\n";
            }

            invoice += "\n" + lblTotal.Text;

            MessageBox.Show(invoice);
        }

        // ================= PRINT =================
        private void btnPrint_Click(object sender, EventArgs e)
        {
            printDoc.PrintPage += PrintPage;
            printDoc.Print();
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            int y = 20;

            e.Graphics.DrawString("POS INVOICE", new Font("Arial", 16, FontStyle.Bold), Brushes.Black, 20, y);
            y += 40;

            e.Graphics.DrawString("Bill ID: " + txtBillId.Text, new Font("Arial", 10), Brushes.Black, 20, y);
            y += 20;

            e.Graphics.DrawString("Customer: " + cmbCustomer.Text, new Font("Arial", 10), Brushes.Black, 20, y);
            y += 30;

            foreach (DataGridViewRow row in dgvBill.Rows)
            {
                if (row.IsNewRow) continue;

                string line = row.Cells[1].Value + " x " +
                              row.Cells[2].Value + " = " +
                              row.Cells[4].Value;

                e.Graphics.DrawString(line, new Font("Arial", 10), Brushes.Black, 20, y);
                y += 20;
            }

            y += 20;
            e.Graphics.DrawString(lblTotal.Text, new Font("Arial", 12, FontStyle.Bold), Brushes.Black, 20, y);
        }
    }
}