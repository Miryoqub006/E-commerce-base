
using E_commerce.Application.Dependency_Injection;
using E_commerce.Infrastructure.Dependency_Injection;
using Serilog;

namespace E_commerce.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        Log.Logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        builder.Services.AddControllers();
        builder.Services.AddApplicationService();
        builder.Services.AddInfrastructureServices(builder.Configuration);
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Host.UseSerilog();
        Log.Logger.Information("Starting the application...");

        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyHeader()    // "Har qanday sarlavhaga ruxsat"
                      .AllowAnyMethod()    // "Har qanday metodga (GET, POST...) ruxsat"
                      .AllowAnyOrigin();   // "Har qanday manzilga (localhost, domain...) ruxsat"
            });
        });

        try
        {
            var app = builder.Build();
            app.UseSerilogRequestLogging();
            app.UseCors();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseInfrasturctureService();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();
            
            app.Run();
            Log.Logger.Information("Application started successfully");
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application failed to start");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
