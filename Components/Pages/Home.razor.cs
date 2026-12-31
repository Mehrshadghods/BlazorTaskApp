using BlazorTaskApp.Models;

namespace BlazorTaskApp.Components.Pages
{
    partial class Home
    {
        private string errorMessage = "";
        private string status = "all";
        private string query = "";
        private string newTitle = "";
        protected string Summary => $"Loaded {displayedTasks.Count} tasks";
        private async Task AddAsyncTask()
        {
            await RunSafelyAsync(async () =>
            {
                await TaskService.AddAsync(newTitle);
                newTitle = "";
                displayedTasks = await TaskService.SearchAsync(query, status);
            });
            }
        private async Task RemoveTask(int id)
        {
            await RunSafelyAsync(async () =>
            {
                await TaskService.DeleteAsync(id);
            displayedTasks = await  TaskService.SearchAsync(query, status);
            });
        }
        private async Task ToggleDoneAsync(int id)
        {
            await RunSafelyAsync(async () =>
        {
            await TaskService.ToggleDoneAsync(id);
            displayedTasks = await TaskService.SearchAsync(query, status);
        });
        }
        private async Task SearchAsync(string? query, string status)
        {
            await TaskService.SearchAsync(query, status);
        }
        private List<TaskItem> displayedTasks = [];

        protected override async Task OnInitializedAsync()
        {
            errorMessage = string.Empty;
            try
            {
                displayedTasks = await TaskService.GetAllAsync();
            }
            catch (Exception)
            {

                errorMessage = "Something Went Wrong Please Try Again";
            }
        }
        private async Task RunSafelyAsync(Func<Task> action)
        {
            errorMessage = "";
            try { await action(); }
            catch (Exception ex) { errorMessage = $"Something went wrong: {ex.Message}"; }
        }

        private async Task SelectStatus(string newStatus)
        {
            await RunSafelyAsync(async () =>
            {
                status = newStatus;
                displayedTasks = await TaskService.SearchAsync(query, status);
            });
        }
    }
}
