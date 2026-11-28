<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlacementReport.aspx.cs" Inherits="PlacementReport" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Placement Report</title>
    <style type="text/css">
        body { font-family: Arial, sans-serif; background: #f4f6f8; margin: 0; padding: 20px; }
        .report { max-width: 1000px; margin: auto; background: #fff; padding: 25px 30px; border-radius: 6px; box-shadow: 0 1px 4px rgba(0,0,0,.2); }
        h2 { text-align: center; color: #2c3e50; margin: 0; }
        .sub { text-align: center; color: #666; margin: 4px 0 20px; font-size: 13px; }
        .grid { width: 100%; border-collapse: collapse; font-size: 13px; }
        .grid th { background: #2c3e50; color: #fff; padding: 8px; text-align: left; }
        .grid td { padding: 7px 8px; border-bottom: 1px solid #ddd; }
        .actions { text-align: center; margin-top: 20px; }
        .btn { display: inline-block; background: #2980b9; color: #fff; padding: 8px 16px; border-radius: 4px; text-decoration: none; border: 0; cursor: pointer; font-size: 14px; }
        @media print { .actions { display: none; } body { background: #fff; padding: 0; } .report { box-shadow: none; } }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <div class="report">
        <h2>Placement Report</h2>
        <div class="sub">Generated on <asp:Label ID="lblGenerated" runat="server"></asp:Label></div>

        <asp:GridView ID="gvReport" runat="server" DataSourceID="sdsReport"
            AutoGenerateColumns="False" CssClass="grid" GridLines="None"
            EmptyDataText="No placement records found.">
            <Columns>
                <asp:BoundField DataField="StudentName" HeaderText="Student" />
                <asp:BoundField DataField="Department" HeaderText="Department" />
                <asp:BoundField DataField="CGPA" HeaderText="CGPA" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="CompanyName" HeaderText="Company" />
                <asp:BoundField DataField="Sector" HeaderText="Sector" />
                <asp:BoundField DataField="Location" HeaderText="Location" />
                <asp:BoundField DataField="Package" HeaderText="Package (LPA)" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="PlacementDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
            </Columns>
        </asp:GridView>

        <asp:SqlDataSource ID="sdsReport" runat="server"
            ConnectionString="<%$ ConnectionStrings:PlacementConnection %>"
            SelectCommand="SELECT StudentName, Department, CGPA, CompanyName, Sector, Location, Package, PlacementDate FROM vw_PlacementDetails ORDER BY Department, StudentName">
        </asp:SqlDataSource>

        <div class="actions">
            <a class="btn" href="Dashboard.aspx">Back to Dashboard</a>
            <button type="button" class="btn" onclick="window.print();">Print / Save as PDF</button>
        </div>
    </div>
</form>
</body>
</html>
