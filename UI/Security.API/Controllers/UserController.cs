
using Security.Library;
using Security.Dal;

//using Community.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Security.Library;
using Microsoft.Extensions.DependencyInjection;
//using Security.BusinessLibrary.Criteria;
using Security.Dal;
using Csla;

using System.Drawing.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Utility.Library;
using Security.API.model;
using Security.DalEfCore.Configuration;

namespace Security.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : MyController//Csla.Server.Hosts.HttpPortalController
    {

        private readonly UserEdit.Factory _usereditFactory;
        private readonly UserRoleEditCreator.Factory _userroleeditCreator;

        private IDataPortal<UserEdit> _dataPortalEdit;
        private IDataPortal<UserList> _dataPortalList;
        private IDataPortal<Credentials> _dataPortalCredentials;
        private IDataPortal<CredentialValidator> _dataPortalCredentialValidator;
       



        public UserController(IConfiguration configuration,  IDataPortal<UserEdit> dataPortalEdit,
            IDataPortal<UserList> dataPortalList,
                                IDataPortal<Credentials> dataPortalCredentials,
                                IDataPortal<CredentialValidator> dataPortalCredentialValidator,
                                UserEdit.Factory usereditFactory, UserRoleEditCreator.Factory userroleeditCreator) : base(configuration)
        {
            _dataPortalEdit = dataPortalEdit;
            _dataPortalList = dataPortalList;
            _dataPortalCredentials = dataPortalCredentials;
            _dataPortalCredentialValidator = dataPortalCredentialValidator;
            _usereditFactory = usereditFactory;
            _userroleeditCreator = userroleeditCreator;
      
        }


        //  private UserEdit userEdit;

        /* public UserController(UserEdit _userEdit)
         {
             userEdit = _userEdit;
         }
         */

        [HttpPost("[action]")]
        public async Task<IActionResult> UploadPost([FromForm] UserUploadModel model)
        {

            if (model == null)
            {
                return BadRequest();
            }

            else
            {
                model = await InsertUpload(model);
                // return Ok(new { SysId = model.SysID, length = model.File.Length, name = model.File.FileName } + model.Message + model.EDocLink);
                if (model.IsSuccess)
                    return Ok(new { status = model.Status, msg = "Doc inserted sucessfully" });
                else
                    return Ok(new { status = model.Status, msg = model.Message });
                //return Ok(obj);
            }
        }
        [HttpPut("[action]/{ID}")]
        public async Task<IActionResult> UploadPut(int ID, [FromForm] UserUploadModel model)
        {
            if (model == null)
            {
                return BadRequest();
            }

            else
            {
                Security.Library.UserEdit data;
                try
                {
                    data = await _dataPortalEdit.FetchAsync(ID);
                    //data = await Csla.DataPortal.FetchAsync<Community.Library.EventImagesEdit>(ID);
                }
                catch (Exception ex)
                {
                    // Console.WriteLine(ex.Message);
                    data = null;

                }
                if (data != null)
                {

                    model = await UpdateUpload(model, data);
                    ///return Ok(new { SysId = model.SysID, length = model.File.Length, name = model.File.FileName } + model.Message );

                    if (model.IsSuccess)
                        return Ok(new { status = model.Status, msg = "Doc updated sucessfully" });
                    else
                        return Ok(new { status = model.Status, msg = model.Message });

                }
                else
                {
                    model = await InsertUpload(model);
                    // return Ok(new { SysId = model.SysID, length = model.File.Length, name = model.File.FileName } + model.Message );
                    if (model.IsSuccess)
                        return Ok(new { status = model.Status, msg = "Doc inserted sucessfully" });
                    else
                        return Ok(new { status = model.Status, msg = model.Message });
                }
            }
        }
        private async Task<UserUploadModel> UpdateUpload
        (UserUploadModel model, UserEdit data)
        {
            AssignValues(model, data);

            UserEdit obj = null;
            try
            {
                obj = await data.SaveAsync();
            }

            catch (Exception ex)
            {

                model.Message = ex.Message;
            }
            if (obj == null)
            {
                model.IsSuccess = false;
                model.Status = "Failed";
                model.Message = "Update failed with error: " + model.Message;

                return model;
            }
            else
            {
                model.Id = obj.Id;
               // model = ManageUpload(model);
                obj.ImageLink = model.ImageLink;
                // obj.ImageLink = model.ImageLink;
                obj = await obj.SaveAsync();
                model.Message = "Document Updated in Database Successfully and " + model.Message;

                return model;

            }
        }

        private void AssignValues(UserUploadModel item, UserEdit data)
        {
            data.Id = item.Id;
            data.UserName = item.Username;
            data.Email = item.Email;
            data.Password = item.Password;
            data.FullName = item.FullName;
            data.PublicEmail = item.PublicEmail;
            data.Bio = item.Bio;
            data.LinkdInProfileURL = item.LinkdInProfileURL;
            data.TwitterUserName = item.TwitterUserName;
            data.Company = item.Company;
            data.Location = item.Location;
            data.Default_Role_Id = item.Default_Role_Id;
            data.Invitation_Code = item.Invitation_Code;
            data.First_Name = item.First_Name;
            data.Middle_Name = item.Middle_Name;
            data.Last_Name = item.Last_Name;
            data.Phone = item.Phone;
            data.Street_No = item.Street_No;
            data.StreetName = item.StreetName;
            data.City = item.City;
            data.State = item.State;
            data.ZipCode = item.ZipCode;
            data.Country = item.Country;
            data.DOB = item.DOB;
            data.HomePhone = item.HomePhone;
            data.WorkPhone = item.WorkPhone;
            data.StreetAddress = item.StreetAddress;
            data.AptNo = item.AptNo;
            data.FacebookProfile = item.FacebookProfile;
            data.About = item.About;
            data.IsForwardAllowed = item.IsForwardAllowed;
            data.AllowGroupJoin = item.AllowGroupJoin;
            data.GroupRequest = item.GroupRequest;
            data.UserToken = item.UserToken;
            data.Public_Name = item.Public_Name;
            data.Active = item.Active;

        }
        private async Task<UserUploadModel> InsertUpload(UserUploadModel model)
        {
            var data = await _dataPortalEdit.CreateAsync();
            //var data = await Csla.DataPortal.CreateAsync<Community.Library.EventImagesEdit>();


            AssignValues(model, data);
            UserEdit obj = null;
            try
            {
                obj = await data.SaveAsync();
            }

            catch (Exception ex)
            {

                model.Message = ex.Message;
            }
            if (obj == null)
            {
                model.IsSuccess = false;
                model.Status = "Failed";
                model.Message = "Inserttion failed with error: " + model.Message;

                return model;
            }
            else
            {
                model.Id = obj.Id;
               // model = ManageUpload(model);
                obj.ImageLink = model.ImageLink;
                // obj.ImageLink = model.ImageLink;
                obj = await obj.SaveAsync();
                model.Message = "Document inserted into Database Successfully and " + model.Message;

                return model;

            }
        }


        private UserUploadModel ManageUpload(UserUploadModel model)
        {
            var pathFromConfig = Configuration["UploadInfo:UploadFolderPath"];
            // string currentDirectory = Directory.GetCurrentDirectory();
            // string currentDirectoryName = Path.GetFileName(currentDirectory);
            string parentDirectory = Directory.GetParent(pathFromConfig).FullName;
            //  string FileNameFromUser= model.File.FileName;
            //string directoryfullname = pathFromConfig + "\\CommunityEvent\\" + model.EventId;
            //string fileNameWithPath = directoryfullname;
            string relativePathWithFileName = Path.Combine("UploadFiles", "Images", "User", model.Id.ToString());
            string fullPathWithFileName = Path.Combine(parentDirectory, relativePathWithFileName);
            if (ModelState.IsValid)
            {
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

                    relativePathWithFileName = Path.Combine("UploadFiles", "Images", "User", model.Id.ToString(), fileName);
                    fullPathWithFileName = Path.Combine(parentDirectory, relativePathWithFileName);

                    using (var stream = new FileStream(fullPathWithFileName, FileMode.Create))
                    {
                        model.File.CopyTo(stream);
                    }

                    model.IsSuccess = true;
                    model.Status = "Success";
                    model.Message = "File upload successfully to path " + fullPathWithFileName;
                    // model.EDocLink = fileNameWithPath;
                    //model.ImageLink = fileNameWithPath;
                    model.ImageLink = relativePathWithFileName;
                }
                catch (Exception ex)
                {
                    model.IsSuccess = false;
                    model.Status = "Failed";
                    model.Message = "File upload Failed to path " + fullPathWithFileName;
                    // model.EDocLink = fileNameWithPath;
                    model.ImageLink = fullPathWithFileName;
                }
            }

            return model;
        }
       
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] UserDto item)
        {
            if (item == null)
            {
                return BadRequest();
            }
            else
            {
                //var data = await Csla.DataPortal.CreateAsync<Security.Library.UserEdit>();
                var data = await _dataPortalEdit.CreateAsync();
                AssignValues(item, data);

                var obj = await data.SaveAsync();

                if (obj == null)
                {
                    return NotFound();
                }
                else
                    return Ok(obj);
            }
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> ModifyOrInsert(int id, [FromBody] UserDto item)
        {
            if (item == null || id <= 0)
            {
                return BadRequest();
            }
            if(item.Id > 0)
            {
                var data = await _dataPortalEdit.FetchAsync(item.Id);

                data.UserName = item.Username;
                data.Email = item.Email;
                data.Password = item.Password;
                data.FullName = item.FullName;
                data.PublicEmail = item.PublicEmail;
                data.Bio = item.Bio;
                data.LinkdInProfileURL = item.LinkdInProfileURL;
                data.TwitterUserName = item.TwitterUserName;
                data.Company = item.Company;
                data.Location = item.Location;
                data.Default_Role_Id = item.Default_Role_Id;
                data.Invitation_Code = item.Invitation_Code;
                data.First_Name = item.First_Name;
                data.Middle_Name = item.Middle_Name;
                data.Last_Name = item.Last_Name;
                data.Phone = item.Phone;
                data.Street_No = item.Street_No;
                data.StreetName = item.StreetName;
                data.City = item.City;
                data.State = item.State;
                data.ZipCode = item.ZipCode;
                data.Country = item.Country;
                data.DOB = item.DOB;
                data.HomePhone = item.HomePhone;
                data.WorkPhone = item.WorkPhone;
                data.StreetAddress = item.StreetAddress;
                data.AptNo = item.AptNo;
                data.FacebookProfile = item.FacebookProfile;
                data.About = item.About;
                data.IsForwardAllowed = item.IsForwardAllowed;
                data.AllowGroupJoin = item.AllowGroupJoin;
                data.GroupRequest = item.GroupRequest;
                data.UserToken = item.UserToken;
                data.Public_Name = item.Public_Name;
                data.Active = item.Active;
                data.Roles.Clear();
                var obj = await data.SaveAsync();
                Security.Library.UserRoleEdit selectedRole;

                foreach (var item2 in item.Roles)
                {
                    selectedRole = (await _userroleeditCreator.GetUserRoleEditCreatorAsync(item2.Role_Id)).Result;
                    //selectedUser = (await Community.Library.MasjidAdminEditCreator.GetMasjidAdminEditCreatorAsync(item2.User_Id, item2.AdminToken, item2.IsSuperAdmin)).Result;

                    if (!data.Roles.Contains(selectedRole.Role_Id))
                        data.Roles.Add(selectedRole);

                }
                obj = await data.SaveAsync();

                if (obj == null)
                {
                    return NotFound();
                }
                else
                    return Ok(obj);
            }
          
            {
                Security.Library.UserEdit data;
                try
                {
                    data = await _dataPortalEdit.FetchAsync(id);
                    //data = await Csla.DataPortal.FetchAsync<Security.Library.UserEdit>(id);
                }
                catch (Exception ex)
                {
                    // Console.WriteLine(ex.Message);
                    data = null;
                }
                if (data != null)
                {
                    AssignValues(item, data);
                    var obj = await data.SaveAsync();

                    if (obj == null)
                    {
                        return NotFound();
                    }
                    else
                        return Ok(obj);
                }
                else
                {
                    var dataNew = await _dataPortalEdit.CreateAsync();
                    //data.User_no = item.User_no;
                    AssignValues(item, dataNew);
                    var obj = await dataNew.SaveAsync();
                    Security.Library.UserRoleEdit selectedRole;

                    foreach (var item2 in item.Roles)
                    {
                        selectedRole = (await _userroleeditCreator.GetUserRoleEditCreatorAsync(item2.Role_Id)).Result;
                        //selectedUser = (await Community.Library.MasjidAdminEditCreator.GetMasjidAdminEditCreatorAsync(item2.User_Id, item2.AdminToken, item2.IsSuperAdmin)).Result;

                        if (!data.Roles.Contains(selectedRole.Role_Id))
                            data.Roles.Add(selectedRole);
                    }
                    if (obj == null)
                    {
                        return NotFound();
                    }
                    else
                        return Ok(obj);
                }
            }
        }
        private static void AssignValues(UserDto item, UserEdit data)
        {
            data.UserName = item.Username;
            data.FullName = item.FullName;
            data.Password = item.Password;
            data.Email = item.Email;
            data.PublicEmail = item.PublicEmail;
            data.Invitation_Code = item.Invitation_Code;
            data.Default_Role_Id = item.Default_Role_Id;
            data.Company = item.Company;
            data.Location = item.Location;
            data.LinkdInProfileURL = item.LinkdInProfileURL;
            data.Bio = item.Bio;
            data.First_Name = item.First_Name;
            data.Middle_Name = item.Middle_Name;
            data.Last_Name = item.Last_Name;
            data.Phone = item.Phone;
            data.Street_No = item.Street_No;
            data.StreetName = item.StreetName;
            data.City = item.City;
            data.State = item.State;
            data.ZipCode = item.ZipCode;
            data.Country = item.Country;
            data.DOB = item.DOB;
            data.HomePhone = item.HomePhone;
            data.About = item.About;
            data.AllowGroupJoin = item.AllowGroupJoin;
            data.IsForwardAllowed = item.IsForwardAllowed;
            data.Public_Name = item.Public_Name;
            data.Active = item.Active;
            //data.UserToken = item.UserToken;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int Id)
        {
            if (Id == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortalEdit.FetchAsync(Id);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet]
        public IActionResult GetUser()
        {
            UserList _users = _dataPortalList.Fetch();
            // UserList _users = UserList.GetUserList();

            return Ok(_users);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {

            if (id == 0)
            {
                return BadRequest();
            }

            // itemSelectedForDeletion = -1;

            POJO model = await _usereditFactory.DeleteUserAsync(id);
            //POJO model = Security.Library.UserEdit.DeleteUserAsync(id);

            if (model == null)
            {
                return NotFound();
            }
            return Ok(id);
        }
        [HttpGet("GetUserByNames/{name}")]
        public async Task<IActionResult> GetUserNames(string name)
        {
            if (string.IsNullOrEmpty(name))// && string.IsNullOrEmpty(second))
            {
                return BadRequest();
            }
            var obj = await _dataPortalList.FetchAsync(null, name);
            // var obj = await Csla.DataPortal.FetchAsync<Security.Library.UserList>(null, name);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }
        [HttpGet("GetUsersByRoleName/{Role_Name}")]
        public async Task<IActionResult> GetUsersByRole(string Role_Name)
        {
            if (string.IsNullOrEmpty(Role_Name))
            {
                return BadRequest();
            }
            var obj = await _dataPortalList.FetchAsync(Role_Name, null);
            //var obj = await Csla.DataPortal.FetchAsync<Security.Library.UserList>(Role_Name, null);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("GetUsersByToken/{User_Token}")]
        public async Task<IActionResult> GetUsersByToken(string User_Token)
        {
            if (string.IsNullOrEmpty(User_Token))
            {
                return BadRequest();
            }
            var obj = await _dataPortalEdit.FetchAsync(User_Token);
            //var obj = await Csla.DataPortal.FetchAsync<Security.Library.UserList>(Role_Name, null);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("GetForOrgAdmin/{orgAdminid}")]
        public async Task<IActionResult> GetForOrgAdmin(int orgAdminid)
        {
            if (orgAdminid == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortalList.FetchAsync(orgAdminid, 0, 0);
            // var obj = await Csla.DataPortal.FetchAsync<Security.Library.UserList>(orgAdminid, 0,0);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }
        //[HttpGet("GetForUserRoles/{Role_id}")]
        //public async Task<IActionResult> GetForUserRoles(int role_id)
        //{
        //    if (role_id == 0)
        //    {
        //        return BadRequest();
        //    }
        //    var obj = await Csla.DataPortal.FetchAsync<Security.Library.UserList>(role_id, 0, 0);
        //    if (obj == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(obj);
        //}

        [HttpGet("GetForMasjidAdmin/{masjidAdminid}")]
        public async Task<IActionResult> GetForMasjidAdmin(int masjidAdminid)
        {
            if (masjidAdminid == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortalList.FetchAsync(0, masjidAdminid, 0);
            //  var obj = await Csla.DataPortal.FetchAsync<Security.Library.UserList>(0, masjidAdminid,0);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }
        [HttpGet("GetForOrgId/{orgId}")]
        public async Task<IActionResult> GetForOrgId(int orgId)
        {
            if (orgId == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortalList.FetchAsync(0, 0, orgId);
            // var obj = await Csla.DataPortal.FetchAsync<Security.Library.UserList>(0, 0, orgId);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("[action]/{pUserName}/{pPassword}")]
        // [HttpGet("{pUserName}/{pPassword}")]
        public async Task<IActionResult> LoginUser(string pUserName, string pPassword)
        {
            try
            {
                Credentials c = await _dataPortalCredentials.CreateAsync(pUserName, pPassword);
                // Credentials c = await Csla.DataPortal.CreateAsync<Credentials>();
                //c.Username = pUserName;
                //c.Password = pPassword;

                //var criteria = new cri(value.PollID, authUserID);

                var validator =
                  await _dataPortalCredentialValidator.FetchAsync(c);
                 // await _dataPortalCredentialValidator.FetchAsync(pUserName, pPassword);
                // await Csla.DataPortal.FetchAsync<CredentialValidator>(c);

                var principal = validator.GetPrincipal();

                var authProperties = new AuthenticationProperties();
                await HttpContext.SignInAsync(
                 CookieAuthenticationDefaults.AuthenticationScheme,
                  principal,
                 authProperties
                 );
                string username = principal.Identity.Name;

                var currentUser = await _dataPortalEdit.FetchAsync(username);
                // var currentUser = await Csla.DataPortal.FetchAsync<Security.Library.UserEdit>(pUserName);

                return Ok(currentUser);// principal.Identity.IsAuthenticated;
                //if (principal.Identity.IsAuthenticated)
                //{
                //    userService.CurrentUser = principal;
                //    NavigationManager.NavigateTo("/");
                //}
                //else
                //{
                //    ErrorText = "Invalid credentials";
                //    StateHasChanged();
                //}
            }
            catch (Exception ex)
            {
                POJO o = new POJO();
                o.Message = "Error in Login: " + ex.Message;
                // ErrorText = "Invalid credentials Error: " + ex.Message;
                //return NotFound(false);
                return Ok(o);
            }
        }
    }
}