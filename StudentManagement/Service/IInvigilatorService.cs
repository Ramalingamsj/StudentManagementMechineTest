using StudentManagement.ViewModels;

namespace StudentManagement.Service
{
    public interface IInvigilatorService
    {
        public IEnumerable<StudentListViewModel> ListAllStudentsService();
        List<StudentMarksViewModel> GetStudentMarks(int studentId);
        //update marks
        void UpdateStudentMark(int studentId, string subjectName, int mark);
        void UpdateStudent(StudentListViewModel model);
        StudentListViewModel GetStudentById(int id);
    }
}
