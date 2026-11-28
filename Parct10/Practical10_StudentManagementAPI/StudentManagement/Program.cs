using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Middleware;
using StudentManagement.Services;

var builder = WebApplication.CreateBuilder(args);

// Register services (Dependency Injection)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Create the database + Students table automatically on first run.
// (If you prefer EF migrations: remove this block and run
//  dotnet ef migrations add InitialCreate / dotnet ef database update)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Middleware pipeline: ORDER MATTERS
app.UseMiddleware<ExceptionHandlingMiddleware>();   // first, so it catches errors from everything after it
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
