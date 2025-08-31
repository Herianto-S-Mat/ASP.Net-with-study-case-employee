using EmployeeBackend.Data;
using EmployeeBackend.Endpoints;
using EmployeeBackend.Interfaces;
using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Repositories;
using EmployeeBackend.Services;
using EmployeeBackend.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<DataContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Register repositories
builder.Services.AddScoped<IJabatanRepository, JabatanRepository>();
builder.Services.AddScoped<ICabangRepository, CabangRepository>();
builder.Services.AddScoped<IPegawaiRepository, PegawaiRepository>();

// Register services
builder.Services.AddScoped<IJabatanService, JabatanService>();
builder.Services.AddScoped<ICabangService, CabangService>();
builder.Services.AddScoped<IPegawaiService, PegawaiService>();
builder.Services.AddScoped<IExcelService, ExcelService>();


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ErrorHandlerMiddleware>();

app.UseHttpsRedirection();
app.MapJabatanEndpoints();
app.MapCabangEndpoints();
app.MapPegawaiEndpoints();
app.MapExcelEndpoints();

app.MapFallback(async context =>
{
    context.Response.StatusCode = StatusCodes.Status404NotFound;
    context.Response.ContentType = "application/json";
    await context.Response.WriteAsJsonAsync(new
    {
        message = "Endpoint not found"
    });
});

app.Run();
