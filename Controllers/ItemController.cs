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
        #endregion

        #region constructors
        public ItemController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        #endregion

        #region CreateFolder
        public IActionResult CreateFolder()
        {
            string result = FolderHelper.CreateFolder(_webHostEnvironment, "Uploads");
            ViewBag.Message = result;
            return View();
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
