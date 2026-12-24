using KASHOP.BLL.Extenstions;
using KASHOP.DAL.Extensions;
using KASHOP.PL.Extenstions;
using KASHOP.PL.Handlers;
using KASHOP.PL.Utils;
using Microsoft.Extensions.Options;
using Serilog;

namespace KASHOP.PL
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            builder.Services.AddDataAccessLayer(builder.Configuration);
            builder.Services.AddBusinessLoginLayer();
            builder.Services.AddAuthonticationConfig(builder.Configuration);
            builder.Services.AddLocalizationConfig();
            builder.Services.AddSeeders();

            builder.Services.AddExceptionHandler<GlobalExceptionHandlers>();
            builder.Services.AddProblemDetails();
            builder.Host.UseSerilog((context, configuration) =>
            {
                configuration.ReadFrom.Configuration(context.Configuration);
            });
            var app = builder.Build();
            app.UseSerilogRequestLogging();

            app.UseExceptionHandler();
            app.UseAuthentication();
            app.UseRequestLocalization(
                app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value);

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.Use(async (context, next) =>
            {
                Console.WriteLine("Processing request");
                await next();
                Console.WriteLine("Processing response");
            });

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.UseStaticFiles();

            using (var scope = app.Services.CreateScope())
            {
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                try
                {
                    var seeders = scope.ServiceProvider.GetServices<ISeedData>();

                    foreach (var seeder in seeders)
                    {
                        await seeder.DataSeed();
                    }
                }
                catch (Exception ex)
                {
                    logger.LogCritical(ex, "Database seeding faild , application startup");
                    throw;
                }
                }
            app.Run();
        }
    }
}