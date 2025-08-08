using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Configuración de DbContext con SQL Server (Guía 2)
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configuración para ejecutar el seed (Guía 3)
builder.Services.AddScoped(provider =>
{
    var options = provider.GetRequiredService<DbContextOptions<LibraryDbContext>>();
    return new LibraryDbContext(options);
});

// Configuración de MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Ejecutar el seed solo en desarrollo (Guía 3)
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            SeedData.Initialize(services);
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "Error al ejecutar el seed de datos.");
        }
    }
}

// Configuración del pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Rutas personalizadas (Desafío)
app.MapControllerRoute(
    name: "libros",
    pattern: "Libros",
    defaults: new { controller = "Libros", action = "Index" }
);

app.MapControllerRoute(
    name: "prestamos",
    pattern: "Prestamos",
    defaults: new { controller = "Prestamos", action = "Index" }
);

// Ruta por defecto
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();