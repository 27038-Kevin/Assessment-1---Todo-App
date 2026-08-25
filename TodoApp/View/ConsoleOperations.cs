using TodoApp.Models;
using TodoApp.Utils;

namespace TodoApp.View
{
    public class ConsoleOperations
    {
        public int DisplayHomePage()
        {
            string[] homeMenu =
            {
                "Login",
                "Register",
            };

            Console.Write(
                Menus.GetMenu(
                    homeMenu,
                    "TODO APP",
                    "Type a number to select the corresponding action"));
            
            string choice = Console.ReadLine() ?? string.Empty;
            int choiceValue = default;

            while (!InputValidator.IsValidMenuChoice(1, homeMenu.Length, InputValidator.Sanitize(choice), out choiceValue))
            {
                Console.WriteLine("Invalid choice! Try again.");
                choice = Console.ReadLine() ?? string.Empty;
            }

            return choiceValue;
        }

        public int DisplayDashboard(string name, TodoTask[] recentTasks)
        {
            string[] dashboardMenu =
            {
                "See Today's Tasks",
                "See Calendar",
                "Add Task",
                "Edit Task",
                "Remove Task",
                "Logout",
            };

            Console.Write(
                Menus.GetMenu(
                    dashboardMenu,
                    $"Welcome, {name}!",
                    "Type a number to select the corresponding action:"));

            string choice = Console.ReadLine() ?? string.Empty;
            int choiceValue = default;

            while (!InputValidator.IsValidMenuChoice(1, dashboardMenu.Length, InputValidator.Sanitize(choice), out choiceValue))
            {
                Console.WriteLine("Invalid choice! Try again.");
                choice = Console.ReadLine() ?? string.Empty;
            }

            return choiceValue;
        }

        public void DisplayTasks(IEnumerable<TodoTask> tasks)
        {
            foreach (var task in tasks)
            {
                Console.WriteLine($"{task.Heading,-50} {Enum.GetName(task.Status)?.ToUpper()}");
            }

            Console.WriteLine("Type a number to select the corresponding task:");

        }

        public int SelectTask(IEnumerable<TodoTask> tasks)
        {
            int serialNumber = 0;
            foreach (var task in tasks)
            {
                Console.WriteLine($"{++serialNumber}. {task.Heading,-50} {Enum.GetName(task.Status)?.ToUpper()}");
            }

            string choice = Console.ReadLine() ?? string.Empty;
            int choiceValue = default;

            while (!InputValidator.IsValidMenuChoice(1, tasks.Count(), choice, out choiceValue))
            {
                Console.WriteLine("Invalid choice! Try again.");
                choice = Console.ReadLine() ?? string.Empty;
            }

            return choiceValue;
        }

        public string[] LoginView()
        {
            Console.WriteLine("Enter Employee ID:");
            var id = InputValidator.Sanitize(Console.ReadLine() ?? string.Empty);

            Console.WriteLine("Enter password:");
            var password = InputValidator.Sanitize(Console.ReadLine() ?? string.Empty);

            return [id, password];
        }
    }
}
