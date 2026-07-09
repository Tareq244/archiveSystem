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
    }
}