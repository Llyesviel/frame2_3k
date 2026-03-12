using System.Reflection;
using Microsoft.Extensions.Logging;

public class ModuleLoader
{
    private readonly ILogger<ModuleLoader> _logger;

    public ModuleLoader(ILogger<ModuleLoader> logger)
    {
        _logger = logger;
    }

    public (List<IModule> Modules, List<string> Errors) LoadModules(IEnumerable<string> moduleNames)
    {
        var modules = new List<IModule>();
        var errors = new List<string>();
        
        // Находим все реализации IModule в текущей сборке
        var availableModules = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => typeof(IModule).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
            .Select(Activator.CreateInstance)
            .Cast<IModule>()
            .ToDictionary(m => m.Name);

        foreach (var name in moduleNames)
        {
            if (availableModules.TryGetValue(name, out var module))
                modules.Add(module);
            else
                errors.Add($"Модуль не найден: {name}");
        }

        return (modules, errors);
    }

    public (List<IModule>? OrderedModules, List<string> Errors) BuildDependencyGraph(List<IModule> modules)
    {
        var errors = new List<string>();
        var map = modules.ToDictionary(m => m.Name);
        var sorted = new List<IModule>();
        var visited = new HashSet<string>();
        var processing = new HashSet<string>();

        // Проверка отсутствующих зависимостей
        foreach (var m in modules)
            foreach (var dep in m.Dependencies)
                if (!map.ContainsKey(dep))
                    errors.Add($"Модуль '{m.Name}' требует отсутствующий модуль: '{dep}'");

        if (errors.Any()) return (null, errors);

        // Топологическая сортировка (DFS)
        foreach (var module in modules)
        {
            if (!Visit(module)) return (null, errors);
        }

        return (sorted, errors);

        bool Visit(IModule m)
        {
            if (processing.Contains(m.Name))
            {
                errors.Add($"Обнаружена циклическая зависимость: {string.Join(" -> ", processing)} -> {m.Name}");
                return false;
            }
            if (visited.Contains(m.Name)) return true;

            processing.Add(m.Name);
            foreach (var dep in m.Dependencies)
            {
                if (!Visit(map[dep])) return false;
            }
            processing.Remove(m.Name);
            visited.Add(m.Name);
            sorted.Add(m);
            return true;
        }
    }
}