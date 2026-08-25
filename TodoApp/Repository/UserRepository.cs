using System.Text.Json;

using TodoApp.Exceptions;
using TodoApp.Models;

namespace TodoApp.Repository
{
    public class UserRepository
    {
        private readonly string _usersFile;
        private readonly List<User> _users = null!;
        private readonly HashSet<string> _employeeIds = null!;

        public UserRepository(string usersFile)
        {
            _usersFile = usersFile;

            string? fileContent = File.ReadAllText(_usersFile);
            _users = JsonSerializer.Deserialize<List<User>>(fileContent)
                        ?? throw new FileLoadException("Users file could not be loaded");

            _employeeIds = [.. _users.Select(user => user.EmployeeId)];
        }

        public void Add(User user)
        {
            File.AppendAllText(
                _usersFile,
                JsonSerializer.Serialize(user));

            _users.Add(user);
            _employeeIds.Add(user.EmployeeId);
        }

        public User GetById(Guid id)
        {
            return _users.FirstOrDefault(user => user.Id == id)
                ?? throw new UserNotFoundException();
        }

        public User GetByEmployeeId(string employeeId)
        {
            return _users.FirstOrDefault(user => user.EmployeeId == employeeId)
                ?? throw new UserNotFoundException();
        }

        public void Update(Guid id, string name, string password)
        {
            User user = GetById(id);

            user.Name = name;
            user.Password = password;

            File.WriteAllText(
                _usersFile,
                JsonSerializer.Serialize(_users));
        }
    }
}
