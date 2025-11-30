using OutdoorAdventure.Application.Abstractions;
using OutdoorAdventure.Application.Services;
using OutdoorAdventure.Domain.Policies;
using OutdoorAdventure.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// EF Core InMemory (swap to Sqlite/SQLServer anytime)
builder.Services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase("adventure-db"));

// Repos
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();

// Weather
builder.Services.AddHttpClient<IWeatherService, OpenMeteoWeatherService>();
builder.Services.AddSingleton<IWeatherPolicy, DefaultWeatherPolicy>();

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.PropertyNamingPolicy = null; // keep DTO names as-is
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();