# Practical 7 - Feedback Management (ASP.NET MVC 5, .NET Framework 4.7.2)

1. Open `FeedbackManagement.sln` in Visual Studio 2022 (needs the "ASP.NET and web development" workload).
2. Build -> NuGet packages (MVC 5.2.9 etc.) restore automatically. Internet needed the first time.
3. Press F5. Home page opens; use Student / Teacher feedback forms.

Change vs. the PDF: the Teacher form posts only 4 fields, but the shared `Feedback` model marks 9 fields [Required],
so the form could never validate. `HomeController.Teacher (POST)` now removes the unused fields from ModelState.
