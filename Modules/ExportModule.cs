using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public class ExportModule : IModule
{
    public string Name => "Export";
    public string[] Dependencies => new[] { "Reporting" };

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IFileExporter, FileExporter>();
    }

    public Task InitializeAsync(IServiceProvider sp)
    {
        sp.GetRequiredService<ILogger<ExportModule>>().LogInformation("ExportModule init");
        return Task.CompletedTask;
    }

    public Task ExecuteAsync(IServiceProvider sp)
    {
        var exporter = sp.GetRequiredService<IFileExporter>();
        var generator = sp.GetRequiredService<IReportGenerator>();
        var logger = sp.GetRequiredService<ILogger<ExportModule>>();

        var report = generator.Generate();
        logger.LogInformation($"Exporting: {report}");
        return exporter.ExportAsync(report, "report.txt");
    }
}

public class FileExporter : IFileExporter
{
    public Task ExportAsync(string content, string filename)
    {
        // Simulation
        return Task.CompletedTask;
    }
}