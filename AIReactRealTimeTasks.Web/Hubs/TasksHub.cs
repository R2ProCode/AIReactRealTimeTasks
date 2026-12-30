using AIReactRealTimeTasks.Data;
using AIReactRealTimeTasks.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AIReactRealTimeTasks.Web.Hubs
{
    [Authorize]
    public class TasksHub : Hub
    {
        private readonly string _connectionString;
        private readonly ILogger<TasksHub> _logger;

        public TasksHub(IConfiguration configuration, ILogger<TasksHub> logger)
        {
            _connectionString = configuration.GetConnectionString("ConStr");
            _logger = logger;
        }

        public List<TaskItem> GetOpen()
        {
            var repo = new TaskItemRepository(_connectionString);
            return repo.GetOpen();
        }

        public async Task Add(string title)
        {
            if (string.IsNullOrWhiteSpace(title) || title.Length > 200)
            {
                throw new HubException("Enter a title of up to 200 characters.");
            }

            var repo = new TaskItemRepository(_connectionString);
            repo.Add(title.Trim());
            await NotifyChanged("added a task");
        }

        public async Task Claim(int id)
        {
            var repo = new TaskItemRepository(_connectionString);
            repo.Claim(id, GetUserId());
            await NotifyChanged($"tried to claim task {id}");
        }

        public async Task Complete(int id)
        {
            var repo = new TaskItemRepository(_connectionString);
            repo.Complete(id, GetUserId());
            await NotifyChanged($"tried to complete task {id}");
        }

        private int GetUserId()
        {
            var repo = new UserRepository(_connectionString);
            return repo.GetByEmail(Context.User.Identity.Name).Id;
        }

        private async Task NotifyChanged(string action)
        {
            _logger.LogInformation("{Email} {Action}", Context.User.Identity.Name, action);
            await Clients.All.SendAsync("tasksChanged");
        }
    }
}
