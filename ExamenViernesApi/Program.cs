using ExamenViernesApi.Helpers;
using Microsoft.Extensions.FileProviders;
using Scalar.AspNetCore;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// === ADD CORS PARA PERMITIR PETICIONES DESDE ANGULAR ===
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// REGISTRO DE TU HELPER
builder.Services.AddTransient<HelperFotoTransform>();

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// === USE CORS (Debe ir antes de MapControllers y UseAuthorization) ===
app.UseCors("AllowAngular");

// Configure the HTTP request pipeline.

app.MapOpenApi();

app.MapScalarApiReference();

// Modificamos el endpoint raíz "/" para que devuelva el JSON que espera Angular
// en lugar de redirigir a Scalar.
app.MapGet("/", (HttpRequest request) =>
{
    string baseUrl = $"{request.Scheme}://{request.Host}/";
    return Results.Ok(new { api = baseUrl });
});

app.UseHttpsRedirection();

// Asegurarnos de que el directorio existe antes de mapearlo, 
// o bien hacerlo directamente como en tu referencia si la carpeta ya existe físicamente.
string pathImagenes = Path.Combine(builder.Environment.ContentRootPath, "Imagenes");
if (!Directory.Exists(pathImagenes))
{
    Directory.CreateDirectory(pathImagenes);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(pathImagenes),
    RequestPath = "/Imagenes"
});

app.UseAuthorization();

app.MapControllers();

app.Run();
