namespace BlazorTaskApp.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }

    public string StatusText => $"{Title} ({(IsDone ? "Done" : "Pending")})";
}
