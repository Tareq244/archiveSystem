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

        public IActionResult Index()
        {
            return View();
        }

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


            // حفظ بيانات المستخدم بالـ Session
            HttpContext.Session.SetString("Username", user.Firstname);


            return RedirectToAction("Index", "Home");
        }
        public IActionResult Logout()
        {

            return RedirectToAction("Index");
        }
    }
}
