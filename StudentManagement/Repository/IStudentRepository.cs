using StudentManagement.ViewModels;

namespace StudentManagement.Repository
{
    public interface IStudentRepository
    {
        IEnumerable<StudentMarksViewModel> GetMarksByUserId(int userId);
    }
}
