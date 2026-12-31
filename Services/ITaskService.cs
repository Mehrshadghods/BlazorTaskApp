using BlazorTaskApp.Models;
//using Microsoft.AspNetCore.Authentication.OAuth.Claims;

namespace BlazorTaskApp.Services
{
    public interface ITaskService
    {
        Task<List<TaskItem>> SearchAsync(string? query, string status = "all");
        Task<List<TaskItem>> GetAllAsync();
        Task AddAsync(string text);
        Task ToggleDoneAsync(int id);
        Task DeleteAsync(int id);
       
    }
}
