
var builder = WebApplication.CreateBuilder(args);

// Configuração da documentação OpenAPI.
builder.Services.AddOpenApi();

var app = builder.Build();

// Disponibiliza o documento OpenAPI somente em desenvolvimento.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Redireciona requisições HTTP para HTTPS.
app.UseHttpsRedirection();

app.Run();

public partial class Program { }