using Microsoft.Extensions.DependencyInjection;

public interface IModule
{
    string Name { get; }
    string[] Dependencies { get; }
    void RegisterServices(IServiceCollection services);
    Task InitializeAsync(IServiceProvider sp);
    Task ExecuteAsync(IServiceProvider sp);
}

public interface IReportGenerator { string Generate(); }
public interface IFileExporter { Task ExportAsync(string content, string filename); }
public interface IDataValidator { bool Validate(object data); }