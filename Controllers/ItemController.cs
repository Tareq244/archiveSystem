using archiveSystem.Helpers;
using archiveSystem.Helpers;
using archiveSystem.Models;
using archiveSystem.Models.dataBase;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace archiveSystem.Controllers
{
    public class ItemController : Controller
    {
        #region properties
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDbContext _context;
        #endregion

        #region constructors
        public ItemController(IWebHostEnvironment webHostEnvironment, ApplicationDbContext context)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }
        #endregion

        #region CreateFolder
        public IActionResult CreateFolder(string folderName, int? parentId)
        {

            string parentPath = "Uploads";

            if (parentId.HasValue)
            {
                var parent = _context.Attachments.Find(parentId.Value);

                if (parent != null)
                    parentPath = parent.FilePath;
            }

            string newFolderPath = Path.Combine(parentPath, folderName);
            string result = FolderHelper.CreateFolder(_webHostEnvironment, newFolderPath);
            ViewBag.Message = result;

            var folder = new Attachment
            {
                Name = folderName,
                ParentId = parentId,
                TypeId = 1,
                Level = 1,
                SortOrder = 1,             // Folder
                CreatedAt = DateTime.UtcNow,
                FilePath = Path.Combine("Uploads", folderName),
                MimeType = "test",
            };

            _context.Attachments.Add(folder);
            _context.SaveChanges();

            TempData["SwalTitle"] = "Done";
            TempData["SwalText"] = "Folder added successfully";
            TempData["SwalImage"] = "/gif/approve.gif";

            return RedirectToAction("Index", "Home");
        }
        #endregion

        #region getParent
        [HttpGet]
        public IActionResult GetParents()
        {
            var parents = _context.Attachments
                .Where(x => x.TypeId == 1 && !x.IsDeleted)
                .Select(x => new
                {
                    id = x.AttachmentId,
                    name = x.Name
                })
                .ToList();

            return Json(parents);
        }
        #endregion

        #region CheckFolder
        public IActionResult CheckFolder()
        {
            bool exists = FolderHelper.FolderExists(_webHostEnvironment, "Uploads");
            ViewBag.Message = exists ? "✅ Folder exists!" : "❌ Folder does not exist!";
            return View();
        }
        #endregion

        #region CreateMultipleFolders
        // استدعاء ميثود إنشاء فولدرات متعددة
        public IActionResult CreateMultipleFolders()
        {
            string[] folders = { "Uploads", "Images", "Documents", "Temp" };
            List<string> results = FolderHelper.CreateMultipleFolders(_webHostEnvironment, folders);
            ViewBag.Messages = results;
            return View();
        }
        #endregion

        #region DeleteFolder
        // استدعاء ميثود حذف فولدر
        public IActionResult DeleteFolder()
        {
            string result = FolderHelper.DeleteFolder(_webHostEnvironment, "Temp");
            ViewBag.Message = result;
            return View();
        }
        #endregion

        #region GetFolders
        public IActionResult GetFolders()
        {
            var folders = FolderHelper.GetFolders(_webHostEnvironment, "Uploads");

            return View(folders);
        }
        #endregion
    }
}
