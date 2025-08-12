using InfoMate.Backend.Data;
using InfoMate.Backend.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader()
            .WithExposedHeaders("Content-Disposition");
    });
});

// Add DbContext
builder.Services.AddDbContext<InfoMateDbContext>(options =>
{
    options.UseInMemoryDatabase("InfoMateDb");
    options.EnableSensitiveDataLogging();
    options.EnableDetailedErrors();
});

// Register services
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IFAQService, FAQService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Use CORS before routing
app.UseCors();

app.UseRouting();
app.UseAuthorization();

app.MapControllers();

// Initialize and seed database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    
    try
    {
        logger.LogInformation("Initializing database...");
        var context = services.GetRequiredService<InfoMateDbContext>();
        
        // Ensure database is created
        context.Database.EnsureCreated();
        
        // Initialize seed data if database is empty
        if (!context.FAQs.Any())
        {
            SeedData.Initialize(context);
            logger.LogInformation("Database seeded successfully");
        }
        
        logger.LogInformation("Database initialization completed");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while initializing the database");
        throw;
    }
}

app.Run();