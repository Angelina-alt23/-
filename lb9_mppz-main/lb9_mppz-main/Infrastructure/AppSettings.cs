using System.Text.Json;

namespace StoreSystem.Infrastructure;

public class AppSettings
{
    public const string FileName = "appsettings.json";

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public string DataDirectory { get; init; } = "data";
    public string DataFileName { get; init; } = "store-data.json";
    public string AuditLogFileName { get; init; } = "audit.log";
    public string DemoAuditLogFileName { get; init; } = "audit-demo.log";

    public string DataFilePath => Resolve(DataFileName);
    public string AuditLogPath => Resolve(AuditLogFileName);
    public string DemoAuditLogPath => Resolve(DemoAuditLogFileName);

    public static AppSettings Load(string? directory = null)
    {
        string path = Path.Combine(directory ?? AppContext.BaseDirectory, FileName);
        if (!File.Exists(path))
            return new AppSettings();

        try
        {
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path), Options) ?? new AppSettings();
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return new AppSettings();
        }
    }

    private string Resolve(string fileName) => Path.GetFullPath(Path.Combine(DataDirectory, fileName));
}
