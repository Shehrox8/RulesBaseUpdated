using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
//using Community.Dal;
namespace Utility.Blazor.Models
{
    public class UploadDocsModel : ReponseDocsModel
    {
        public int Id { get; set; }

        public int ModuleId { get; set; }
        public string DocLink { get; set; }

        public string Status { get; set; }

        public string Module { get; set; }

        //  public int Org_Id { get; set; }
        //  public int Org_Id { get; set; }


        [Required(ErrorMessage = "Please select file")]
        public IFormFile File { get; set; }

    }

    public class ReponseDocsModel
    {
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public bool IsResponse { get; set; }
    }


    public class MultipleDocFilesModel : ReponseDocsModel
    {

        [Required(ErrorMessage = "Please select files")]
        public List<IFormFile> Files { get; set; }

    }
}
