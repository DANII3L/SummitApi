using User.Api.Core;

var builder = WebApplication.CreateBuilder(args);

Database._Instance = new MemoryDatabase();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Habilita los controladores
builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
