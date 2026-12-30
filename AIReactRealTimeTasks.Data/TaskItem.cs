using System.ComponentModel.DataAnnotations;

namespace AIReactRealTimeTasks.Data
{
    public class TaskItem
    {
        public int Id { get; set; }

        [MaxLength(200)]
        public string Title { get; set; }

        public int? HandledBy { get; set; }
        public bool IsCompleted { get; set; }

        public User User { get; set; }
    }
}
