
using Security.Library;

//using Community.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Security.Dal;
using Csla;
using Security.Library;
using Security.Library.Admin;
using Security.Library;

namespace Security.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private RoleEdit userEdit;

        /* public RoleController(RoleEdit _roleEdit)
         {
             roleEdit = _roleEdit;
         }
         */

        private readonly RoleList.Factory _roleList;

        private IDataPortal<RoleEdit> _dataPortalEdit;
        private IDataPortal<RoleEditList> _dataPortalList;

        public RoleController(IDataPortal<RoleEdit> dataPortalEdit, IDataPortal<RoleEditList> dataPortalList,
                                                  RoleList.Factory roleList)
        {
            _dataPortalEdit = dataPortalEdit;
            _dataPortalList = dataPortalList;
            _roleList = roleList;

        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] RoleDto item)
        {
            if (item == null)
            {
                return BadRequest();
            }
            else
            {
                var data = await _dataPortalEdit.FetchAsync();
                //var data = await Csla.DataPortal.FetchAsync<Security.Library.Admin.RoleEdit>();
                data.Role_Name = item.Role_Name;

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
        public async Task<IActionResult> ModifyOrInsert(int id, [FromBody] RoleDto item)
        {
            if (item == null || id <= 0)
            {
                return BadRequest();
            }
            else
            {
                Security.Library.RoleEdit data;
                try
                {
                    data = await _dataPortalEdit.FetchAsync(id);
                    // data = await Csla.DataPortal.FetchAsync<Security.Library.Admin.RoleEdit>(id);
                }
                catch (Exception ex)
                {
                    // Console.WriteLine(ex.Message);
                    data = null;
                }
                if (data != null)
                {
                    data.Role_Name = item.Role_Name;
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
                    // var dataNew = await Csla.DataPortal.CreateAsync<Security.Library.Admin.RoleEdit>();
                    //data.Role_no = item.Role_no;
                    data.Role_Name = item.Role_Name;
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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRole(int Id)
        {
            if (Id == 0)
            {
                return BadRequest();
            }
            //  var obj=await Csla.DataPortal.FetchAsync<Security.Library.Admin.RoleEdit>(Id);
            var objlist = await _dataPortalList.FetchAsync();
            //var objlist = await Csla.DataPortal.FetchAsync<Security.Library.Admin.RoleEditList>();
            var obj = objlist.Where(r => r.Id == Id).FirstOrDefault();

            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet]
        public async Task<IActionResult> GetRole()
        {
            RoleList _roles = await _roleList.GetRoleListAsync();
            // RoleList _roles = await RoleList.GetRoleListAsync();
            return Ok(_roles);
        }

        /*  [HttpDelete("{id}")]
          public async Task<IActionResult> Delete(int id)
          {
              if (id == 0)
              {
                  return BadRequest();
              }

             // itemSelectedForDeletion = -1;

              POJO model = await Security.Library.Admin.RoleEdit.DeleteRoleAsync(id);

              if (model == null)
              {
                  return NotFound();
              }
              return Ok(id);
          }
        */
    }
}