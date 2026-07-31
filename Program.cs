var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => new {
    App = "hotel-resort-booking-engine-dotnet-api-v2026-p50",
    Category = "Hotel Booking & Reservation Engine",
    Tech = "C# / .NET 8 Web API",
    Status = "Online"
});

app.Run();
