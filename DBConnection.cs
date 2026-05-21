using Microsoft.Data.SqlClient;

namespace FirstBillingSoftware
{
    public class DBConnection
    {
        public static SqlConnection con = new SqlConnection(
            @"Server=.\SQLEXPRESS;Database=BillingDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}