using NuGet.Protocol.Core.Types;
using StudentManagement.Repository;
using StudentManagement.ViewModels;

namespace StudentManagement.Service
{
    public class InvigilatorService : IInvigilatorService
    {
        private readonly IInvigilatorRepository _invigilatorRepository;
        public InvigilatorService(IInvigilatorRepository invigilatorRepository)
        {
            _invigilatorRepository = invigilatorRepository;
        }
        public IEnumerable<StudentListViewModel> ListAllStudentsService()
        {
            return _invigilatorRepository.ListAllStudents();
        }
        public List<StudentMarksViewModel> GetStudentMarks(int studentId)
        {
            return _invigilatorRepository.GetStudentMarks(studentId);
        }
        //update marks
        public void UpdateStudentMark(int studentId, string subjectName, int mark)
        {
            _invigilatorRepository.UpdateStudentMark(studentId, subjectName, mark);
        }
        public StudentListViewModel GetStudentById(int id)
        {
            return _invigilatorRepository.GetStudentById(id);
        }

        public void UpdateStudent(StudentListViewModel model)
        {
            _invigilatorRepository.UpdateStudent(model);
        }
    }
}
