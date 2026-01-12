namespace SettingsConverter;

using static System.Reflection.BindingFlags;

using static Path;

public sealed record SettingsFile(Type Type, string Path) {
  public SettingsFile(string path, bool mustExist = false) : this(GetType(path, mustExist), path) { }

  public void ConvertTo(SettingsFile target) {
    var method = typeof(SettingsFile).GetMethod(nameof(Convert), NonPublic | Static)!;
    var generic = method.MakeGenericMethod(this.Type, target.Type);
    generic.Invoke(null, [this.Path, target.Path]);
  }

  private static Type GetType(string path, bool mustExist) {
    var info = new FileInfo(path);
    if (mustExist && !info.Exists) {
      throw new ArgumentException($"File {path} does not exist", nameof(path));
    }
    
    return GetExtension(path).ToLower() switch {
      ".json" when path.IndexOf('.') != path.LastIndexOf('.') => typeof(AppSettings),
      ".json" => typeof(AzureSettings),
      ".xml" => typeof(IproxSettings),
      _ => throw new ArgumentException($"Unsupported settings file extension: {GetExtension(path)}")
    };
  }

  private static void Convert<TFrom, TTo>(string fromPath, string toPath)
    where TFrom : ISettings where TTo : ISettings {
    Console.WriteLine($"Converting from {typeof(TFrom).Name} to {typeof(TTo).Name}");
    ISettings fromSettings;
    using (var reader = new StreamReader(fromPath)) {
      fromSettings = TFrom.Deserialize(reader);
    }

    var toSettings = TTo.Create();
    foreach (var setting in fromSettings) {
      Console.WriteLine("  Converting setting: " + setting.Name);
      toSettings.Add(setting);
    }

    using (var writer = new StreamWriter(toPath)) {
      toSettings.Serialize(writer);
    }
  }
}
