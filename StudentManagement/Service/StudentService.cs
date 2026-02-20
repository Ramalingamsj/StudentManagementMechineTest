using StudentManagement.Repository;
using StudentManagement.ViewModels;

namespace StudentManagement.Service
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }
        public IEnumerable<StudentMarksViewModel> GetMarksByUserId(int userId)
        {
            return _repo.GetMarksByUserId(userId);
        }
    }
}
