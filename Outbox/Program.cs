using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Outbox;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContextPool<OutboxDbContext>(ConfigurePg);
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration.GetConnectionString("rabbitmq"));
        cfg.Message<TweedeMelding>(m =>
        {
        });
    });
    x.AddEntityFrameworkOutbox<OutboxDbContext>(o =>
    {
        o.UsePostgres();
        o.UseBusOutbox();
    });
});

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", async (OutboxDbContext outboxDbContext,
        IPublishEndpoint publishEndpoint,
        CancellationToken cancellationToken) =>
    {
        await using var tx = await outboxDbContext.Database.BeginTransactionAsync(cancellationToken);
        outboxDbContext.Attach(new LogEvent
        {
            Tijdstip = DateTime.UtcNow
        });
        await publishEndpoint.Publish(new Melding("Hello World!"),
            cancellationToken);
        await outboxDbContext.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);
        var forecast =  Enumerable.Range(1, 5).Select(index =>
            new WeatherForecast
            (
                DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                Random.Shared.Next(-20, 55),
                summaries[Random.Shared.Next(summaries.Length)]
            ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast");

app.Run();
return;

void ConfigurePg(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.UseNpgsql(builder.Configuration.GetConnectionString("outboxDb"));
}

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
