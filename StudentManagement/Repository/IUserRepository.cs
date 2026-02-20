using StudentManagement.Models;

namespace StudentManagement.Repository
{
    public interface IUserRepository
    {
        TblUser AuthenticateUser(string username, string password);
    }
}
