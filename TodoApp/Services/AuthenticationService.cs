using TodoApp.Exceptions;
using TodoApp.Models;
using TodoApp.Repository;

namespace TodoApp.Services
{
    public class AuthenticationService
    {
        private readonly UserRepository _userRepository;

        public AuthenticationService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public bool Authenticate(string employeeId, string password)
        {
            try
            {
                User user = _userRepository.GetByEmployeeId(employeeId);
                return user.Password.Equals(password);
            }
            catch (UserNotFoundException)
            {
                return false;
            }
        }
    }
}
