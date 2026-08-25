using TodoApp.Models;
using TodoApp.Repository;

namespace TodoApp.Services
{
    public class RegistrationService
    {
        private readonly UserRepository _userRepository = null!;
        private readonly string _tasksDirectoryPath = null!;

        public RegistrationService(UserRepository userRepository, string tasksDirectoryPath)
        {
            _userRepository = userRepository;
            _tasksDirectoryPath = tasksDirectoryPath;
        }

        public void Register(string name, string employeeId, string password)
        {
            var newUser = new User
            {
                Id = Guid.NewGuid(),
                Name = name,
                EmployeeId = employeeId,
                Password = password,
            };

            _userRepository.Add(newUser);

            string fileName = newUser.Id.ToString() + ".json";

            // Create a new tasks file for user by writing an empty string
            File.WriteAllText(
                Path.Combine(_tasksDirectoryPath, fileName),
                string.Empty);
        }
    }
}
