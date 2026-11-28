<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Dashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Placement Dashboard</title>
    <style type="text/css">
        body { font-family: Arial, sans-serif; background: #f4f6f8; margin: 0; padding: 20px; }
        .container { max-width: 1000px; margin: auto; }
        h2 { text-align: center; color: #2c3e50; margin-top: 0; }
        h3 { color: #2c3e50; border-bottom: 2px solid #2980b9; padding-bottom: 4px; }
        .panel { background: #fff; padding: 15px 20px; border-radius: 6px; box-shadow: 0 1px 4px rgba(0,0,0,.2); margin-bottom: 20px; }
        .cards { display: flex; gap: 12px; flex-wrap: wrap; margin-bottom: 20px; }
        .card { flex: 1; min-width: 140px; background: #2c3e50; color: #fff; padding: 14px; border-radius: 6px; text-align: center; }
        .card .num { font-size: 26px; font-weight: bold; display: block; margin-top: 4px; }
        .card.green { background: #27ae60; }
        .card.blue { background: #2980b9; }
        .card.purple { background: #8e44ad; }
        .card.orange { background: #e67e22; }
        .grid { width: 100%; border-collapse: collapse; }
        .grid th { background: #2c3e50; color: #fff; padding: 8px; text-align: left; }
        .grid th a { color: #fff; text-decoration: none; }
        .grid td { padding: 7px 8px; border-bottom: 1px solid #ddd; }
        .grid tr:hover td { background: #eef3f7; }
        .bar { height: 14px; background: #2980b9; border-radius: 3px; }
        .dept { background: #eef3f7; border-left: 4px solid #2980b9; padding: 10px 14px; border-radius: 4px; margin: 4px; min-width: 190px; }
        .report-link { display: inline-block; background: #c0392b; color: #fff; padding: 8px 16px; border-radius: 4px; text-decoration: none; }
    </style>
</head>
<body>
<form id="form1" runat="server">
<div class="container">
    <h2>Placement Dashboard</h2>

    <!-- Summary cards (filled from code-behind using ADO.NET) -->
    <div class="cards">
        <div class="card"><span>Total Students</span><asp:Label ID="lblTotal" runat="server" CssClass="num"></asp:Label></div>
        <div class="card green"><span>Students Placed</span><asp:Label ID="lblPlaced" runat="server" CssClass="num"></asp:Label></div>
        <div class="card blue"><span>Placement %</span><asp:Label ID="lblPercent" runat="server" CssClass="num"></asp:Label></div>
        <div class="card purple"><span>Companies</span><asp:Label ID="lblCompanies" runat="server" CssClass="num"></asp:Label></div>
        <div class="card orange"><span>Avg Package (LPA)</span><asp:Label ID="lblAvg" runat="server" CssClass="num"></asp:Label></div>
        <div class="card"><span>Highest (LPA)</span><asp:Label ID="lblMax" runat="server" CssClass="num"></asp:Label></div>
    </div>

    <!-- DataList: department-wise summary -->
    <div class="panel">
        <h3>Department-wise Placements</h3>
        <asp:DataList ID="dlDept" runat="server" DataSourceID="sdsDeptStats"
            RepeatDirection="Horizontal" RepeatColumns="4">
            <ItemTemplate>
                <div class="dept">
                    <b><%# Eval("Department") %></b><br />
                    Placed: <%# Eval("Placed") %> / <%# Eval("Total") %>
                </div>
            </ItemTemplate>
        </asp:DataList>

        <asp:SqlDataSource ID="sdsDeptStats" runat="server"
            ConnectionString="<%$ ConnectionStrings:PlacementConnection %>"
            SelectCommand="SELECT s.Department, COUNT(DISTINCT s.StudentID) AS Total, COUNT(DISTINCT p.StudentID) AS Placed FROM Students s LEFT JOIN Placements p ON s.StudentID = p.StudentID GROUP BY s.Department ORDER BY s.Department">
        </asp:SqlDataSource>
    </div>

    <!-- DropDownList + GridView (filter, sort, page, select) -->
    <div class="panel">
        <h3>Placement Records</h3>
        Filter by department:
        <asp:DropDownList ID="ddlDept" runat="server"
            DataSourceID="sdsDept"
            DataTextField="Department"
            DataValueField="Department"
            AppendDataBoundItems="true"
            AutoPostBack="true"
            OnSelectedIndexChanged="ddlDept_SelectedIndexChanged">
            <asp:ListItem Text="All Departments" Value="All"></asp:ListItem>
        </asp:DropDownList>

        <asp:SqlDataSource ID="sdsDept" runat="server"
            ConnectionString="<%$ ConnectionStrings:PlacementConnection %>"
            SelectCommand="SELECT DISTINCT Department FROM Students ORDER BY Department">
        </asp:SqlDataSource>

        <br /><br />

        <asp:GridView ID="gvPlacements" runat="server"
            DataSourceID="sdsPlacements"
            DataKeyNames="PlacementID"
            AutoGenerateColumns="False"
            AllowPaging="True"
            PageSize="5"
            AllowSorting="True"
            CssClass="grid"
            GridLines="None"
            EmptyDataText="No placements found.">
            <SelectedRowStyle BackColor="#fff3cd" />
            <Columns>
                <asp:CommandField ShowSelectButton="True" SelectText="Details" />
                <asp:BoundField DataField="StudentName" HeaderText="Student" SortExpression="StudentName" />
                <asp:BoundField DataField="Department" HeaderText="Department" SortExpression="Department" />
                <asp:BoundField DataField="CompanyName" HeaderText="Company" SortExpression="CompanyName" />
                <asp:BoundField DataField="Package" HeaderText="Package (LPA)" SortExpression="Package" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="PlacementDate" HeaderText="Date" SortExpression="PlacementDate" DataFormatString="{0:dd-MMM-yyyy}" />
            </Columns>
        </asp:GridView>

        <asp:SqlDataSource ID="sdsPlacements" runat="server"
            ConnectionString="<%$ ConnectionStrings:PlacementConnection %>"
            SelectCommand="SELECT PlacementID, StudentName, Department, CompanyName, Package, PlacementDate FROM vw_PlacementDetails WHERE (@Dept = 'All' OR Department = @Dept) ORDER BY PlacementID">
            <SelectParameters>
                <asp:ControlParameter ControlID="ddlDept" Name="Dept"
                    PropertyName="SelectedValue" Type="String" DefaultValue="All" />
            </SelectParameters>
        </asp:SqlDataSource>
    </div>

    <!-- DetailsView: master-detail for the row selected in the GridView -->
    <div class="panel">
        <h3>Selected Student Details</h3>
        <asp:DetailsView ID="dvStudent" runat="server"
            DataSourceID="sdsDetail"
            AutoGenerateRows="False"
            CssClass="grid"
            GridLines="None"
            EmptyDataText="Click 'Details' on a row in the grid above to see full details.">
            <Fields>
                <asp:BoundField DataField="StudentName" HeaderText="Student Name" />
                <asp:BoundField DataField="Department" HeaderText="Department" />
                <asp:BoundField DataField="CGPA" HeaderText="CGPA" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="CompanyName" HeaderText="Company" />
                <asp:BoundField DataField="Sector" HeaderText="Sector" />
                <asp:BoundField DataField="Location" HeaderText="Location" />
                <asp:BoundField DataField="Package" HeaderText="Package (LPA)" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="PlacementDate" HeaderText="Placement Date" DataFormatString="{0:dd-MMM-yyyy}" />
            </Fields>
        </asp:DetailsView>

        <asp:SqlDataSource ID="sdsDetail" runat="server"
            CancelSelectOnNullParameter="False"
            ConnectionString="<%$ ConnectionStrings:PlacementConnection %>"
            SelectCommand="SELECT * FROM vw_PlacementDetails WHERE PlacementID = @PID">
            <SelectParameters>
                <asp:ControlParameter ControlID="gvPlacements" Name="PID"
                    PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
    </div>

    <!-- Repeater: company-wise hiring -->
    <div class="panel">
        <h3>Company-wise Hiring</h3>
        <asp:Repeater ID="rptCompany" runat="server" DataSourceID="sdsCompany">
            <HeaderTemplate>
                <table class="grid">
                    <tr><th>Company</th><th>Students Hired</th><th>Avg Package (LPA)</th><th>Chart</th></tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("CompanyName") %></td>
                    <td><%# Eval("Hired") %></td>
                    <td><%# Eval("AvgPkg", "{0:N2}") %></td>
                    <td><div class="bar" style="width:<%# Convert.ToInt32(Eval("Hired")) * 40 %>px"></div></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></table></FooterTemplate>
        </asp:Repeater>

        <asp:SqlDataSource ID="sdsCompany" runat="server"
            ConnectionString="<%$ ConnectionStrings:PlacementConnection %>"
            SelectCommand="SELECT c.CompanyName, COUNT(p.PlacementID) AS Hired, ISNULL(AVG(p.Package), 0) AS AvgPkg FROM Companies c LEFT JOIN Placements p ON c.CompanyID = p.CompanyID GROUP BY c.CompanyName ORDER BY Hired DESC, c.CompanyName">
        </asp:SqlDataSource>
    </div>

    <p style="text-align:center;">
        <a class="report-link" href="PlacementReport.aspx">View Placement Report</a>
    </p>
</div>
</form>
</body>
</html>
