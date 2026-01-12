namespace SettingsConverter;

using System.Globalization;

using static System.Globalization.CultureInfo;

public static class Util {
  public static object? ToObject(string value) {
    return value.ToLower() switch {
      "" => null,
      "true" => true,
      "false" => false,
      _ when int.TryParse(value, NumberStyles.None, InvariantCulture, out var i) => i,
      _ when double.TryParse(value, NumberStyles.AllowDecimalPoint, InvariantCulture, out var d) => d,
      _ => value
    };
  }

  public static string ToString(object? value) {
    return value switch {
      null => string.Empty,
      false => "false",
      true => "true",
      _ => value.ToString() ?? string.Empty
    };
  }
}
