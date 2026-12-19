using System.Text.Json.Serialization;
using HeyHomeworks.Models;

namespace HeyHomeworks.Data;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(List<Homework>))]
[JsonSerializable(typeof(AppSettings))]
internal partial class AppJsonContext : JsonSerializerContext
{
}
