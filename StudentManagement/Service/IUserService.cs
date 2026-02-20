using StudentManagement.Models;

namespace StudentManagement.Service
{
    public interface IUserService
    {
        TblUser AuthenticateUserNameAndPassword(string username, string password);
    }
}
