using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var dbPedidos = new List<string> { "Sushi" };

app.MapGet("/api/pedidos", () => 
{
    return Results.Ok(dbPedidos);
});

app.MapPost("/api/pedidos", ([FromBody] string nuevoPedido) => 
{
    dbPedidos.Add(nuevoPedido);
    return Results.Created("/api/pedidos", nuevoPedido);
});

app.Run();