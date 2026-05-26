using Hangfire;
using Hangfire.MemoryStorage;
using KpisUpdateApi.Dto;
using KpisUpdateApi.Service;


var builder = WebApplication.CreateBuilder(args);




// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins(
            "http://192.168.1.1:8084" // GDIKPI
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

builder.Services.AddScoped<KpiService>();
builder.Services.AddHttpClient<KpiService>();
builder.Services.AddSwaggerGen();

builder.Services.AddHangfire(config =>
{
    config.UseMemoryStorage();
});
builder.Services.AddHangfireServer();
var app = builder.Build();
app.UseCors("AllowAll");

app.MapPost("/api/kpi/scan", (ScanDto scan) =>
{
    BackgroundJob.Enqueue<KpiService>(x =>
        x.ProcesarYEnviarAsync(scan));

    return Results.Ok(new { mensaje = "Enviado a Hangfire" });
});

app.MapGet("/api/test/{nombre}", (string nombre) =>
{
    return Results.Ok(new
    {
        mensaje = $"Hola {nombre}!",
        fecha = DateTime.Now
    });
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHangfireDashboard();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
