using StudentManagement.ViewModels;

namespace StudentManagement.Service
{
    public interface IStudentService
    {
        IEnumerable<StudentMarksViewModel> GetMarksByUserId(int userId);
    }

}
