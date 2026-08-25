using TodoApp.Enums;

namespace TodoApp.Models
{
    public class TodoTask
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public required string Heading { get; set; }

        public string? Description { get; set; }

        public DateTime TargetDate { get; set; }

        public Periodicity Recurrence { get; set; }

        public TaskCompletionStatus Status { get; set; } = TaskCompletionStatus.Pending;
    }
}
