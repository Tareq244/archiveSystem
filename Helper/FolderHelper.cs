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

        #region Upload File
        public static async Task<string> UploadFileAsync(IFormFile file, IWebHostEnvironment webHostEnvironment, string folderPath)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, folderPath);

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // إرجاع المسار النسبي (للحفظ في قاعدة البيانات)
            return Path.Combine(folderPath, uniqueFileName).Replace("\\", "/");
        }
        #endregion

    }


}