// Program.cs
using System.Reflection;
using apiloginWES_TEST.Services;
using apiloginWES_TEST.Filters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers(options =>
{
    // Add Japan timezone filter globally
    options.Filters.Add<JapanTimezoneFilter>();
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "User Management API",
        Version = "v1",
        Description = "API for managing users"
    });

    // Include XML comments for Swagger documentation
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

// Add CORS to allow requests from your front-end
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000") // Add your front-end URL here
              .AllowAnyHeader()
              .AllowCredentials()
              .AllowAnyMethod();
    });
});

// Register services
builder.Services.AddSingleton<IUserService, UserService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API v1");
        c.RoutePrefix = string.Empty;
        c.DocumentTitle = "User Management API Documentation";
        c.InjectJavascript("/swagger-ui/custom.js");
    });
}
var Allowedfrontend = "http://localhost:3000";
app.UseCors(policy =>
{
    policy.WithOrigins(Allowedfrontend)
          .AllowAnyHeader()
          .AllowCredentials()
          .AllowAnyMethod();
});
// app.UseHttpsRedirection(); // Commented out for testing
app.UseAuthorization();
app.MapControllers();

app.Run();