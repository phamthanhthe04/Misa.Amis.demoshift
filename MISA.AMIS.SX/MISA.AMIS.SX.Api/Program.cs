using System.Data;
using MySqlConnector;
using MISA.AMIS.SX.Core.Interfaces;
using MISA.AMIS.SX.Infrastructure.Repositories;
using MISA.AMIS.SX.Api.Services;
using MISA.AMIS.SX.Api.Middleware;
using MISA.AMIS.SX.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add console logging for debugging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// Development CORS policy (allow local frontends)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowDev", policy =>
    {
        policy.WithOrigins(
            "http://localhost:5173",
            "http://localhost:3000",
            "http://localhost:8080",
            "http://localhost:4200"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

// register connection factory
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing connection string 'DefaultConnection' in configuration.");
// register IDbConnectionFactory
builder.Services.AddSingleton<IDbConnectionFactory>(_ => new DbConnectionFactory(connectionString));
// legacy Func<IDbConnection> registration for existing repos
builder.Services.AddSingleton<Func<IDbConnection>>(sp => () => sp.GetRequiredService<IDbConnectionFactory>().CreateConnection());

// register repositories and services
builder.Services.AddScoped<IShiftRepository, ShiftRepository>();
builder.Services.AddScoped<IShiftService, ShiftService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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

// Ensure routing is enabled before CORS
app.UseRouting();

// Enable CORS for development frontends
app.UseCors("AllowDev");

// Global exception middleware (after CORS to allow preflight pass-through)
app.UseMiddleware<ExceptionMiddleware>();

// Tenant middleware to read headers
app.UseMiddleware<TenantMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
