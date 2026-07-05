using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace archiveSystem.Helpers
{
    public class FolderHelper
    {

        #region create folder method
        public static string CreateFolder(IWebHostEnvironment _webHostEnvironment, string folderName)
        {
            // 1. تحديد المسار الكامل للفولدر داخل wwwroot
            string folderPath = Path.Combine(_webHostEnvironment.WebRootPath, folderName);

            if (!Directory.Exists(folderPath))
            {
                // 3. إنشاء الفولدر
                Directory.CreateDirectory(folderPath);
                return $"✅ Folder '{folderName}' created successfully!";
            }
            else
            {
                return $"⚠️ Folder '{folderName}' already exists!";
            }
        }
        #endregion

        #region check folder exists method
        public static bool FolderExists(IWebHostEnvironment webHostEnvironment, string folderName)
        {
            string folderPath = Path.Combine(webHostEnvironment.WebRootPath, folderName);
            return Directory.Exists(folderPath);
        }
        #endregion

        #region delete folder method
        // ميثود لحذف فولدر (إذا كان فارغاً)
        public static string DeleteFolder(IWebHostEnvironment webHostEnvironment, string folderName)
        {
            string folderPath = Path.Combine(webHostEnvironment.WebRootPath, folderName);

            if (Directory.Exists(folderPath))
            {
                Directory.Delete(folderPath);
                return $"✅ Folder '{folderName}' deleted successfully!";
            }
            else
            {
                return $"⚠️ Folder '{folderName}' does not exist!";
            }
        }
        #endregion

        #region CreateMultipleFolders
        // ميثود لإنشاء فولدرات متعددة
        public static List<string> CreateMultipleFolders(IWebHostEnvironment webHostEnvironment, string[] folderNames)
        {
            List<string> messages = new List<string>();

            foreach (var folderName in folderNames)
            {
                string folderPath = Path.Combine(webHostEnvironment.WebRootPath, folderName);

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                    messages.Add($"✅ Folder '{folderName}' created!");
                }
                else
                {
                    messages.Add($"⚠️ Folder '{folderName}' already exists!");
                }
            }

            return messages;
        }
        #endregion

        #region get all items
        public static List<string> GetFolders(IWebHostEnvironment webHostEnvironment, string parentFolder = "")
        {
            string path = string.IsNullOrEmpty(parentFolder)
                ? webHostEnvironment.WebRootPath
                : Path.Combine(webHostEnvironment.WebRootPath, parentFolder);

            if (!Directory.Exists(path))
                return new List<string>();

            return Directory.GetDirectories(path)
                            .Select(Path.GetFileName)
                            .ToList();
        }
        #endregion
    }
}