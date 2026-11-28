# Practical 8 - Inventory Management (ASP.NET MVC 5 + ADO.NET CRUD)

1. Open `Practical_8.sln` in Visual Studio 2022, press F5 (NuGet restores automatically).
2. The database `InventoryDB` and table `Products` are created automatically on first run.
   Default server: `(localdb)\MSSQLLocalDB` (installed with Visual Studio).
   Using SQL Server Express instead? Edit the connection string `InventoryDB` in Web.config
   (e.g. `Data Source=.\SQLEXPRESS`). Manual script: Practical_8/Database/InventoryDB.sql.

Note: views are in `Views/Product/` (the PDF says Views/Products, but the controller is ProductController).
