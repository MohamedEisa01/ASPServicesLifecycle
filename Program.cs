using ServicesLifecycle.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register services with different lifetimes to demonstrate behavior
builder.Services.AddTransient<TransientService>();
builder.Services.AddScoped<ScopedService>();
builder.Services.AddSingleton<SingletonService>();
builder.Services.AddScoped<ServiceConsumer>(); // Usually scoped for business logic

var app = builder.Build();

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

// Service lifecycle demonstration endpoints
app.MapGet("/", () => "Welcome to Services Lifecycle Demo! Try these endpoints: /services, /services-direct, /services-ids, /weatherforecast");

app.MapGet("/services", (ServiceConsumer consumer) => consumer.GetServiceInfo())
   .WithName("GetServicesThroughConsumer")
   .WithSummary("Shows service instances through dependency injection in ServiceConsumer");

app.MapGet("/services-direct", (
    TransientService transient,
    ScopedService scoped,
    SingletonService singleton) =>
{
    return new
    {
        Transient = new 
        { 
            transient.Id, 
            transient.CreatedAt,
            Message = transient.GetMessage()
        },
        Scoped = new 
        { 
            scoped.Id, 
            scoped.CreatedAt,
            Message = scoped.GetMessage()
        },
        Singleton = new 
        { 
            singleton.Id, 
            singleton.CreatedAt,
            Message = singleton.GetMessage()
        },
        RequestTime = DateTime.Now,
        Note = "Compare IDs across multiple requests to see lifetime behavior"
    };
})
.WithName("GetServicesDirect")
.WithSummary("Shows service instances with direct dependency injection");

app.MapGet("/services-ids", (ServiceConsumer consumer) => consumer.GetServiceIds())
   .WithName("GetServiceIds")
   .WithSummary("Returns just the service IDs for easy comparison across requests");

app.MapGet("/weatherforecast", () =>
{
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
.WithName("GetWeatherForecast")
.WithSummary("Original sample endpoint");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
