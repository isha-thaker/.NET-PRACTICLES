using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Practical_8.Data
{
    /// <summary>
    /// Creates the InventoryDB database and the Products table on first run,
    /// so the project works without running any SQL script manually.
    /// (The same script is also available in Database/InventoryDB.sql for SSMS.)
    /// </summary>
    public static class DbInitializer
    {
        public static void EnsureCreated()
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;
                var builder = new SqlConnectionStringBuilder(connStr);
                string dbName = builder.InitialCatalog;

                // 1) create the database (connect to master)
                builder.InitialCatalog = "master";
                using (var con = new SqlConnection(builder.ConnectionString))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("IF DB_ID(@n) IS NULL EXEC('CREATE DATABASE [' + @n + ']')", con))
                    {
                        cmd.Parameters.AddWithValue("@n", dbName);
                        cmd.ExecuteNonQuery();
                    }
                }

                // 2) create the table
                using (var con = new SqlConnection(connStr))
                {
                    con.Open();
                    string sql = @"
IF OBJECT_ID('dbo.Products', 'U') IS NULL
CREATE TABLE dbo.Products
(
    ProductId   INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100)  NOT NULL,
    Quantity    INT            NOT NULL DEFAULT 0,
    Price       DECIMAL(18,2)  NOT NULL DEFAULT 0
);";
                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Do not crash the app; the real error will show on the first page that uses the DB.
                System.Diagnostics.Trace.TraceError("DB initialisation failed: " + ex);
            }
        }
    }
}
