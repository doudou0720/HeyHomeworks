using System.Text.Json;
using HeyHomeworks.Models;

namespace HeyHomeworks.Data;

public sealed class JsonSettingsRepository : ISettingsRepository
{
    private readonly string _path;

    public JsonSettingsRepository()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "HeyHomeworks",
            "settings.json"))
    {
    }

    public JsonSettingsRepository(string path) => _path = path;

    public AppSettings Load()
    {
        var settings = new AppSettings();

        if (File.Exists(_path))
        {
            try
            {
                using var stream = File.OpenRead(_path);
                settings = JsonSerializer.Deserialize(stream, AppJsonContext.Default.AppSettings) ?? new AppSettings();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                // 文件损坏或不可读时保留原文件，使用默认值启动。
                return new AppSettings();
            }
        }

        settings.Clamp();
        return settings;
    }

    public void Save(AppSettings settings)
    {
        settings.Clamp();

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            var tempPath = _path + ".tmp";
            using (var stream = File.Create(tempPath))
            {
                JsonSerializer.Serialize(stream, settings, AppJsonContext.Default.AppSettings);
            }

            File.Move(tempPath, _path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // 保存失败不影响当前会话，下次修改会重试。
        }
    }
}
