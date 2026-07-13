using archiveSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace archiveSystem.Controllers
{
    public class AuthController : Controller
    {
        #region properties
        private readonly ApplicationDbContext _context;
        #endregion

        #region constructors
        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }
        #endregion

        #region view
        public IActionResult Index()
        {
            return View();
        }
        #endregion

        #region Login Authentication
        public IActionResult auth(string email, string password)
        {
            var user = _context.Users
            .FirstOrDefault(x => x.Email == email &&
                                 x.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid username or password";
                return RedirectToAction("Index");
            }
            Console.WriteLine("*****************");
            Console.WriteLine(user.Firstname);
            Console.WriteLine("*****************");
            // حفظ بيانات المستخدم بالـ Session
            HttpContext.Session.SetString("Username", user.Firstname +" "+ user.Lastname);
            HttpContext.Session.SetInt32("UserId", user.UserId);

            return RedirectToAction("Index", "Home");
        }
        #endregion

        #region Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
        #endregion
    }
}
