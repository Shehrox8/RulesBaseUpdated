using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Security.Dal;

namespace Security.API.model
{
    public class AccommodationUploadModel : ReponseModelAccommodation
    {
        public int Id { get; set; }
        public int PostingId { get; set; }
        public string ImageLink { get; set; }
        public string? Status { get; set; }
        // public string ImageLink { get; set; }

        [Required(ErrorMessage = "Please select file")]
        public IFormFile File { get; set; }

    }

    public class ReponseModelAccommodation
    {
        public string? Message { get; set; }
        public bool IsSuccess { get; set; }
        public bool IsResponse { get; set; }
    }


    public class MultipleFilesModelAccommodation : ReponseModelAccommodation
    {

        [Required(ErrorMessage = "Please select files")]
        public List<IFormFile> Files { get; set; }

    }
}
