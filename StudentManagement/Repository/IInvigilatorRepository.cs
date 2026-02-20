using StudentManagement.ViewModels;

namespace StudentManagement.Repository
{
    public interface IInvigilatorRepository
    {
        public IEnumerable<StudentListViewModel> ListAllStudents();
        List<StudentMarksViewModel> GetStudentMarks(int studentId);
        //update marks
        void UpdateStudentMark(int studentId, string subjectName, int mark);
        void UpdateStudent(StudentListViewModel model);
        StudentListViewModel GetStudentById(int id);
    }
}
