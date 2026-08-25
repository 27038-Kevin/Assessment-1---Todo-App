using TodoApp.Repository;

namespace TodoApp.Services
{
    public class UserService
    {
        private readonly UserRepository _userRepository = null!;

        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void UpdateUser(Guid userId, string name, string password)
        {
            _userRepository.Update(userId, name, password);
        }
    }
}
