namespace SettingsConverter;

using System.Collections;
using System.Text.Json;

public sealed class AzureSetting : Setting {
  public new string Value {
    get => Util.ToString(base.Value);
    init => base.Value = Util.ToObject(value);
  }

  public bool SlotSetting { get; init; }

  public static AzureSetting From(Setting setting) {
    return setting as AzureSetting ?? new AzureSetting { Name = setting.Name, Value = Util.ToString(setting.Value) };
  }
}

public sealed class AzureSettings : ISettings {
  private static readonly JsonSerializerOptions JsonSerializerOptions = new() {
    PropertyNameCaseInsensitive = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    WriteIndented = true
  };

  private readonly Dictionary<string, AzureSetting> settings;

  private AzureSettings(Dictionary<string, AzureSetting> settings) {
    this.settings = settings;
  }

  public IEnumerator<Setting> GetEnumerator() {
    return this.settings.Values.GetEnumerator();
  }

  IEnumerator IEnumerable.GetEnumerator() {
    return this.GetEnumerator();
  }

  public static ISettings Create() {
    return new AzureSettings([]);
  }

  public static ISettings Deserialize(TextReader reader) {
    var json = reader.ReadToEnd();
    var list = JsonSerializer.Deserialize<List<AzureSetting>>(json, JsonSerializerOptions) ?? [];
    return new AzureSettings(list.ToDictionary(setting => setting.Name));
  }

  public void Add(Setting setting) {
    this.settings[setting.Name] = AzureSetting.From(setting);
  }

  public void Serialize(TextWriter writer) {
    var values = this.settings.Values.OrderBy(s => s.Name, StringComparer.InvariantCultureIgnoreCase);
    var json = JsonSerializer.Serialize(values, JsonSerializerOptions);
    writer.Write(json);
  }
}
