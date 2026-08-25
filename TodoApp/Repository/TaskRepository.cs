using System.Text.Json;
using TodoApp.Enums;
using TodoApp.Exceptions;
using TodoApp.Models;

namespace TodoApp.Repository
{
    public class TaskRepository
    {
        private readonly string _tasksFile;
        private readonly List<TodoTask> _tasks = null!;
        private readonly HashSet<string> _taskHeadings = null!;

        public TaskRepository(string tasksDirectoryPath, Guid userId)
        {
            _tasksFile = userId.ToString() + ".json";
            
            foreach (string? file in Directory.GetFiles(tasksDirectoryPath))
            {
                if (file == _tasksFile)
                {
                    string fileText = File.ReadAllText(file);

                    _tasks = JsonSerializer.Deserialize<List<TodoTask>>(fileText)
                                ?? throw new FileLoadException("Text from file could not be loaded");
                    break;
                }
            }

            // If repository not found, throw exception
            if (_tasks is null)
                throw new UserNotFoundException("User file could not be found");

            _taskHeadings = [.. _tasks.Select(task => task.Heading)];
        }

        public void Add(TodoTask task)
        {
            File.AppendAllText(
                _tasksFile,
                JsonSerializer.Serialize(task));

            _tasks.Add(task);
        }

        public TodoTask GetById(Guid taskId)
        {
            return _tasks.FirstOrDefault(task => task.Id == taskId)
                ?? throw new TaskNotFoundException();
        }

        public IEnumerable<TodoTask> GetByDay(int year, int month, int day)
        {
            return _tasks.GetByDay(day)
                         .GetByMonth(month)
                         .GetByYear(year);
        }

        public IEnumerable<TodoTask> GetByMonth(int month, int year)
        {
            return _tasks.GetByMonth(month)
                         .GetByYear(year);
        }

        public IEnumerable<TodoTask> GetByYear(int year)
        {
            return _tasks.GetByYear(year);
        }

        public IEnumerable<TodoTask> GetCompleted()
        {
            return _tasks.GetCompleted();
        }

        public IEnumerable<TodoTask> GetPending()
        {
            return _tasks.GetPending();
        }

        public IEnumerable<TodoTask> GetPending(int year)
        {
            return _tasks.GetPending()
                         .GetByYear(year);
        }

        public IEnumerable<TodoTask> GetPending(int year, int month)
        {
            return _tasks.GetPending()
                         .GetByYear(year)
                         .GetByMonth(month);
        }

        public IEnumerable<TodoTask> GetPending(int year, int month, int day)
        {
            return _tasks.GetPending()
                         .GetByYear(year)
                         .GetByMonth(month)
                         .GetByDay(day);
        }

        public void Remove(Guid taskId)
        {
            TodoTask taskToBeDeleted = _tasks.FirstOrDefault(task => task.Id == taskId)
                                            ?? throw new TaskNotFoundException();
            _tasks.Remove(taskToBeDeleted);

            File.WriteAllText(
                _tasksFile,
                JsonSerializer.Serialize(_tasks));
        }

        public void Update(
                Guid taskId,
                Guid userId,
                string taskheading,
                string taskDescription,
                DateTime targetDate,
                Periodicity taskRecurrence,
                TaskCompletionStatus taskStatus)
        {
            TodoTask task = GetById(taskId);

            task.UserId = userId;
            task.Heading = taskheading;
            task.Description = taskDescription;
            task.TargetDate = targetDate;
            task.Recurrence = taskRecurrence;
            task.Status = taskStatus;

            File.WriteAllText(
                _tasksFile,
                JsonSerializer.Serialize(_tasks));
        }
    }
}
