using UserManagementAPI.Services;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register our custom services
builder.Services.AddScoped<IUserService, UserService>();

// Add CORS for development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add authentication services
builder.Services.AddAuthentication("Bearer")
    .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, CustomAuthenticationHandler>("Bearer", null);

var app = builder.Build();

// Configure the HTTP request pipeline.
// IMPORTANT: Order matters for middleware!

// 1. Error handling middleware FIRST (catches all exceptions)
app.UseErrorHandling();

// 2. HTTPS redirection
app.UseHttpsRedirection();

// 3. CORS
app.UseCors("AllowAll");

// 4. Authentication middleware
app.UseCustomAuthentication();

// 5. Logging middleware (after auth to log authenticated requests)
app.UseRequestLogging();

// 6. Swagger (only in development)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 7. Authorization
app.UseAuthorization();

// 8. Controllers
app.MapControllers();

app.Run();
