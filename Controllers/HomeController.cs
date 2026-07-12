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


        #region get sub folders
        private List<archiveSystem.Models.dataBase.Attachment> GetFolders(int? parentId)
        {
            return _context.Attachments
                .Where(x => x.ParentId == parentId &&
                            x.TypeId == 1 &&
                            !x.IsDeleted)
                .ToList();
        }
        #endregion


        private List<SelectListItem> GetFolderOptions()
        {
            return _context.Attachments
                .Where(x => x.TypeId == 1 && !x.IsDeleted)
                .Select(x => new SelectListItem
                {
                    Value = x.AttachmentId.ToString(),
                    Text = x.Name
                })
                .ToList();
        }

        #region get all folders
        private List<archiveSystem.Models.dataBase.Attachment> GetSidebarFolders()
        {
            return _context.Attachments
                .Where(x => x.TypeId == 1 && !x.IsDeleted)
                .ToList();
        }
        #endregion

        #region views
        public IActionResult Index(int? parentId)
        {
            ViewBag.ParentId = parentId;
            ViewBag.Folders = GetFolderOptions();
            ViewBag.SidebarFolders = GetSidebarFolders();

            var folders = GetFolders(parentId);
            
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
