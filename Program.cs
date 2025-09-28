using ApiFut.Context;
using ApiFut.Profiles; // AutoMapper Profile
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configura o DbContext com SQL Server usando a connection string do appsettings.json
builder.Services.AddDbContext<FutebolContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexaoPadrao")));

// Adiciona suporte a controllers (API)
builder.Services.AddControllers();

// Configura Swagger para documentação da API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API Futebol", Version = "v1" });
});

// Configura política CORS para permitir requisições de qualquer origem
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Registra AutoMapper com o profile customizado
builder.Services.AddAutoMapper(typeof(MappingProfile));

var app = builder.Build();

// Middleware para ambiente de desenvolvimento (Swagger)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Futebol v1");
    });
}

app.UseHttpsRedirection();

// CORS deve estar antes da autorização
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
