using StudentManagement.Models;
using StudentManagement.Repository;

namespace StudentManagement.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public TblUser AuthenticateUserNameAndPassword(string username, string password)
        {
            return _userRepository.AuthenticateUser(username, password);
        }
    }
}
