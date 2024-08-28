using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
//using Security.Dal;
namespace Security.API.model
{
    public class UserUploadModel : ReponseModelUser
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public string? FullName { get; set; }
        public string? PublicEmail { get; set; }
        public string? Bio { get; set; }
        public string? LinkdInProfileURL { get; set; }
        public string? TwitterUserName { get; set; }
        public string? Company { get; set; }
        public string? Location { get; set; }
        public DateTime? Entry_Dt { get; set; }
        public DateTime? Modified_Dt { get; set; }
        public string? Entered_By { get; set; }
        public string? Modified_By { get; set; }
        public int? Default_Role_Id { get; set; }
        public string? Invitation_Code { get; set; }
        public int? org_id { get; set; }
        public string? First_Name { get; set; }
        public string? Middle_Name { get; set; }
        public string? Last_Name { get; set; }
        public string? Phone { get; set; }
        public string? Street_No { get; set; }
        public string? StreetName { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? ZipCode { get; set; }
        public string? DOB { get; set; }
        public string? HomePhone { get; set; }
        public string? WorkPhone { get; set; }
        public string? StreetAddress { get; set; }
        public string? AptNo { get; set; }
        public string? FacebookProfile { get; set; }

        public int? masjid_id { get; set; }
        // public string[]? Roles { get; set; }

        public string? Default_Role_Name { get; set; }
        public string? About { get; set; }
        public int IsForwardAllowed { get; set; }
        public int GroupRequest { get; set; }
        public int AllowGroupJoin { get; set; }

        public string? UserToken { get; set; }
        public string? Public_Name { get; set; }
        public int? Active { get; set; }
        public string ImageLink { get; set; }

        public string Status { get; set; }

        //  public int Org_Id { get; set; }
        //  public int Org_Id { get; set; }


        [Required(ErrorMessage = "Please select file")]
        public IFormFile File { get; set; }

    }

    public class ReponseModelUser
    {
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public bool IsResponse { get; set; }
    }


    public class MultipleFilesModelUser : ReponseModel
    {

        [Required(ErrorMessage = "Please select files")]
        public List<IFormFile> Files { get; set; }

    }
}
