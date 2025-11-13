using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PharmacyNetwork.Infrastructure.Identity;
using Azure.Identity;
using Azure.Extensions.AspNetCore.Configuration.Secrets;

namespace PharmacyNetwork.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var host = CreateHostBuilder(args)
                .Build();

            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var loggerFactory = services.GetRequiredService<ILoggerFactory>();
                try
                {
                    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                    var configuration = services.GetRequiredService<IConfiguration>();

                    // Retrieve default password from configuration (Key Vault or appsettings)
                    var defaultPassword = configuration["DefaultPassword"];

                    await AppIdentityDbContextSeed.SeedAsync(userManager, roleManager, defaultPassword);
                    
                }
                catch (Exception ex)
                {
                    var logger = loggerFactory.CreateLogger<Program>();
                    logger.LogError(ex, "An error occurred seeding the DB.");
                }
            }

            host.Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((context, config) =>
                {
                    var builtConfig = config.Build();
                    var keyVaultName = builtConfig["KeyVaultName"];
                    
                    // Only configure Key Vault if KeyVaultName is provided
                    if (!string.IsNullOrEmpty(keyVaultName))
                    {
                        var keyVaultUri = new Uri($"https://{keyVaultName}.vault.azure.net/");
                        config.AddAzureKeyVault(keyVaultUri, new DefaultAzureCredential());
                    }
                })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
