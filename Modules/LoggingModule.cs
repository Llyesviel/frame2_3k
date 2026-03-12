using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public class LoggingModule : IModule
{
    public string Name => "Logging";
    public string[] Dependencies => Array.Empty<string>();

    public void RegisterServices(IServiceCollection services) { }

    public Task InitializeAsync(IServiceProvider sp)
    {
        sp.GetRequiredService<ILogger<LoggingModule>>().LogInformation("LoggingModule init");
        return Task.CompletedTask;
    }

    public Task ExecuteAsync(IServiceProvider sp)
    {
        sp.GetRequiredService<ILogger<LoggingModule>>().LogInformation("LoggingModule execute");
        return Task.CompletedTask;
    }
}