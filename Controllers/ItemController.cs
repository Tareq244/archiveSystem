using archiveSystem.Helpers;
using archiveSystem.Helpers;
using archiveSystem.Models;
using archiveSystem.Models.dataBase;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace archiveSystem.Controllers
{
    public class ItemController : BaseController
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
            int level = 0;
            Attachment parent = null;

            if (parentId.HasValue)
            {
                parent = _context.Attachments.Find(parentId.Value);

                if (parent != null)
                {
                 parentPath = parent.FilePath;
                 level = parent.Level + 1;   
                }
            }

            string newFolderPath = Path.Combine(parentPath, folderName);
            string result = FolderHelper.CreateFolder(_webHostEnvironment, newFolderPath);
            ViewBag.Message = result;

            var folder = new Attachment
            {
                Name = folderName,
                ParentId = parentId,
                TypeId = 1,
                Level = level,
                SortOrder = 1,             // Folder
                CreatedAt = DateTime.UtcNow,
                FilePath = newFolderPath,
                CreatedBy = CurrentUserName,
                UserId = CurrentUserId.Value,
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
        public IActionResult GetParents(int? parentId)
        {
            var parents = _context.Attachments
                .Where(x => x.ParentId == parentId && x.TypeId == 1 && !x.IsDeleted)
                .Select(x => new
                {
                    id = x.AttachmentId,
                    name = x.Name
                })
                .ToList();

            return Json(parents);
        }
        #endregion

//        #region createFile
//        [HttpPost]
//            public IActionResult CreateFile(IFormFile file, int? parentId)
//        {                 if (file == null || file.Length == 0)
//                {
//                    TempData["SwalTitle"] = "Error";
//                    TempData["SwalText"] = "No file selected";
//                    TempData["SwalImage"] = "/gif/error.gif";
//                    return RedirectToAction("Index", "Home");
//                }
//                string parentPath = "Uploads";
//                int level = 0;
//                if (parentId.HasValue)
//                {
//                    var parent = _context.Attachments.Find(parentId.Value);
//                    if (parent != null)
//                    {
//                        parentPath = parent.FilePath;
//                        level = parent.Level + 1;
//                    }
//                }
//                string newFilePath = Path.Combine(parentPath, file.FileName);
//                string result = FileHelper.SaveFile(_webHostEnvironment, file, newFilePath);
//                ViewBag.Message = result;
//                var attachment = new Attachment
//                {
//                    Name = file.FileName,
//                    ParentId = parentId,
//                    TypeId = 2,
//                    Level = level,
//                    SortOrder = 2, 
//                    CreatedAt = DateTime.UtcNow,
//                    FilePath = newFilePath,
//                    CreatedBy = CurrentUserName,
//                    UserId = CurrentUserId.Value,
//                };
//                _context.Attachments.Add(attachment);
//                _context.SaveChanges();
//                TempData["SwalTitle"] = "Done";
//                TempData["SwalText"] = "File added successfully";
//                TempData["SwalImage"] = "/gif/approve.gif";
//                return RedirectToAction("Index", "Home");
//        }
//#endregion
    }
}