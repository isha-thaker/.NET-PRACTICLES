using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Dashboard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadSummary();
        }
    }

    // Summary cards using ADO.NET (SqlConnection, SqlCommand, SqlDataReader)
    private void LoadSummary()
    {
        string connStr =
            ConfigurationManager.ConnectionStrings["PlacementConnection"].ConnectionString;

        string sql =
            "SELECT " +
            "(SELECT COUNT(*) FROM Students) AS TotalStudents, " +
            "(SELECT COUNT(DISTINCT StudentID) FROM Placements) AS PlacedStudents, " +
            "(SELECT COUNT(*) FROM Companies) AS TotalCompanies, " +
            "ISNULL((SELECT AVG(Package) FROM Placements), 0) AS AvgPackage, " +
            "ISNULL((SELECT MAX(Package) FROM Placements), 0) AS MaxPackage";

        using (SqlConnection con = new SqlConnection(connStr))
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        int total = Convert.ToInt32(dr["TotalStudents"]);
                        int placed = Convert.ToInt32(dr["PlacedStudents"]);

                        double percent = 0;

                        if (total > 0)
                        {
                            percent = placed * 100.0 / total;
                        }

                        lblTotal.Text = total.ToString();
                        lblPlaced.Text = placed.ToString();
                        lblPercent.Text = percent.ToString("0.0") + "%";
                        lblCompanies.Text = dr["TotalCompanies"].ToString();

                        lblAvg.Text =
                            Convert.ToDecimal(dr["AvgPackage"]).ToString("0.00");

                        lblMax.Text =
                            Convert.ToDecimal(dr["MaxPackage"]).ToString("0.00");
                    }
                }
            }
        }
    }

    // When the department filter changes, go back to page 1 and clear selection
    protected void ddlDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        gvPlacements.PageIndex = 0;
        gvPlacements.SelectedIndex = -1;
    }
}
