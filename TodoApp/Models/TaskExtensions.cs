using TodoApp.Enums;

namespace TodoApp.Models
{
    public static class TaskExtensions
    {
        public static IEnumerable<TodoTask> GetByDay(this IEnumerable<TodoTask> tasks, int day)
        {
            return tasks.Where(task => task.TargetDate.Day == day);
        }

        public static IEnumerable<TodoTask> GetByMonth(this IEnumerable<TodoTask> tasks, int month)
        {
            return tasks.Where(task => task.TargetDate.Month == month);
        }

        public static IEnumerable<TodoTask> GetByYear(this IEnumerable<TodoTask> tasks, int year)
        {
            return tasks.Where(task => task.TargetDate.Year == year);
        }

        public static IEnumerable<TodoTask> GetCompleted(this IEnumerable<TodoTask> tasks)
        {
            return tasks.Where(task => task.Status == TaskCompletionStatus.Completed);
        }

        public static IEnumerable<TodoTask> GetPending(this IEnumerable<TodoTask> tasks)
        {
            return tasks.Where(task => task.Status == TaskCompletionStatus.Pending);
        }

        public static IEnumerable<TodoTask> GetMissed(this IEnumerable<TodoTask> tasks)
        {
            return tasks.Where(task => task.Status == TaskCompletionStatus.Missed);
        }

        public static IEnumerable<TodoTask> GetCanceled(this IEnumerable<TodoTask> tasks)
        {
            return tasks.Where(task => task.Status == TaskCompletionStatus.Canceled);
        }
    }
}
