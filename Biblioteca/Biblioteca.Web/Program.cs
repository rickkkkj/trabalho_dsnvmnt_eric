using Biblioteca.Application.Interfaces;
using Biblioteca.Application.Services;
using Biblioteca.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Camada de infraestrutura (DbContext + repositórios)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");
builder.Services.AddInfrastructure(connectionString);

// Camada de aplicação (serviços com regras de negócio)
builder.Services.AddScoped<IAutorService, AutorService>();
builder.Services.AddScoped<ILivroService, LivroService>();

builder.Services.AddControllersWithViews();

// Swagger para testar a API REST
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
