using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.OpenApi.Models;
using MyRatings.API.Middleware;
using MyRatings.API.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Services ──
builder.Services.AddSingleton<IMovieService, MovieService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();

// ── Swagger / OpenAPI ──
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MyRatings API",
        Version = "v1",
        Description = """
            A professional RESTful API for managing movie ratings.

            ## Features
            - **CRUD** operations on movies
            - **Rating** system with reviews
            - **Pagination** with configurable page size (max 50)
            - **Filtering** by title, genre, director, year range, and minimum rating
            - **Sorting** by title, genre, release year, average rating, or date
            - **Uniform response** envelope on every endpoint

            ## Pagination
            All list endpoints return a paged response with `page`, `pageSize`, `totalCount`, `totalPages`, `hasPreviousPage`, and `hasNextPage` metadata.
            """,
        Contact = new OpenApiContact
        {
            Name = "MyRatings Team",
            Email = "support@myratings.dev",
            Url = new Uri("https://github.com/myratings")
        },
        License = new OpenApiLicense
        {
            Name = "MIT",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });

    // Include XML comments from compiled documentation
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// ── CORS (allow all for development) ──
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// ── Middleware pipeline ──
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "MyRatings API v1");
    options.DocumentTitle = "MyRatings API – Swagger";
    options.DefaultModelsExpandDepth(2);
    options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
    options.EnableTryItOutByDefault();
});

app.UseCors();
app.UseAuthorization();
app.MapControllers();

// ── Root endpoint ──
app.MapGet("/", () => Results.Ok(new
{
    name = "MyRatings API",
    version = "v1",
    status = "running",
    timestamp = DateTime.UtcNow,
    documentation = "/swagger"
}))
.ExcludeFromDescription();

// ── Health check endpoint ──
app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    timestamp = DateTime.UtcNow,
    environment = builder.Environment.EnvironmentName,
    uptime = (DateTime.UtcNow - System.Diagnostics.Process.GetCurrentProcess().StartTime.ToUniversalTime()).ToString(@"dd\.hh\:mm\:ss")
}))
.WithTags("Health")
.WithName("HealthCheck")
.Produces(StatusCodes.Status200OK);

app.Run();
