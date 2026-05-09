using DotNetSearchEngineProject.cs.Models;
using DotNetSearchEngineProject.cs.Repositories;
using DotNetSearchEngineProject.cs.Services;
using Elastic.Clients.Elasticsearch;
using Elastic.Transport;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var settings = new ElasticsearchClientSettings(new Uri("https://localhost:9200"))
    .Authentication(new BasicAuthentication("ajithuk112233@gmail.com", "6374642560aA@."))
    .ServerCertificateValidationCallback(CertificateValidations.AllowAll);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer("Server=DESKTOP-GKE9C9P\\SQLEXPRESS;Database=LocalDB;Trusted_Connection=True;TrustServerCertificate=True;"));

var client = new ElasticsearchClient(settings);


builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton(client);
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
