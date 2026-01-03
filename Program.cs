using Asp.Versioning;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(); // Built-in .NET 10 OpenAPI support

// 1. Configure API Versioning
// builder.Services.AddApiVersioning(options =>
//     {
//         options.DefaultApiVersion = new ApiVersion(1, 0); // Default version
//         options.AssumeDefaultVersionWhenUnspecified = true;
//         options.ReportApiVersions = true; // Report API versions in headers
//     })
//     .AddApiExplorer(options => // Important: configures the explorer for OpenAPI generation
//     {
//         // Group name format (e.g., "'v'VVV" will result in "v1")
//         options.GroupNameFormat = "'v'VVV"; 
//         // Substitute the version in the URL placeholder {version:apiVersion}
//         options.SubstituteApiVersionInUrl = true; 
//     });
builder.Services.AddApiVersioning(o => o.ReportApiVersions = true)
//     .AddApiExplorer(options =>
// {
//     // Configure the format of the version in the route
//     options.GroupNameFormat = "'v'VVV";
//     // Replaces the {version:apiVersion} placeholder in the route
//     options.SubstituteApiVersionInUrl = true; 
// })
    ;

var app = builder.Build();

// 3. Enable OpenAPI middleware and Scalar UI
if (app.Environment.IsDevelopment())
{
    // Expose OpenAPI documents at the specified routes (e.g., /openapi/v1.json, /openapi/v2.json)
    app.MapOpenApi();
    
    // Map Scalar UI, configured to manage multiple documents
    app.MapScalarApiReference();

    // app.MapGet("/", () => Results.Redirect("/scalar/index.html"))
    //     .ExcludeFromDescription();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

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
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
