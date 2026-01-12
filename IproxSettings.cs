namespace SettingsConverter;

using System.Collections;
using System.Xml.Linq;

public sealed class IproxSetting : Setting {
  public new string Value {
    get => Util.ToString(base.Value);
    init => base.Value = Util.ToObject(value);
  }

  public int? Level { get; set; }
  public string? Class { get; set; }

  public static IproxSetting From(Setting setting) {
    return setting as IproxSetting ?? new IproxSetting { Name = setting.Name, Value = Util.ToString(setting.Value) };
  }
}

public sealed class IproxSettings : ISettings {
  private readonly Dictionary<string, IproxSetting> settings = new(StringComparer.InvariantCultureIgnoreCase);

  public IEnumerator<Setting> GetEnumerator() {
    return this.settings.Values.GetEnumerator();
  }

  IEnumerator IEnumerable.GetEnumerator() {
    return this.GetEnumerator();
  }

  public static ISettings Create() {
    return new IproxSettings();
  }

  public static ISettings Deserialize(TextReader reader) {
    var settings = Create();

    var data = XDocument.Load(reader).Root!;
    foreach (var setting in data.Elements("prop")) {
      settings.Add(
        new IproxSetting {
          Name = setting.Attribute("name")?.Value ?? string.Empty,
          Value = setting.Attribute("value")?.Value ?? string.Empty,
          Level = setting.Attribute("level") is { } level ? (int)level : null,
          Class = setting.Attribute("class")?.Value
        });
    }

    return settings;
  }

  public void Add(Setting setting) {
    this.settings[setting.Name] = IproxSetting.From(setting);
  }

  public void Serialize(TextWriter writer) {
    var data = new XElement(
      "data",
      this.settings.Values.Select(prop => new XElement(
        "prop",
        new XAttribute("name", prop.Name),
        new XAttribute("value", prop.Value),
        prop.Level is { } level ? new XAttribute("level", level) : null,
        prop.Class is { } @class ? new XAttribute("class", @class) : null)));
    data.Save(writer);
  }
}
