using Microsoft.EntityFrameworkCore;
using Mini_API_de_Notas.DALs.CategoriaRepositoryCarpeta;
using Mini_API_de_Notas.DALs.NotaRepositoryCarpeta;
using Mini_API_de_Notas.Models;
using Mini_API_de_Notas.Services.CategoriaServiceCarpeta;
using Mini_API_de_Notas.Services.NotaServiceCarpeta;
using Mini_API_notas.Models;
using Serilog;
using Serilog.Events;
using TuProyecto.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ==========================
// 1. Configurar SERILOG desde appsettings.json
// ==========================
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

// ==========================
// 2. Configurar EF Core + SQL Server
// ==========================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ==========================
// 3. Servicios base de la API
// ==========================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();

builder.Services.AddScoped<INotaService, NotaService>();
builder.Services.AddScoped<INotaRepository, NotaRepository>();

var app = builder.Build();

app.UseMiddleware<ManejadorErroresMiddleware>();

// ==========================
// 4. PIPELINE
// ==========================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// ==========================
// 5. INICIAR APP
// ==========================
app.Run();
