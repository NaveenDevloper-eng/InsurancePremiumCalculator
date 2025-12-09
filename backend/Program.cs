using InsurancePremium.API.Services;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register premium calculator service
builder.Services.AddScoped<IPremiumCalculator, PremiumCalculator>();

// Allow CORS for frontend dev
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

// Use CORS before routing
app.UseCors("AllowFrontend");

// Serve the frontend production build (if present) from ../frontend/dist
var distPath = Path.Combine(builder.Environment.ContentRootPath, "..", "frontend", "dist");
if (Directory.Exists(distPath))
{
    var provider = new PhysicalFileProvider(distPath);
    // Serve default files (index.html) and static files
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = provider });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = provider });

    // Fallback to index.html for SPA routes
    app.MapFallback(async context =>
    {
        var index = Path.Combine(distPath, "index.html");
        context.Response.ContentType = "text/html";
        await context.Response.SendFileAsync(index);
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
