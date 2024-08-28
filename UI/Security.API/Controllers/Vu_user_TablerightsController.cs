
using Security.Library;
using Security.Dal;

//using Community.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Security.Library;
using Csla;

namespace Security.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Vu_user_TablerightsController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        private readonly Vu_user_TablerightsList.Factory _vutablerightsList;

        private IDataPortal<Vu_user_TablerightsList> _dataPortalList;

        public Vu_user_TablerightsController(IDataPortal<Vu_user_TablerightsList> dataPortalList, Vu_user_TablerightsList.Factory vutablerightslist)
        {
            _vutablerightsList = vutablerightslist;
            _dataPortalList = dataPortalList;
        }




        [HttpGet("[action]/{username}")]
        public async Task<IActionResult> GetUserName(string username)
        {
            if (username == null)
            {
                return BadRequest();
            }
            //  var obj=await Csla.DataPortal.FetchAsync<Security.Library.Admin.EndUserMasjidsEdit>(Id);
            var obj = await _dataPortalList.FetchAsync(null, username, null);
            //var obj = await Csla.DataPortal.FetchAsync<Security.Library.Vu_user_TablerightsList>(null,username,null);
            //  var obj = objlist.Where(r => r.UserId == Id).ToList();

            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("[action]/{rolename}")]
        public async Task<IActionResult> GetRoleName(string rolename)
        {
            if (rolename == null)
            {
                return BadRequest();
            }
            //  var obj=await Csla.DataPortal.FetchAsync<Security.Library.Admin.EndUserMasjidsEdit>(Id);
            var obj = await _dataPortalList.FetchAsync(null, null, rolename);
            //var obj = await Csla.DataPortal.FetchAsync<Security.Library.Vu_user_TablerightsList>(null,null,rolename);
            //  var obj = objlist.Where(r => r.UserId == Id).ToList();

            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("{tablename}/{username}/{rolename}")]
        public async Task<IActionResult> GetUserName(string tablename, string username, string rolename)
        {
            if (username == null || tablename == null || rolename == null)
            {
                return BadRequest();
            }
            //  var obj=await Csla.DataPortal.FetchAsync<Security.Library.Admin.EndUserMasjidsEdit>(Id);
            var obj = await _dataPortalList.FetchAsync(tablename, username, rolename);
            //var obj = await Csla.DataPortal.FetchAsync<Security.Library.Vu_user_TablerightsList>(tablename,username,rolename);
            //  var obj = objlist.Where(r => r.UserId == Id).ToList();

            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }


        [HttpGet]//Useless
        public IActionResult GetUser()
        {
            Vu_user_TablerightsList _Vu_userTableRightsList = _vutablerightsList.GetVu_userTableRightsList();
            //Vu_user_TablerightsList _Vu_userTableRightsList = Vu_user_TablerightsList.GetVu_userTableRightsList();

            return Ok(_Vu_userTableRightsList);

        }





    }
}