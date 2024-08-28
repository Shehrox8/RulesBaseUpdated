using Utility.Blazor.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http.ModelBinding;

namespace Utility.Blazor.Models
{
    public class UploadDocs
    {

        protected readonly IConfiguration Configuration;
        public UploadDocs(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        public UploadDocsModel ManageUpload(UploadDocsModel model)
        {
            var pathFromConfig = Configuration["UploadInfo:UploadFolderPath"];
            // string currentDirectory = Directory.GetCurrentDirectory();
            // string currentDirectoryName = Path.GetFileName(currentDirectory);
            string parentDirectory = Directory.GetParent(pathFromConfig).FullName;
            //  string FileNameFromUser= model.File.FileName;
            //string directoryfullname = pathFromConfig + "\\CommunityEvent\\" + model.ModuleId;
            //string fileNameWithPath = directoryfullname;
            string relativePathWithFileName = Path.Combine("UploadFiles", "Docs", model.Module, model.ModuleId.ToString());
            string fullPathWithFileName = Path.Combine(parentDirectory, relativePathWithFileName);

                try
                {
                    model.IsResponse = true;

                    // path = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");

                    //create folder if not exist
                    if (!Directory.Exists(fullPathWithFileName))
                        Directory.CreateDirectory(fullPathWithFileName);

                    //get file extension
                    FileInfo fileInfo = new FileInfo(model.File.FileName);
                    string fileName = model.Id + fileInfo.Name;// + fileInfo.Extension;

                    // fileNameWithPath = Path.Combine(directoryfullname, fileName);

                    relativePathWithFileName = Path.Combine("UploadFiles", "Docs", model.Module, model.ModuleId.ToString(), fileName);
                    fullPathWithFileName = Path.Combine(parentDirectory, relativePathWithFileName);

                    using (var stream = new FileStream(fullPathWithFileName, FileMode.Create))
                    {
                        model.File.CopyTo(stream);
                    }

                    model.IsSuccess = true;
                    model.Status = "Success";
                    model.Message = "File upload successfully to path " + fullPathWithFileName;
                    // model.EDocLink = fileNameWithPath;
                    //model.DocLink = fileNameWithPath;
                    model.DocLink = relativePathWithFileName;
                }
                catch (Exception ex)
                {
                    model.IsSuccess = false;
                    model.Status = "Failed";
                    model.Message = "File upload Failed to path " + fullPathWithFileName;
                    // model.EDocLink = fileNameWithPath;
                    model.DocLink = fullPathWithFileName;
                }
            return model;
        }
    }
}
