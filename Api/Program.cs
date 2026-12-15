var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "API funcionando correctamente");
app.MapGet("/sumar/{a:int}/{b:int}", (int a, int b) => Results.Ok(new { resultado = a + b }));

app.Run();

// Necesario para que WebApplicationFactory acceda a la API en los tests
public partial class Program { }