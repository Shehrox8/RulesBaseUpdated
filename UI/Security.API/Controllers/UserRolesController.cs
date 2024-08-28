


//using Community.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Csla;
using Security.Library;
using Security.Dal;

namespace CommunityAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRolesController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private MasjidAdminEdit MasjidAdminEdit;

        /* public MasjidAdminController(MasjidAdminEdit _MasjidAdminEdit)
         {
             MasjidAdminEdit = _MasjidAdminEdit;
         }
         */

        private readonly UserRoleEdit.Factory _userroleEdit;
        

        private IDataPortal<UserRoleEdit> _dataPortalEdit;
        private IDataPortal<UserRoles> _dataPortalList;


        public UserRolesController(IDataPortal<UserRoleEdit> dataPortalEdit, IDataPortal<UserRoles> dataPortalList,
                                                 UserRoleEdit.Factory userroleEdit)
        {
            _dataPortalEdit = dataPortalEdit;
            _dataPortalList = dataPortalList;
            _userroleEdit = userroleEdit;
        }
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] AssignmentUserRolesDto item)
        {
            if (item == null)
            {
                return BadRequest();
            }
            else
            {
                var data = await _dataPortalEdit.CreateAsync(item.Role_Id, item.User_Id);
                //var data = await Csla.DataPortal.FetchAsync<Community.Library.MasjidAdminEdit>();
                //AssignValues(item, data);
                var obj = await data.SaveAsync();

                if (obj == null)
                {
                    return NotFound();
                }
                else
                    return Ok(obj);
            }
        }
        [HttpPut("{Role_Id}/{User_Id}")]
        public async Task<IActionResult> ModifyOrInsert(int Role_Id, int User_Id, [FromBody] AssignmentUserRolesDto item)
        {

            if (item == null || (Role_Id <= 0 || User_Id <= 0))
            {
                return BadRequest();
            }
            else
            {
                Security.Library.UserRoleEdit data;
                try
                {
                    data = await _dataPortalEdit.FetchAsync(User_Id, Role_Id);
                   // data = await Csla.DataPortal.FetchAsync<Community.Library.MasjidAdminEdit>(masjid_id, User_Id);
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
                    var dataNew = await _dataPortalEdit.CreateAsync(item.Role_Id, item.User_Id);
                   // var dataNew = await Csla.DataPortal.CreateAsync<Community.Library.MasjidAdminEdit>(item.Masjid_Id,item.User_Id,item.AdminToken,item.IsSuperAdmin);
                    //data.MasjidAdmin_no = item.MasjidAdmin_no;
                       AssignValues(item, dataNew);
                    var obj = await dataNew.SaveAsync();

                    if (obj == null)
                    {
                        return NotFound();
                    }
                    else
                        return Ok(obj);
                }
            }
        }
        private  void AssignValues(AssignmentUserRolesDto item, UserRoleEdit data)
        {
            data.Role_Id = item.Role_Id;
            data.User_Id = item.User_Id;
            //data.User_Id = item.User_Id;
            // data.AdminToken = item.AdminToken;
            //ata.Id = item.Id;
            //data.IsSuperAdmin = item.IsSuperAdmin;
            //data.Status=item.Status;
        }

        [HttpGet("{User_Id}/{role_id}")]

        public async Task<IActionResult> GetUserRoles(int User_Id, int role_id)
        {
            if (User_Id <= 0 || role_id <= 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortalEdit.FetchAsync(User_Id, role_id);
            //var obj = await Csla.DataPortal.FetchAsync<Community.Library.MasjidAdminEdit>(masjid_id, User_Id);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

      


       

       /* [HttpGet("{Table_Name}/{Code_Name}")]

        public IActionResult GetMasjidAdmin(string Table_Name, string Code_Name)
        {
            MasjidAdminList _MasjidAdmins = MasjidAdminList.GetMasjidAdminList(Table_Name, Code_Name);

            return Ok(_MasjidAdmins);
        }*/

        [HttpDelete("{role_id}/{User_Id}")]
        public async Task<IActionResult> Delete(int role_id, int User_Id)
        {
            if (role_id == 0|| User_Id==0)
            {
                return BadRequest();
            }

            // itemSelectedForDeletion = -1;


            var model = await _userroleEdit.DeleteUserRoleAsync( role_id,  User_Id);
            //var model = await Community.Library.MasjidAdminEdit.DeleteMasjidAdminAsync( masjid_id,  User_Id);

            if (model == null)
            {
                return NotFound();
            }


            return Ok(new {role_id,User_Id});
        }

    }
}