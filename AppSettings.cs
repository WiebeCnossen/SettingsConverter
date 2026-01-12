namespace SettingsConverter;

using System.Collections;
using System.Text.Json;


public sealed class AppSettings : ISettings {
  private static readonly JsonSerializerOptions JsonSerializerOptions = new() {
    PropertyNameCaseInsensitive = true, WriteIndented = true
  };

  private readonly Dictionary<string, object?> values;

  private AppSettings(Dictionary<string, object?> values) {
    this.values = values;
  }

  public IEnumerator<Setting> GetEnumerator() {
    return this.GetEnumerable(string.Empty, this.values).GetEnumerator();
  }

  IEnumerator IEnumerable.GetEnumerator() {
    return this.GetEnumerator();
  }

  public static ISettings Create() {
    return new AppSettings([]);
  }

  public static ISettings Deserialize(TextReader reader) {
    var json = reader.ReadToEnd();
    var values = JsonSerializer.Deserialize<Dictionary<string, object?>>(json, JsonSerializerOptions) ?? [];
    return new AppSettings(values);
  }

  public void Add(Setting setting) {
    var keys = setting.Name.Split(":").ToList();
    this.Apply(this.values, keys, setting.Value);
  }

  public void Serialize(TextWriter writer) {
    var json = JsonSerializer.Serialize(this.values, JsonSerializerOptions);
    writer.Write(json);
  }

  public void AddConnectionString(Setting setting) {
    var keys = setting.Name.Split(":").Prepend("ConnectionStrings").ToList();
    this.Apply(this.values, keys, setting.Value);
  }

  private IEnumerable<Setting> GetEnumerable(string parentPath, object? parentValue) {
    switch (parentValue) {
      case Dictionary<string, object?> dict:
        foreach (var kvp in dict) {
          foreach (var setting in this.GetEnumerable($"{parentPath}:{kvp.Key}", kvp.Value)) {
            yield return setting;
          }
        }

        break;

      case JsonElement { ValueKind: JsonValueKind.Object } element:
        foreach (var kvp in element.EnumerateObject()) {
          foreach (var setting in this.GetEnumerable($"{parentPath}:{kvp.Name}", kvp.Value)) {
            yield return setting;
          }
        }

        break;

      case List<object?> list:
        for (var i = 0; i < list.Count; i++) {
          foreach (var setting in this.GetEnumerable($"{parentPath}:{i}", list[i])) {
            yield return setting;
          }
        }

        break;

      case JsonElement { ValueKind: JsonValueKind.Array } element:
        for (var i = 0; i < element.GetArrayLength(); i++) {
          foreach (var setting in this.GetEnumerable($"{parentPath}:{i}", element[i])) {
            yield return setting;
          }
        }

        break;

      case var value:
        yield return new Setting { Name = parentPath.TrimStart(':'), Value = value };

        break;
    }
  }

  private void Apply(Dictionary<string, object?> dict, IReadOnlyList<string> keys, object? value) {
    switch (keys.Count) {
      case 0:
        throw new InvalidOperationException("Keys cannot be empty");

      case 1:
        dict[keys[0]] = value;
        return;
    }

    var current = dict.GetValueOrDefault(keys[0]);

    // List case
    if (int.TryParse(keys[1], out var i)) {
      var list = current as List<object?> ?? [];
      dict[keys[0]] = list;
      while (list.Count <= i) {
        list.Add(null!);
      }

      if (keys.Count == 2) {
        list[i] = value;
        return;
      }

      var listChild = list[i] as Dictionary<string, object?> ?? [];
      list[i] = listChild;
      this.Apply(listChild, keys.Skip(2).ToList(), value);
      return;
    }

    // Dictionary case
    var dictChild = current as Dictionary<string, object?> ?? [];
    dict[keys[0]] = dictChild;
    this.Apply(dictChild, keys.Skip(1).ToList(), value);
  }
}
