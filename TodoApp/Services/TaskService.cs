using TodoApp.Enums;
using TodoApp.Exceptions;
using TodoApp.Models;
using TodoApp.Repository;

namespace TodoApp.Services
{
    public class TaskService
    {
        private readonly TaskRepository _taskRepository = null!;

        public TaskService(TaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public void CreateTask(
                    Guid userId,
                    string taskHeading,
                    string taskDescription,
                    DateTime targetDate,
                    Periodicity recurrence,
                    TaskCompletionStatus status)
        {
            if (_taskRepository.TaskExists(taskHeading))
                throw new TaskAlreadyExistsException();

            if (targetDate < DateTime.Now)
                throw new PastDateException();

            var newTask = new TodoTask
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Heading = taskHeading,
                Description = taskDescription,
                TargetDate = targetDate,
                Recurrence = recurrence,
                Status = status,
            };

            _taskRepository.Add(newTask);
        }

        public void Update(Guid taskId, string taskHeading, string taskDescription, DateTime targetDate, Periodicity recurrence, TaskCompletionStatus status)
        {
            if (_taskRepository.TaskExists(taskHeading))
                throw new TaskAlreadyExistsException();

            if (targetDate < DateTime.Now)
                throw new PastDateException();
            
            TodoTask task = _taskRepository.GetById(taskId);

            _taskRepository.Update(
                taskId,
                task.UserId,
                taskHeading,
                taskDescription,
                targetDate,
                recurrence,
                status);
        }

        public void RemoveTask(Guid taskId)
        {
            _taskRepository.Remove(taskId);
        }
    }
}
