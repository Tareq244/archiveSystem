using archiveSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;

namespace archiveSystem.Controllers
{
    public class HomeController : Controller
    {
        #region properties
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        #endregion

        #region constructors
        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }
        #endregion

        #region views
        public IActionResult Index(int parentId)
        {
            var folders = _context.Attachments.Where(x => x.ParentId == parentId && x.TypeId == 1 && !x.IsDeleted).ToList();

            ViewBag.ParentId = parentId;

            // ✅ تخزين المجلدات في ViewBag
            ViewBag.Folders = _context.Attachments
                .Where(x => x.TypeId == 1 && !x.IsDeleted)
                .Select(x => new SelectListItem
                {
                    Value = x.AttachmentId.ToString(),
                    Text = x.Name
                })
                .ToList();

            // ✅ تخزين المجلدات الكاملة للـ Sidebar
            ViewBag.SidebarFolders = _context.Attachments
                .Where(x => x.TypeId == 1 && !x.IsDeleted)
                .ToList();

            return View(folders);
        }
        #endregion

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
