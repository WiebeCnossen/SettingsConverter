using SettingsConverter;

if (args.ElementAtOrDefault(0) is not {Length:>0} fromPath || args.ElementAtOrDefault(1) is not {Length:>1} toPath) {
  Console.WriteLine("Usage: SettingsConverter <from-path> <to-path>");
  return;
}

var fromFile = new SettingsFile(fromPath, true);
var toFile = new SettingsFile(toPath);
fromFile.ConvertTo(toFile);
Console.WriteLine($"Converted settings from {fromPath} to {toPath}");