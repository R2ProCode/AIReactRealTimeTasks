using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace AIReactRealTimeTasks.Data.Repositories
{
    public class TaskItemRepository
    {
        private readonly string _connectionString;

        public TaskItemRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<TaskItem> GetOpen()
        {
            using var context = new RealTimeTasksDataContext(_connectionString);
            return context.TaskItems
                .Include(t => t.User)
                .Where(t => !t.IsCompleted)
                .OrderBy(t => t.Id)
                .ToList();
        }

        public void Add(string title)
        {
            using var context = new RealTimeTasksDataContext(_connectionString);
            context.TaskItems.Add(new TaskItem { Title = title });
            context.SaveChanges();
        }

        public void Claim(int id, int userId)
        {
            using var context = new RealTimeTasksDataContext(_connectionString);
            context.TaskItems
                .Where(t => t.Id == id && t.HandledBy == null)
                .ExecuteUpdate(s => s.SetProperty(t => t.HandledBy, userId));
        }

        public void Complete(int id, int userId)
        {
            using var context = new RealTimeTasksDataContext(_connectionString);
            context.TaskItems
                .Where(t => t.Id == id && t.HandledBy == userId)
                .ExecuteUpdate(s => s.SetProperty(t => t.IsCompleted, true));
        }
    }
}
