using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient(); 
var app = builder.Build();

app.MapPost("/api/pedidos/crear", async (IHttpClientFactory clientFactory, [FromBody] string plato) => 
{

    var client = clientFactory.CreateClient();
    var response = await client.PostAsync($"http://localhost:5001/api/cocina/preparar?plato={plato}", null);

    if(response.IsSuccessStatusCode) return Results.Ok("Pedido cobrado y enviado a cocina.");
    return Results.Problem("Fallo al comunicar con cocina.");
});

app.Run();