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
        
    }
}