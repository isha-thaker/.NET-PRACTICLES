using System;
using System.Configuration;
using System.Data.SqlClient;

/// <summary>
/// Creates PlacementDB (tables, view and sample data) on first run so the project
/// works without running any SQL script manually. The same script is also
/// available in Database/PlacementDB.sql for SSMS.
/// </summary>
public static class DbInitializer
{
    private static readonly string[] Batches = new string[]
    {
@"IF OBJECT_ID('dbo.Students','U') IS NULL
CREATE TABLE dbo.Students
(
    StudentID   INT IDENTITY(1,1) PRIMARY KEY,
    StudentName NVARCHAR(100) NOT NULL,
    Department  NVARCHAR(100) NOT NULL,
    CGPA        DECIMAL(4,2)  NOT NULL,
    Email       NVARCHAR(150) NULL
);",
@"IF OBJECT_ID('dbo.Companies','U') IS NULL
CREATE TABLE dbo.Companies
(
    CompanyID   INT IDENTITY(1,1) PRIMARY KEY,
    CompanyName NVARCHAR(100) NOT NULL,
    Sector      NVARCHAR(100) NULL,
    Location    NVARCHAR(100) NULL
);",
@"IF OBJECT_ID('dbo.Placements','U') IS NULL
CREATE TABLE dbo.Placements
(
    PlacementID   INT IDENTITY(1,1) PRIMARY KEY,
    StudentID     INT NOT NULL REFERENCES dbo.Students(StudentID),
    CompanyID     INT NOT NULL REFERENCES dbo.Companies(CompanyID),
    Package       DECIMAL(5,2) NOT NULL,
    PlacementDate DATE NOT NULL
);",
@"IF OBJECT_ID('dbo.vw_PlacementDetails','V') IS NOT NULL DROP VIEW dbo.vw_PlacementDetails;",
@"CREATE VIEW dbo.vw_PlacementDetails AS
SELECT p.PlacementID, s.StudentID, s.StudentName, s.Department, s.CGPA, s.Email,
       c.CompanyID, c.CompanyName, c.Sector, c.Location, p.Package, p.PlacementDate
FROM dbo.Placements p
JOIN dbo.Students  s ON s.StudentID = p.StudentID
JOIN dbo.Companies c ON c.CompanyID = p.CompanyID;",
@"IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (StudentName, Department, CGPA, Email) VALUES
    ('Aarav Patel',   'Computer Science',       9.10, 'aarav@college.edu'),
    ('Diya Shah',     'Computer Science',       8.80, 'diya@college.edu'),
    ('Rohan Mehta',   'Computer Science',       7.60, 'rohan@college.edu'),
    ('Kabir Singh',   'Computer Science',       8.10, 'kabir@college.edu'),
    ('Neha Joshi',    'Information Technology', 8.50, 'neha@college.edu'),
    ('Priya Nair',    'Information Technology', 9.00, 'priya@college.edu'),
    ('Sneha Iyer',    'Information Technology', 8.20, 'sneha@college.edu'),
    ('Ishaan Verma',  'Information Technology', 6.90, 'ishaan@college.edu'),
    ('Vikram Rao',    'Electronics',            7.80, 'vikram@college.edu'),
    ('Ananya Das',    'Electronics',            8.40, 'ananya@college.edu'),
    ('Tanvi Desai',   'Electronics',            7.20, 'tanvi@college.edu'),
    ('Rahul Kumar',   'Electronics',            6.80, 'rahul@college.edu'),
    ('Arjun Reddy',   'Mechanical',             7.90, 'arjun@college.edu'),
    ('Karan Malhotra','Mechanical',             7.50, 'karan@college.edu'),
    ('Suresh Patil',  'Mechanical',             6.70, 'suresh@college.edu');
END",
@"IF NOT EXISTS (SELECT 1 FROM dbo.Companies)
BEGIN
    INSERT INTO dbo.Companies (CompanyName, Sector, Location) VALUES
    ('Amazon',      'E-Commerce / Cloud', 'Hyderabad'),
    ('Accenture',   'Consulting',         'Pune'),
    ('TCS',         'IT Services',        'Mumbai'),
    ('Infosys',     'IT Services',        'Bengaluru'),
    ('Wipro',       'IT Services',        'Chennai'),
    ('Capgemini',   'Consulting',         'Mumbai'),
    ('L&T',         'Engineering',        'Mumbai'),
    ('Tata Motors', 'Automobile',         'Pune');
END",
@"IF NOT EXISTS (SELECT 1 FROM dbo.Placements)
BEGIN
    INSERT INTO dbo.Placements (StudentID, CompanyID, Package, PlacementDate)
    SELECT s.StudentID, c.CompanyID, v.Package, v.PlacementDate
    FROM (VALUES
        ('Aarav Patel',    'Amazon',      18.00, '2026-08-12'),
        ('Diya Shah',      'Accenture',   11.50, '2026-08-14'),
        ('Rohan Mehta',    'TCS',          3.60, '2026-08-20'),
        ('Neha Joshi',     'Infosys',      4.00, '2026-08-21'),
        ('Priya Nair',     'Accenture',   11.00, '2026-08-25'),
        ('Kabir Singh',    'Wipro',        3.50, '2026-08-26'),
        ('Sneha Iyer',     'Capgemini',    4.50, '2026-08-27'),
        ('Vikram Rao',     'TCS',          3.60, '2026-08-28'),
        ('Ananya Das',     'Wipro',        3.50, '2026-08-29'),
        ('Arjun Reddy',    'L&T',          6.00, '2026-09-01'),
        ('Karan Malhotra', 'Tata Motors',  5.50, '2026-09-02')
    ) AS v(StudentName, CompanyName, Package, PlacementDate)
    JOIN dbo.Students  s ON s.StudentName = v.StudentName
    JOIN dbo.Companies c ON c.CompanyName = v.CompanyName
    ORDER BY v.PlacementDate;
END"
    };

    public static void EnsureCreated()
    {
        try
        {
            string connStr = ConfigurationManager.ConnectionStrings["PlacementConnection"].ConnectionString;
            var builder = new SqlConnectionStringBuilder(connStr);
            string dbName = builder.InitialCatalog;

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

            using (var con = new SqlConnection(connStr))
            {
                con.Open();
                foreach (string batch in Batches)
                {
                    using (var cmd = new SqlCommand(batch, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("DB initialisation failed: " + ex);
        }
    }
}
