using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public class ReportingModule : IModule
{
    public string Name => "Reporting";
    public string[] Dependencies => new[] { "Logging" };

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IReportGenerator, ReportGenerator>();
    }

    public Task InitializeAsync(IServiceProvider sp)
    {
        sp.GetRequiredService<ILogger<ReportingModule>>().LogInformation("ReportingModule init");
        return Task.CompletedTask;
    }

    public Task ExecuteAsync(IServiceProvider sp)
    {
        var generator = sp.GetRequiredService<IReportGenerator>();
        sp.GetRequiredService<ILogger<ReportingModule>>().LogInformation($"Generated: {generator.Generate()}");
        return Task.CompletedTask;
    }
}

public class ReportGenerator : IReportGenerator
{
    public string Generate() => $"Report {DateTime.Now:HH:mm:ss}";
}