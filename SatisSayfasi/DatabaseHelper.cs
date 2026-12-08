using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Configuration;
using System.Data.SqlClient;

using System.Data;

namespace SatisSayfasi
{
    public class DatabaseHelper
    {
        public static bool TestConnection(out string message)
        {
            try
            {
                // App.config dosyasından bağlantı bilgisini alıyoruz.
                string connectionString =
                    ConfigurationManager.ConnectionStrings[
                        "Lesson30SalesDBConnection"
                    ].ConnectionString;

                // SQL Server bağlantısını oluşturuyoruz.
                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    // Veritabanı bağlantısını açıyoruz.
                    connection.Open();
                }

                message = "SQL Server bağlantısı başarılı!";
                return true;
            }
            catch (Exception ex)
            {
                message = "Bağlantı hatası: " + ex.Message;
                return false;
            }
        }

        public static DataTable GetDataTable(string query)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings[
                    "Lesson30SalesDBConnection"
                ].ConnectionString;

            DataTable dataTable = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }

            return dataTable;
        }
        public static int CreateOrder(
    int customerID,
    int productID,
    int quantity)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings[
                    "Lesson30SalesDBConnection"
                ].ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand("dbo.sp_CreateOrder", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(
                        "@CustomerID", SqlDbType.Int
                    ).Value = customerID;

                    command.Parameters.Add(
                        "@ProductID", SqlDbType.Int
                    ).Value = productID;

                    command.Parameters.Add(
                        "@Quantity", SqlDbType.Int
                    ).Value = quantity;

                    SqlParameter outputParameter =
                        command.Parameters.Add(
                            "@OrderID", SqlDbType.Int
                        );

                    outputParameter.Direction =
                        ParameterDirection.Output;

                    connection.Open();

                    command.ExecuteNonQuery();

                    if (outputParameter.Value == DBNull.Value)
                        return 0;

                    return Convert.ToInt32(outputParameter.Value);
                }
            }
        }


        public static DataTable GetSalesHistory()
        {
            string query = @"
        SELECT
            o.OrderID,
            c.CustomerName,
            p.ProductName,
            od.Quantity,
            od.UnitPrice,
            o.TotalAmount,
            o.OrderDate
        FROM dbo.Orders o
        INNER JOIN dbo.Customers c
            ON o.CustomerID = c.CustomerID
        INNER JOIN dbo.OrderDetails od
            ON o.OrderID = od.OrderID
        INNER JOIN dbo.Products p
            ON od.ProductID = p.ProductID
        ORDER BY o.OrderDate DESC;
    ";

            return GetDataTable(query);
        }

        public static DataTable GetSalesHistory(
            DateTime startDate,
            DateTime endDate)
        {
            string query = @"
        SELECT
            o.OrderID,
            c.CustomerName,
            p.ProductName,
            od.Quantity,
            od.UnitPrice,
            o.TotalAmount,
            o.OrderDate
        FROM dbo.Orders o
        INNER JOIN dbo.Customers c
            ON o.CustomerID = c.CustomerID
        INNER JOIN dbo.OrderDetails od
            ON o.OrderID = od.OrderID
        INNER JOIN dbo.Products p
            ON od.ProductID = p.ProductID
        WHERE o.OrderDate >= @StartDate
          AND o.OrderDate < @EndDate
        ORDER BY o.OrderDate DESC;
    ";

            string cs =
                System.Configuration.ConfigurationManager
                .ConnectionStrings["Lesson30SalesDBConnection"]
                .ConnectionString;

            DataTable table = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value =
                    startDate.Date;

                cmd.Parameters.Add("@EndDate", SqlDbType.DateTime).Value =
                    endDate.Date.AddDays(1);

                adapter.Fill(table);
            }

            return table;
        }




    }
}
