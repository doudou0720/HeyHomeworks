using HeyHomeworks.Models;

namespace HeyHomeworks.Data;

public interface IHomeworkRepository
{
    IReadOnlyList<Homework> GetAll();
}
