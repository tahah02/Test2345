using ChannelApp.Data;
using ChannelApp.Repositories;
using ChannelApp.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Net.Sockets;

var builder = WebApplication.CreateBuilder(args);

// Forwarded headers configuration
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});

// Database Connection string resolution pointing to root directory
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=app.db";
var dbDir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
while (dbDir != null && !File.Exists(Path.Combine(dbDir.FullName, "channel-app.csproj")))
{
    dbDir = dbDir.Parent;
}
if (dbDir != null)
{
    connectionString = $"Data Source={Path.Combine(dbDir.FullName, "app.db")}";
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString).AddInterceptors(new SqlitePragmaInterceptor()));

builder.Services.AddScoped<ICoffeeRepository, CoffeeRepository>();
builder.Services.AddScoped<ICoffeeService, CoffeeService>();

builder.Services.AddControllers(options =>
{
    options.SuppressAsyncSuffixInActionNames = false;
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
});

builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>();

var app = builder.Build();

app.UseForwardedHeaders();

// Global Exception Handling Middleware adhering to RFC 9457
app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        context.Response.ContentType = "application/problem+json";
        var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
        var exception = exceptionHandlerPathFeature?.Error;

        var (statusCode, title) = exception switch
        {
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
            InvalidOperationException => (StatusCodes.Status409Conflict, "Conflict"),
            ArgumentOutOfRangeException => (StatusCodes.Status422UnprocessableEntity, "Unprocessable Entity"),
            TaskCanceledException or TimeoutException => (StatusCodes.Status504GatewayTimeout, "Gateway Timeout"),
            HttpRequestException or SocketException => (StatusCodes.Status502BadGateway, "Bad Gateway"),
            OverflowException => (StatusCodes.Status422UnprocessableEntity, "Unprocessable Entity"),
            _ => (StatusCodes.Status400BadRequest, "Bad Request")
        };

        // If exception indicates state violation or business logic rejection that should be 422/409
        if (exception is InvalidOperationException && exception.Message.Contains("state"))
        {
            statusCode = StatusCodes.Status422UnprocessableEntity;
            title = "Unprocessable Entity";
        }

        context.Response.StatusCode = statusCode;
        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception?.Message,
            Instance = context.Request.Path
        };

        await context.Response.WriteAsJsonAsync(problemDetails);
    });
});

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.MapHealthChecks("/health");

// Database initialization & seeding
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbInitializer.Initialize(db);
}

app.Run();

public partial class Program { }
