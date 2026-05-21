using System;
using System.Data;
using System.Windows.Forms;

namespace FirstBillingSoftware
{
    public partial class CustomerForm : Form
    {
        int selectedRowIndex = -1;

        public CustomerForm()
        {
            InitializeComponent();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // LOAD SAMPLE DATA TABLE
        void LoadData()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("CustomerName");
            dt.Columns.Add("Phone");
            dt.Columns.Add("Address");

            dgvCustomers.DataSource = dt;
        }

        // ADD
        private void btnAdd_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dgvCustomers.DataSource;

            dt.Rows.Add(
                txtCustomerName.Text,
                txtPhone.Text,
                txtAddress.Text
            );

            ClearFields();
        }

        // UPDATE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex >= 0)
            {
                dgvCustomers.Rows[selectedRowIndex].Cells[0].Value = txtCustomerName.Text;
                dgvCustomers.Rows[selectedRowIndex].Cells[1].Value = txtPhone.Text;
                dgvCustomers.Rows[selectedRowIndex].Cells[2].Value = txtAddress.Text;

                ClearFields();
            }
            else
            {
                MessageBox.Show("Select a row first");
            }
        }

        // DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex >= 0)
            {
                dgvCustomers.Rows.RemoveAt(selectedRowIndex);
                ClearFields();
            }
        }

        // CLEAR
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // SELECT ROW
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedRowIndex = e.RowIndex;

                txtCustomerName.Text = dgvCustomers.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtPhone.Text = dgvCustomers.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtAddress.Text = dgvCustomers.Rows[e.RowIndex].Cells[2].Value.ToString();
            }
        }

        // CLEAR METHOD
        void ClearFields()
        {
            txtCustomerName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            selectedRowIndex = -1;
        }

        // SAFE EMPTY METHODS (REMOVE DESIGNER ERRORS)
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}