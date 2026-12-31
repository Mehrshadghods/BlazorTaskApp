using BlazorTaskApp.Models;
using System.Text.Json;


namespace BlazorTaskApp.Services
{

    public class TaskService : ITaskService
    {

        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
        private const string FilePath = "tasks.json";
        private bool _loaded = false;
        private  List<TaskItem> _tasks =
         [
         new() { Id = 1, Title = "Learn Blazor services" },
         new() { Id = 2, Title = "Build TaskService", IsDone = true }
         ];


        #region MyMethods
        public async Task<List<TaskItem>> GetAllAsync()
        {
            await LoadAsync();
            return _tasks;
        }
        public async Task AddAsync(string text)
        {
            await LoadAsync();
            if (!string.IsNullOrEmpty(text))
            {
                _tasks.Add(new TaskItem { Id = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1, Title = text, IsDone = false });
            }
            await SaveAsync();
        }
        public async Task ToggleDoneAsync(int id)
        {
            await LoadAsync();
            var task = (from t in _tasks
                        where t.Id == id
                        select t).FirstOrDefault();
            if (task is not null)
                task.IsDone = !task.IsDone;
            await SaveAsync();
        }
        public async Task DeleteAsync(int id)
        {
            await LoadAsync();
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task is not null)
                _tasks.Remove(task);
            await SaveAsync();
        }

        public  async Task<List<TaskItem>> SearchAsync(string? query, string status = "all")
        {
            await LoadAsync();
            IEnumerable<TaskItem> result = _tasks;

            if (!string.IsNullOrWhiteSpace(query))
            {
                result = (from p in _tasks
                          where p.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                          select p);
            }
            if (status.Equals("done", StringComparison.OrdinalIgnoreCase))
                result = result.Where(t => t.IsDone);
            else if (status.Equals("pending", StringComparison.OrdinalIgnoreCase))
                result = result.Where(t => !t.IsDone);
            await SaveAsync();
            return result.ToList();
            
        }

        #endregion
        #region SaveAndLoad
        public  async Task SaveAsync()
        {
            var json = JsonSerializer.Serialize(_tasks, Options);
            await File.WriteAllTextAsync(FilePath, json);
        }
        private async Task LoadAsync()
        {
            if (_loaded) return;

            if (File.Exists(FilePath))
            {
                var json = await File.ReadAllTextAsync(FilePath);
                _tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? _tasks;
            }
            else
            {
                await SaveAsync();
            }

            _loaded = true;
        }
        #endregion
    }
}
