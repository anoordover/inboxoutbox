using Inbox;
using MassTransit;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddOpenApi();
builder.AddNpgsqlDbContext<InboxDbContext>("inboxDb");
builder.Services
    .AddScoped<MeldingPublisher>()
    .AddMassTransit(configurator =>
{
    configurator.AddConsumer<MeldingConsumer, MeldingConsumerDefinition>();
    configurator.AddConsumer<TweedeMeldingConsumer, TweedeMeldingConsumerDefinition>();
    configurator.AddConsumer<GeenOutboxMeldingConsumer>();
    configurator.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration.GetConnectionString("rabbitmq"));
        cfg.ConfigureEndpoints(context);
    });
    configurator.AddEntityFrameworkOutbox<InboxDbContext>(o =>
    {
        o.QueryDelay = TimeSpan.FromMinutes(5);
        o.UsePostgres();
        o.DuplicateDetectionWindow = TimeSpan.FromMinutes(5);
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

app.MapGet("/weatherforecast", (InboxDbContext db) =>
    {
            db.SaveChanges(); 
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

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
