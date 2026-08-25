using TodoApp.Models;
using TodoApp.Repository;

namespace TodoApp.Services
{
    public class CalendarService
    {
        private readonly TaskRepository _taskRepository;

        public CalendarService(TaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public IEnumerable<TodoTask> GetByDay(int year, int month, int day)
        {
            return _taskRepository.GetByDay(year, month, day);
        }

        public IEnumerable<TodoTask> GetByMonth(int year, int month)
        {
            return _taskRepository.GetByMonth(year, month);
        }

        public IEnumerable<TodoTask> GetByYear(int year)
        {
            return _taskRepository.GetByYear(year);
        }

        public IEnumerable<TodoTask> GetPendingByDay(int year, int month, int day)
        {
            return _taskRepository.GetPending(year, month, day);
        }

        public IEnumerable<TodoTask> GetPendingByMonth(int year, int month)
        {
            return _taskRepository.GetPending(year, month);
        }

        public IEnumerable<TodoTask> GetPendingByYear(int year)
        {
            return _taskRepository.GetPending(year);
        }
    }
}
