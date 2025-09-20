
using Microsoft.EntityFrameworkCore;
using UESAN.Logistica.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddAuthorization();
builder.Services.AddControllers();


var _config = builder.Configuration;
var cnx = _config.GetConnectionString("DefaultConnection");

builder
    .Services
    .AddDbContext<LigisticDbContext>
    (options => options.UseSqlServer(cnx));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
