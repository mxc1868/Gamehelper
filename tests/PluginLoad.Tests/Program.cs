using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.Loader;

// Inspect the deployed assemblies through the host's actual plugin loader without
// starting the overlay, invoking OnEnable, reading game memory, or writing settings.
if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: PluginLoad.Tests <directory containing GameHelper.dll and Plugins>");
    return 2;
}

var root = Path.GetFullPath(args[0]);
Directory.SetCurrentDirectory(root);
var hostPath = Path.Combine(root, "GameHelper.dll");
var resolver = new AssemblyDependencyResolver(hostPath);
AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    var path = resolver.ResolveAssemblyToPath(name) ?? Path.Combine(root, name.Name + ".dll");
    return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
};

var host = AssemblyLoadContext.Default.LoadFromAssemblyPath(hostPath);
Console.WriteLine($"Host: {host.FullName}\nDirectory: {root}");

var managerType = host.GetType("GameHelper.Plugin.PManager", throwOnError: true)!;
var loadPlugin = managerType.GetMethod("LoadPlugin", BindingFlags.NonPublic | BindingFlags.Static,
    [typeof(DirectoryInfo)])!;
var failed = false;
var discover = managerType.GetMethod("GetPluginsDirectories", BindingFlags.NonPublic | BindingFlags.Static)!;
var directories = (IEnumerable<DirectoryInfo>)discover.Invoke(null, null)!;
var names = directories.Select(directory => directory.Name).ToArray();
var renameOk = names.Contains("ShowMeWisp", StringComparer.OrdinalIgnoreCase) && !names.Contains("WhereTheWispsAt", StringComparer.OrdinalIgnoreCase);
failed |= !renameOk;
Console.WriteLine($"{(renameOk ? "PASS" : "FAIL")} discovery uses ShowMeWisp without the legacy duplicate");

var followOk = names.Contains("Bloodybot2", StringComparer.OrdinalIgnoreCase) && !names.Contains("Follower", StringComparer.OrdinalIgnoreCase);
failed |= !followOk;
Console.WriteLine($"{(followOk ? "PASS" : "FAIL")} discovery uses Bloodybot2 without the retired Follower plugin");

using (var icons = host.GetManifestResourceStream("GameHelper.Data.SkillIcons.json"))
{
    var hasIcons = icons is { Length: > 0 };
    failed |= !hasIcons;
    Console.WriteLine($"{(hasIcons ? "PASS" : "FAIL")} core contains the skill icon catalog");
}

foreach (var name in new[] { "ShowMeWisp", "UniqueLoot", "Radar", "Bloodybot2", "PoBCompare", "Conquerors",
    "Atlas2", "RunecraftHelper", "StashUtility", "PlayerBuffBar", "LootValue", "AutoHotKeyTrigger", "RecruitTracker", "HealthBars" })
{
    AssemblyLoadContext? alc = null;
    try
    {
        var directory = Path.Combine(root, "Plugins", name);
        var result = loadPlugin.Invoke(null, [new DirectoryInfo(directory)]);
        if (result == null) throw new InvalidOperationException("Host plugin loader rejected the plugin; see error above.");
        alc = (AssemblyLoadContext)result.GetType().GetProperty("Alc")!.GetValue(result)!;
        Console.WriteLine($"PASS {name}: loaded and instantiated by PManager");
        if (name == "RunecraftHelper")
        {
            var plugin = result.GetType().GetProperty("Plugin")!.GetValue(result)!;
            var loadRecipes = plugin.GetType().GetMethod("LoadMonolithData", BindingFlags.NonPublic | BindingFlags.Instance);
            if (loadRecipes?.Invoke(plugin, null) is not true)
                throw new InvalidOperationException("No Expedition recipes loaded from the deployed catalog.");
            Console.WriteLine($"PASS {name}: loaded Expedition recipes");
        }
        if (name == "Bloodybot2")
        {
            // Bloodybot2 initializes its runtime in OnEnable. Resolve the lazy
            // dependency explicitly without starting HTTP or an input watchdog.
            var module = alc.Assemblies.SingleOrDefault(a => a.GetName().Name == "BloodyBot.Combat") ??
                alc.LoadFromAssemblyName(new AssemblyName("BloodyBot.Combat"));
            // Stream-loaded assemblies have no Location. Match the loaded build to the deployed DLL.
            using var pe = new PEReader(File.OpenRead(Path.Combine(directory, "BloodyBot.Combat.dll")));
            var metadata = pe.GetMetadataReader();
            if (AssemblyLoadContext.GetLoadContext(module) != alc ||
                module.ManifestModule.ModuleVersionId != metadata.GetGuid(metadata.GetModuleDefinition().Mvid) ||
                module.GetReferencedAssemblies().Any(a => a.Name is "Follower" or "Bloodybot2" or "GameHelper" or "GameOffsets"))
                throw new InvalidOperationException("Combat must load beside its plugin and remain independent of the host.");
            Console.WriteLine($"PASS {name}: independent Combat dependency loaded from plugin directory");
        }
    }
    catch (Exception ex)
    {
        failed = true;
        Console.Error.WriteLine($"FAIL {name}: {ex}");
    }
    finally { alc?.Unload(); }
}

// These bindings can be resolved after instantiation, when scanning first runs.
// Check them without invoking them, so UniqueLoot cannot pass on an unpatched host.
foreach (var typeName in new[]
{
    "GameHelper.Utils.MapProjection",
    "GameHelper.RemoteObjects.States.InGameStateObjects.EntityScanDiagnostics",
    "GameHelper.RemoteObjects.States.InGameStateObjects.EntityScanSource",
})
{
    var found = host.GetType(typeName) != null;
    failed |= !found;
    Console.WriteLine($"{(found ? "PASS" : "FAIL")} core type: {typeName}");
}

foreach (var (typeName, methodName, parameterCount) in new[]
{
    ("GameHelper.RemoteObjects.States.InGameStateObjects.AreaInstance", "ScanEntities", 4),
    ("GameHelper.RemoteObjects.States.InGameStateObjects.AreaInstance", "ScanAwakeEntities", 2),
    ("GameHelper.RemoteObjects.Components.WorldItem", "TryReadItem", 1),
})
{
    var found = host.GetType(typeName)?.GetMethods(BindingFlags.Public | BindingFlags.Instance)
        .Any(method => method.Name == methodName && method.GetParameters().Length == parameterCount) == true;
    failed |= !found;
    Console.WriteLine($"{(found ? "PASS" : "FAIL")} core API: {typeName}.{methodName}");
}

Console.WriteLine(failed ? "Plugin load checks failed." : "All 25 plugin discovery/load/API checks passed. Game rendering is not tested.");
return failed ? 1 : 0;
