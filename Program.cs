using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

class Program
{
    static async Task Main()
    {
        var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        using var logFactory = LoggerFactory.Create(b => b.AddConsole().SetMinimumLevel(LogLevel.Debug));
        var logger = logFactory.CreateLogger("App");

        try
        {
            var names = config.GetSection("Modules:Enabled").Get<List<string>>() ?? new();
            logger.LogInformation($"Modules: {string.Join(", ", names)}");

            var loader = new ModuleLoader(logFactory.CreateLogger<ModuleLoader>());
            var (modules, errs) = loader.LoadModules(names);
            if (errs.Any()) throw new Exception(string.Join("; ", errs));

            var (sorted, depErrs) = loader.BuildDependencyGraph(modules);
            if (depErrs.Any()) throw new Exception(string.Join("; ", depErrs));

            var services = new ServiceCollection().AddLogging(b => b.AddConsole());
            sorted!.ForEach(m => m.RegisterServices(services));

            using var provider = services.BuildServiceProvider();
            foreach (var m in sorted) await m.InitializeAsync(provider);
            foreach (var m in sorted) await m.ExecuteAsync(provider);

            logger.LogInformation("Done.");
        }
        catch (Exception ex) { logger.LogError(ex.Message); }
    }
}