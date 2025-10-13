using ApiFut.Context;
using ApiFut.Profiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// -------------------------
// Configuração do DbContext (Azure SQL)
// -------------------------
builder.Services.AddDbContext<FutebolContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexaoPadrao")));

// -------------------------
// Configuração dos Controllers
// -------------------------
builder.Services.AddControllers();

// -------------------------
// Swagger (produção e desenvolvimento)
// -------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API Futebol", Version = "v1" });
});

// -------------------------
// CORS (liberado para qualquer front-end)
// -------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// -------------------------
// AutoMapper
// -------------------------
builder.Services.AddAutoMapper(typeof(MappingProfile));

var app = builder.Build();

// -------------------------
// Middleware
// -------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Futebol v1");
    });
}
else
{
    // Swagger também disponível em produção
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Futebol v1");
    });
}

// -------------------------
// Front-end (wwwroot)
// -------------------------
// Serve o index.html e demais arquivos estáticos do wwwroot
app.UseDefaultFiles();    // Procura automaticamente index.html
app.UseStaticFiles();     // Permite servir CSS, JS, imagens etc.

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();

// -------------------------
// Fallback para SPA (Single Page Application)
// Se o usuário acessar uma rota que não é API, abre o index.html
// Ex: acessar /inicio, /home, etc.
app.MapFallbackToFile("inicio.html");

// -------------------------
// Endpoint raiz de teste simples
// -------------------------
app.MapGet("/status", () => "✅ API Futebol está online e servindo o front-end!");

// -------------------------
// Rodar a aplicação
// -------------------------
app.Run();
