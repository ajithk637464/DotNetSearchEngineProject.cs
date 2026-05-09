using DotNetSearchEngineProject.cs.Models;
using DotNetSearchEngineProject.cs.Repositories;
using DotNetSearchEngineProject.cs.Services;
using Elastic.Clients.Elasticsearch;
using Elastic.Transport;
using Hangfire;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var settings = new ElasticsearchClientSettings(new Uri("http://localhost:9200"))
    .DefaultIndex("products");


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer("Server=DESKTOP-GKE9C9P\\SQLEXPRESS;Database=LocalDB;Trusted_Connection=True;TrustServerCertificate=True;"));

builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage("Server=DESKTOP-GKE9C9P\\SQLEXPRESS;Database=LocalDB;Trusted_Connection=True;TrustServerCertificate=True;"));

builder.Services.AddHangfireServer();

var client = new ElasticsearchClient(settings);


builder.Services.AddControllers();
builder.Services.AddSingleton(client);
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ElasticService>();
builder.Services.AddScoped<IBackgroundJobService, BackgroundJobService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

    recurringJobManager.AddOrUpdate<IBackgroundJobService>(
        "index-products-job",
        x => x.IndexAllProducts(),
        Cron.Daily
    );
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseHangfireDashboard("/hangfire");
app.MapControllers();

app.Run();
