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

        #region get type    
        private int GetFileTypeId(string contentType, string fileName)
        {
            if (contentType.StartsWith("folder/"))
                return 1; //folder

            if (contentType.StartsWith("image/"))
                return 3; // Image

            if (contentType == "application/pdf" ||
                fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                return 4; // Document

            return 2; // File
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
                SortOrder = 1,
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

        #region Upload File
        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile file, int? parentId, string fileName)
        {
            if (file == null || file.Length == 0)
            {
                TempData["SwalTitle"] = "Error";
                TempData["SwalText"] = "Please select a file";
                TempData["SwalIcon"] = "error";
                return RedirectToAction("Index", "Home");
            }

            string finalFileName = string.IsNullOrWhiteSpace(fileName) ? file.FileName : fileName;

            string parentPath = "Uploads";
            int level = 0;

            if (parentId.HasValue)
            {
                var parent = await _context.Attachments.FindAsync(parentId.Value);
                if (parent != null)
                {
                    parentPath = parent.FilePath;
                    level = parent.Level + 1;
                }
            }

            string relativePath = await FolderHelper.UploadFileAsync(file, _webHostEnvironment, parentPath);

            int typeId = GetFileTypeId(file.ContentType, file.FileName);

            var attachment = new Attachment
            {
                Name = finalFileName,
                ParentId = parentId,
                TypeId = typeId,
                Level = level,
                SortOrder = 1,
                CreatedAt = DateTime.UtcNow,
                FilePath = relativePath,
                FileExtension = Path.GetExtension(file.FileName),
                FileSize = file.Length,
                CreatedBy = CurrentUserName,
                UserId = CurrentUserId.Value,
            };

            _context.Attachments.Add(attachment);
            await _context.SaveChangesAsync();

            TempData["SwalTitle"] = "Done";
            TempData["SwalText"] = $"File '{file.FileName}' uploaded successfully!";
            TempData["SwalImage"] = "/gif/approve.gif";

            //return RedirectToAction("Index", "Home");

            return Json(new
            {
                success = true,
                message = $"File '{finalFileName}' uploaded successfully!",
                data = attachment
            });
        }
        #endregion

    }
}