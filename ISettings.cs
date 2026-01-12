namespace SettingsConverter;

public interface ISettings : IEnumerable<Setting> {
  static abstract ISettings Create();
  static abstract ISettings Deserialize(TextReader reader);
  void Add(Setting setting);
  void Serialize(TextWriter writer);
}
