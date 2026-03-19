using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers(options =>
{
    // Add model validation
    options.ModelValidatorProviders.Clear();
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add CORS policy for frontend integration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add JWT Authentication (placeholder - configuration will be added later)
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
// JWT configuration will be added when implementing authentication
    var secretKey = builder.Configuration["Jwt:SecretKey"] ?? 
        Environment.GetEnvironmentVariable("JWT_SECRET_KEY") ?? 
        "your-super-secret-key-that-is-at-least-32-characters-long-for-security";
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddAuthorization();

// Register User Service
builder.Services.AddScoped<UserManagementAPI.Services.IUserService, UserManagementAPI.Services.UserService>();

// Add logging to the UserService
builder.Services.AddLogging();

// Add Health Checks
builder.Services.AddHealthChecks();

// Configure request size limits and timeouts for performance
builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 1_048_576; // 1MB limit
});

// Add response caching for better performance
builder.Services.AddResponseCaching();

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseHsts();
}

// Use global exception handler
app.UseGlobalExceptionHandler();

app.UseHttpsRedirection();
app.UseResponseCaching();
app.UseRouting();

// Use CORS
app.UseCors("AllowAll");

// Use Authentication and Authorization
app.UseAuthentication();
app.UseAuthorization();

// Map Controllers
app.MapControllers();

// Map Health Checks
app.MapHealthChecks("/health");

// Simple API endpoint for testing
app.MapGet("/", () => "UserManagement API is running!")
    .WithName("Root")
    .WithOpenApi();

// Test endpoint to verify authentication setup
app.MapGet("/test-auth", [Authorize] () => "You are authenticated!")
    .WithName("TestAuth")
    .WithOpenApi();

// User management endpoints are handled by UsersController

app.Run();
