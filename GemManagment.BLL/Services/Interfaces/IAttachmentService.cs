using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface IAttachmentService
    {
        string Upload(string nameFolder, IFormFile file);
        bool Delete(string nameFolder, string nameFile);
    }
}
