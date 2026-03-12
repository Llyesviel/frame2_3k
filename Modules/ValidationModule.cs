using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public class ValidationModule : IModule
{
    public string Name => "Validation";
    public string[] Dependencies => new[] { "Logging" };

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IDataValidator, DataValidator>();
    }

    public Task InitializeAsync(IServiceProvider sp)
    {
        sp.GetRequiredService<ILogger<ValidationModule>>().LogInformation("ValidationModule init");
        return Task.CompletedTask;
    }

    public Task ExecuteAsync(IServiceProvider sp)
    {
        var validator = sp.GetRequiredService<IDataValidator>();
        var logger = sp.GetRequiredService<ILogger<ValidationModule>>();
        var isValid = validator.Validate(new { Name = "Test", Value = 123 });
        logger.LogInformation($"Validation result: {isValid}");
        return Task.CompletedTask;
    }
}

public class DataValidator : IDataValidator
{
    public bool Validate(object data) => data != null;
}