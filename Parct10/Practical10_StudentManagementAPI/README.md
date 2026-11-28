# Practical 10 - Student Management REST API (ASP.NET Core)

1. Open `StudentManagement.sln` in Visual Studio (2022 17.14+/2026 for .NET 10) and press F5.
   Only have the .NET 9 SDK? In StudentManagement.csproj change `net10.0` -> `net9.0` and the two `10.0.*` package versions -> `9.0.*`.
2. Database `StudentManagementDB` and table `Students` are created automatically on first run (EnsureCreated).
   Connection string: appsettings.json -> `(localdb)\MSSQLLocalDB`. For SQL Express use `.\SQLEXPRESS`.
3. Test with `StudentManagement.http` (host https://localhost:7130) - Create / Get / Update / Delete.
