namespace HeyHomeworks.Models;

public sealed class Homework
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool IsDone { get; set; }
}
