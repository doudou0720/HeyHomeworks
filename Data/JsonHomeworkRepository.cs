using System.Text.Json;
using HeyHomeworks.Models;

namespace HeyHomeworks.Data;

public sealed class JsonHomeworkRepository : IHomeworkRepository
{
    private readonly string _path;

    public JsonHomeworkRepository()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "HeyHomeworks",
            "homeworks.json"))
    {
    }

    public JsonHomeworkRepository(string path) => _path = path;

    public IReadOnlyList<Homework> GetAll()
    {
        if (!File.Exists(_path))
        {
            var seed = new List<Homework>
            {
                new() { Id = Guid.NewGuid(), Title = "示例作业 1" },
                new() { Id = Guid.NewGuid(), Title = "示例作业 2" },
            };

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
                using var stream = File.Create(_path);
                JsonSerializer.Serialize(stream, seed, AppJsonContext.Default.ListHomework);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // 首次写入失败不影响启动，下次启动会重试生成。
            }

            return seed;
        }

        try
        {
            using var stream = File.OpenRead(_path);
            return JsonSerializer.Deserialize(stream, AppJsonContext.Default.ListHomework) ?? [];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // 文件损坏或不可读时保留原文件，不覆盖用户数据。
            return [];
        }
    }
}
