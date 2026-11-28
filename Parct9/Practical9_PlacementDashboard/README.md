# Practical 9 - Placement Dashboard (ASP.NET Web Forms, .NET Framework 4.7.2)

1. Open `PlacementDashboard.sln` in Visual Studio 2022 (needs the "ASP.NET and web development" workload), press F5.
2. Database `PlacementDB` (Students, Companies, Placements, view vw_PlacementDetails + sample data matching the PDF
   output: 15 students, 11 placed, 8 companies) is created automatically on first run.
   Default server: `(localdb)\MSSQLLocalDB`. For SQL Server Express edit `PlacementConnection` in Web.config
   (e.g. `Data Source=.\SQLEXPRESS`). Manual script: PlacementDashboard/Database/PlacementDB.sql.

Crystal Reports: a .rpt file cannot be generated outside Visual Studio and needs the SAP Crystal Reports runtime.
`PlacementReport.aspx` is a printable report page (Print / Save as PDF) that works out of the box.
To use a real Crystal Report: install SAP Crystal Reports for Visual Studio, Add > New Item > Crystal Report
(data source: vw_PlacementDetails), add a CrystalReportViewer to a page and point the "View ... Report" link to it.
