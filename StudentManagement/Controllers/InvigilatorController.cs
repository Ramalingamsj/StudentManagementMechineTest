using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StudentManagement.Service;
using StudentManagement.ViewModels;

namespace StudentManagement.Controllers
{
    public class InvigilatorController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // check login
            if (Request.Cookies["UserId"] == null)
            {
                context.Result = RedirectToAction("Login", "Logins");
                return;
            }

            // prevent browser cache (IMPORTANT)
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            base.OnActionExecuting(context);
        }
        private readonly IInvigilatorService _invigilatorService;

        public InvigilatorController(IInvigilatorService invigilatorService)
        {
            _invigilatorService = invigilatorService;
        }


        public IActionResult Index()
        {
            var StudentList = _invigilatorService.ListAllStudentsService();
            ViewData["Title"] = "Invigilator Dashboard";

            var roleId = Request.Cookies["RoleId"];

            if (string.IsNullOrEmpty(roleId))
            {
                return RedirectToAction("Login", "Logins");
            }

            if (roleId != "1")
            {
                return RedirectToAction("AccessDenied", "Logins");
            }

            return View(StudentList);
        }
        public IActionResult ViewMarks(int id)
        {
            var roleId = Request.Cookies["RoleId"];

            if (roleId != "1")
                return RedirectToAction("Login", "Logins");

            var marks = _invigilatorService.GetStudentMarks(id);

            return View(marks);
        }
        public IActionResult GetStudentMarksPartial(int id)
        {
            var roleId = Request.Cookies["RoleId"];

            if (string.IsNullOrEmpty(roleId) || roleId != "1")
            {
                return Unauthorized();
            }

            var marks = _invigilatorService.GetStudentMarks(id);

            if (marks == null || !marks.Any())
            {
                return Content("<p class='text-danger text-center'>No marks found.</p>");
            }

            return PartialView("GetStudentMarksPartial", marks);
        }

        //update marks
        [HttpPost]
        public IActionResult UpdateStudentMark(int studentId, string subjectName, int mark)
        {
            try
            {
                _invigilatorService.UpdateStudentMark(studentId, subjectName, mark);
                return Ok();
            }
            catch
            {
                return BadRequest();
            }
        }
        public IActionResult EditPartial(int id)
        {
            var student = _invigilatorService.GetStudentById(id);
            return PartialView("EditStudentPartial", student);
        }

        [HttpPost]
        public IActionResult UpdateStudent(StudentListViewModel model)
        {
                 _invigilatorService.UpdateStudent(model);
                return Ok();
            
            return BadRequest();
        }

        public IActionResult Logout()
        {
            Response.Cookies.Delete("UserId");
            Response.Cookies.Delete("UserName");
            Response.Cookies.Delete("RoleId");

            return RedirectToAction("Login", "Logins");
        }
    }
}
