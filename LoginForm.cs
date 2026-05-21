using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FirstBillingSoftware
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (user == "" || pass == "")
            {
                MessageBox.Show("Enter username and password");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(
                    @"Server=.\SQLEXPRESS;Database=BillingDB;Trusted_Connection=True;"))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p", con);

                    cmd.Parameters.AddWithValue("@u", user);
                    cmd.Parameters.AddWithValue("@p", pass);

                    int count = (int)cmd.ExecuteScalar();

                    if (count == 1)
                    {
                        MessageBox.Show("LOGIN SUCCESS");

                        this.Hide();

                        Dashboard dash = new Dashboard();
                        dash.FormClosed += (s, args) => this.Close();
                        dash.Show();
                    }
                    else
                    {
                        MessageBox.Show("INVALID USERNAME OR PASSWORD");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }
    }
}