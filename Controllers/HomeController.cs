using archiveSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace archiveSystem.Controllers
{
    public class HomeController : BaseController
    {
        #region properties
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        bool isLoggedIn => HttpContext.Session.GetInt32("UserId") != null;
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
                .Include(x => x.Type)
                .Where(x => x.ParentId == parentId && !x.IsDeleted)
                .ToList();
        }
        #endregion

        #region GetFolderOptions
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
        #endregion

        #region get all folders
        private List<archiveSystem.Models.dataBase.Attachment> GetSidebarFolders()
        {
            return _context.Attachments
                .Where(x => x.TypeId == 1 && !x.IsDeleted)
                .ToList();
        }
        #endregion

        #region breadcrumb
        private List<(int Id, string Name)> GetBreadcrumb(int? parentId)
        {
            var crumb = new List<(int Id, string Name)>();
            var currentId = parentId;
            while (currentId.HasValue)
            {
                var folder = _context.Attachments.Find(currentId.Value);
                if (folder == null) break;
                crumb.Insert(0, (folder.AttachmentId, folder.Name));
                currentId = folder.ParentId;
            }
            return crumb;
        }
        #endregion

        #region views
        public IActionResult Index(int? parentId)
        {
            if (!isLoggedIn)
                return RedirectToAction("Index", "Auth");

            ViewBag.ParentId = parentId;
            ViewBag.Breadcrumb = GetBreadcrumb(parentId);
            ViewBag.Folders = GetFolderOptions();
            ViewBag.SidebarFolders = GetSidebarFolders();

            var folders = GetFolders(parentId);
            return View(folders);
        }
        #endregion

        #region ajax get folder content
        [HttpGet]
        public IActionResult GetFolderContent(int? parentId)
        {
            if (!isLoggedIn)
                return Unauthorized();

            ViewBag.ParentId = parentId;
            ViewBag.Breadcrumb = GetBreadcrumb(parentId);

            var folders = GetFolders(parentId);
            return PartialView("Partial/_FolderContent", folders);
        }
        #endregion

        #region privacy view
        public IActionResult Privacy()
        {
            return View();
        }
        #endregion

        #region error view
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        #endregion

        //#region views
        //public IActionResult Index(int? parentId)
        //{
        //    if (!isLoggedIn)
        //        return RedirectToAction("Index", "Auth");

        //    ViewBag.ParentId = parentId;
        //    ViewBag.Folders = GetFolderOptions();
        //    ViewBag.SidebarFolders = GetSidebarFolders();

        //    var folders = GetFolders(parentId);

        //    return View(folders);
        //}
        //#endregion

        //#region ajax get folder content
        //[HttpGet]
        //public IActionResult GetFolderContent(int? parentId)
        //{
        //    if (!isLoggedIn)
        //        return Unauthorized();

        //    var folders = GetFolders(parentId);
        //    ViewBag.ParentId = parentId;

        //    return PartialView("Partial/_FolderContent", folders);
        //}
        //#endregion
    }
}
