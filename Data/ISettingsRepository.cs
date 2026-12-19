using HeyHomeworks.Models;

namespace HeyHomeworks.Data;

public interface ISettingsRepository
{
    AppSettings Load();

    void Save(AppSettings settings);
}
