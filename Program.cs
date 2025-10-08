using Microsoft.EntityFrameworkCore;
using LinqLaboratory.Data;
using LinqLaboratory.Repositories;
using LinqLaboratory.Services;

var builder = WebApplication.CreateBuilder(args);

// Configurar MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Registrar Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Registrar Services
builder.Services.AddScoped<ILinqExercisesService, LinqExercisesService>();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "LINQ Laboratory API", 
        Version = "v1",
        Description = "API para ejercicios de LINQ con ASP.NET Core 9"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "LINQ Laboratory API v1");
        c.RoutePrefix = string.Empty; // Swagger en la raíz
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();