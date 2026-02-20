using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StudentManagement.Service;

namespace StudentManagement.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (Request.Cookies["UserId"] == null)
            {
                context.Result = RedirectToAction("Login", "Logins");
                return;
            }

            base.OnActionExecuting(context);
        }

        public IActionResult Index()
        {
            int userId = Convert.ToInt32(Request.Cookies["UserId"]);

            var marks = _service.GetMarksByUserId(userId);

            return View(marks);
        }

    }
}
