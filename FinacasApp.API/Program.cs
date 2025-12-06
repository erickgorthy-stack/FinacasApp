using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

//Configuração para formatar os Endpoints em caixa baixa
builder.Services.AddRouting(map => map.LowercaseUrls = true);

//Configurações do Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//Habilitar a biblioteca do Swagger
app.UseSwagger();
app.UseSwaggerUI();

//Habilitando a biblioteca Scalar
app.MapScalarApiReference(s => s.WithTheme(ScalarTheme.BluePlanet));

app.UseAuthorization();

app.MapControllers();

app.Run();
