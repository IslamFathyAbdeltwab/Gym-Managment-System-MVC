using GymManagment.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Classes
{
    public class AttachmentService(IWebHostEnvironment webHostEnvironment) : IAttachmentService
    {
        readonly  long MaxSize = 5 * 1024 * 1024;
        readonly string[] Extension = [".jpg", ".jpeg", ".png"] ;
        public string Upload(string nameFolder, IFormFile file)
        {
            try
            {
                if (nameFolder is null || file is null || file.Length == 0) return null;
                if (file.Length > MaxSize) return null;
                var extension = Path.GetExtension(file.FileName).ToLower();
                if (!Extension.Contains(extension)) return null;
                var filename = Guid.NewGuid().ToString() + extension;
                var folderpath = Path.Combine(webHostEnvironment.WebRootPath, "Files", "images", nameFolder);
                if (!Path.Exists(folderpath))
                {
                    Directory.CreateDirectory(folderpath);
                }
                var filepath = Path.Combine(folderpath, filename);
                using var filestream = new FileStream(filepath, FileMode.Create);
                file.CopyTo(filestream);
                return filename;
            }
            catch(Exception ex)
            {
                Console.WriteLine("image not uploaded ",ex);
                return null;
            }

        }
        public bool Delete(string nameFolder, string nameFile)
        {
            try
            {
                if(nameFolder is null||string.IsNullOrEmpty(nameFile)) return false;
                var fullpath = Path.Combine(webHostEnvironment.WebRootPath, "Files", "images", nameFolder, nameFile);
                if(Directory.Exists(fullpath))
                {
                    Directory.Delete(fullpath);
                    return true;
                }
                return false;

            }
            catch (Exception ex)
            {
                Console.WriteLine("image not deleted",ex);
                return false;
            }
        }

    }
}
