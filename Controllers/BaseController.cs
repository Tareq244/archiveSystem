using Microsoft.AspNetCore.Mvc;

namespace archiveSystem.Controllers
{
    public class BaseController : Controller
    {
        protected int? CurrentUserId =>
        HttpContext.Session.GetInt32("UserId");

        protected string CurrentUserName =>
            HttpContext.Session.GetString("Username");
    }
}
