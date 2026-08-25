using TodoApp.Models;

namespace TodoApp.Services
{
    public class DashboardService
    {
        private readonly CalendarService _calendarService = null!;

        public DashboardService(CalendarService calendarService)
        {
            _calendarService = calendarService;
        }

        public TodoTask[] RecentTasks()
        {
            var date = DateTime.Now;
            var recentTwo = new TodoTask[2];
            int pointer = 0;

            while (pointer < 2)
            {
                var tasks = _calendarService.GetByDay(date.Year, date.Month, date.Day);
                foreach (var task in tasks)
                {
                    if (pointer == 2)
                        break;

                    recentTwo[pointer++] = task;
                }
                date.AddDays(1);
            }

            return recentTwo;
        }

        public TodoTask[] GetTodaysTasks()
        {
            return _calendarService.GetByDay(
                        DateTime.Now.Year,
                        DateTime.Now.Month,
                        DateTime.Now.Day)
                    .ToArray();
        }
    }
}
