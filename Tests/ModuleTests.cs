using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Reflection;
using Xunit;

public class ModuleTests
{
    private readonly ILogger<ModuleLoader> _nullLogger = NullLogger<ModuleLoader>.Instance;

    [Fact]
    public void TestCorrectOrderWithDependencies()
    {
        // Arrange
        var modules = new List<IModule>
        {
            new LoggingModule(),
            new ReportingModule(),
            new ExportModule()
        };

        var loader = new ModuleLoader(_nullLogger);

        // Act
        var (orderedModules, errors) = loader.BuildDependencyGraph(modules);

        // Assert
        Assert.Empty(errors);
        Assert.NotNull(orderedModules);
        Assert.Equal(3, orderedModules.Count);

        // Проверка порядка: сначала Logging, потом Reporting, потом Export
        Assert.Equal("Logging", orderedModules[0].Name);
        Assert.Equal("Reporting", orderedModules[1].Name);
        Assert.Equal("Export", orderedModules[2].Name);
    }

    [Fact]
    public void TestMissingModuleError()
    {
        // Arrange
        var modules = new List<IModule>
        {
            new ReportingModule() // Зависит от Logging, но Logging отсутствует
        };

        var loader = new ModuleLoader(_nullLogger);

        // Act
        var (orderedModules, errors) = loader.BuildDependencyGraph(modules);

        // Assert
        Assert.Null(orderedModules);
        Assert.Single(errors);
        Assert.Contains("требует отсутствующий модуль: 'Logging'", errors[0]);
    }

    [Fact]
    public void TestCircularDependencyError()
    {
        // Arrange
        var modules = new List<IModule>
        {
            new CircularModuleA(),
            new CircularModuleB()
        };

        var loader = new ModuleLoader(_nullLogger);

        // Act
        var (orderedModules, errors) = loader.BuildDependencyGraph(modules);

        // Assert
        Assert.Null(orderedModules);
        Assert.NotEmpty(errors);
        Assert.Contains("циклическая зависимость", errors[0]);
    }

    [Fact]
    public void TestDependencyInjection()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddLogging();

        var module = new ReportingModule();
        module.RegisterServices(services);

        var serviceProvider = services.BuildServiceProvider();

        // Act
        var reportGenerator = serviceProvider.GetService<IReportGenerator>();

        // Assert
        Assert.NotNull(reportGenerator);
    }

    [Fact]
    public void TestModuleLoadingFromConfiguration()
    {
        // Arrange
        var configModules = new List<string> { "Logging", "Validation" };
        var loader = new ModuleLoader(_nullLogger);

        // Act
        var (modules, errors) = loader.LoadModules(configModules);

        // Assert
        Assert.Empty(errors);
        Assert.Equal(2, modules.Count);
        Assert.Contains(modules, m => m.Name == "Logging");
        Assert.Contains(modules, m => m.Name == "Validation");
    }
}

// Вспомогательные классы для тестирования циклических зависимостей
public class CircularModuleA : IModule
{
    public string Name => "CircularA";
    public string[] Dependencies => new[] { "CircularB" };
    public void RegisterServices(IServiceCollection services) { }
    public Task InitializeAsync(IServiceProvider serviceProvider) => Task.CompletedTask;
    public Task ExecuteAsync(IServiceProvider serviceProvider) => Task.CompletedTask;
}

public class CircularModuleB : IModule
{
    public string Name => "CircularB";
    public string[] Dependencies => new[] { "CircularA" };
    public void RegisterServices(IServiceCollection services) { }
    public Task InitializeAsync(IServiceProvider serviceProvider) => Task.CompletedTask;
    public Task ExecuteAsync(IServiceProvider serviceProvider) => Task.CompletedTask;
}