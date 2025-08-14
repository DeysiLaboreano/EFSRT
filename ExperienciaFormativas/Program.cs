
using ExperienciaFormativas.Aplicacion.Extenciones;
using ExperienciaFormativas.Aplicacion.Servicios;
using ExperienciaFormativas.Dominio.Entidades;
using ExperienciaFormativas.Dominio.Interfaces;
using ExperienciaFormativas.Infraestructura.Data;
using ExperienciaFormativas.Infraestructura.Repositorios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registrar servicios
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<DbContexto>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddApplicationMappings();
builder.Services.AddScoped<IDocenteAppServicio, DocenteAppServicio>();
builder.Services.AddScoped<IRepositorio<Docente>, Repositorio<Docente>>();

builder.Services.AddApplicationMappings();
builder.Services.AddScoped<IEstudianteAppServicio, EstudianteAppServicio>();
builder.Services.AddScoped<IRepositorio<Estudiante>, Repositorio<Estudiante>>();

builder.Services.AddApplicationMappings();
builder.Services.AddScoped<IEmpresaAppServicio, EmpresaAppServicio>();
builder.Services.AddScoped<IRepositorio<Empresa>, Repositorio<Empresa>>();

builder.Services.AddApplicationMappings();
builder.Services.AddScoped<IEFSRTAppServicio, EFSRTAppServicio>();
builder.Services.AddScoped<IRepositorio<EFSRT>, Repositorio<EFSRT>>();

var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// ❌ No usar autorización si no hay autenticación
// app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
