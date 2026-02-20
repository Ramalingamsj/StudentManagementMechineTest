using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StudentManagement.Service;
using StudentManagement.ViewModels;

namespace StudentManagement.Controllers
{
    public class LoginsController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (Request.Cookies["UserId"] == null)
            {
                context.Result = new RedirectToActionResult("Login", "Logins", null);
                return;
            }

            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            base.OnActionExecuting(context);
        }
        private readonly IUserService _userService;

        //DI
        public LoginsController(IUserService userService)
        {
            _userService = userService;
        }
        public IActionResult Login()
        {
            ViewData["Title"] = "Login";
            return View(new LoginViewModel());
        }
        /// <summary>
        /// Post
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        //POST https://localhots:5580/Logins/Login
        //[ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel loginVModel)
        {
            if (ModelState.IsValid)
            {
                //get Authenticated User
                var availableUser = _userService.AuthenticateUserNameAndPassword(loginVModel.Username, loginVModel.Password);
                if (availableUser != null)
                {
                    //Stores in cookies
                    Response.Cookies.Append("UserId", availableUser.UserId.ToString(),
                        new CookieOptions { Expires = DateTime.Now.AddHours(1) });
                    Response.Cookies.Append("UserName", availableUser.UserName,
                        new CookieOptions { Expires = DateTime.Now.AddHours(1) });
                    Response.Cookies.Append("RoleId", availableUser.RoleId.ToString(),
                        new CookieOptions { Expires = DateTime.Now.AddHours(1) });

                    //Show Message on landing Page
                    TempData["SuccessMessage"] = $"Welcome,{availableUser.UserName}!";

                    //Custom redirect
                    return RedirectToRoleBasedDashBoard(availableUser.RoleId.Value);
                }
                TempData["ErrorMessage"] = "Invalid username or password.";
            }
            return View(new LoginViewModel());
        }

        private IActionResult RedirectToRoleBasedDashBoard(int roleId)
        {
            switch (roleId)
            {
                case 1: return RedirectToAction("Index", "Invigilator");
                case 2: return RedirectToAction("Index", "Student");
                default: return RedirectToAction("Login", "Logins");

            }
        }
    }
}
