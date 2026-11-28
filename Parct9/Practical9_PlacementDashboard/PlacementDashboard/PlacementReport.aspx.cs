using System;

public partial class PlacementReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        lblGenerated.Text = DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt");
    }
}
