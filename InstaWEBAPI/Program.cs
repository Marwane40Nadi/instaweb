using InstaWEBAPI.Data;
using InstaWEBAPI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<MydbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Mycn")));
//définit comment les nombres sont lus et écrits lors de la sérialisation et de la désérialisation JSON
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;

});
builder.Services.AddScoped<IProduitService,ProduitService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                        // génère le JSON
    app.UseSwaggerUI(options =>              // affiche l'interface
    {
        options.SwaggerEndpoint(            // document à afficher
            "/openapi/v1.json",             // son adresse
            "Mon API Insta V1");            // son libellé dans la liste
    });
}
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
