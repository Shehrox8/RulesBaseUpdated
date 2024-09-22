
using Rule.Library;

//using Rule.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Rule.Dal;
using Csla;

namespace RuleAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private Rule_AlertEdit Rule_AlertEdit;

        /* public AccommodationAgreementController(Rule_AlertEdit _Rule_AlertEdit)
         {
             Rule_AlertEdit = _Rule_AlertEdit;
         }
         */
        //TimeList.Factory _TimeList;

        private IDataPortal<TimeEdit> _dataPortaEdit;

        TimeList.Factory _TimeList;

        private IDataPortal<TimeList> _dataPortalList;

        public TimeController( IDataPortal<TimeEdit> dataPortalEdit, IDataPortal<TimeList> dataPortalList, TimeList.Factory TimeList)
        {
            _dataPortaEdit = dataPortalEdit;
            _dataPortalList = dataPortalList;
            _TimeList = TimeList;
        }


        [HttpGet]
        public async Task<IActionResult> GetTime()
        {
            
            var obj = await _dataPortalList.FetchAsync();
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTime(int Id)
        {
            if (Id == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortaEdit.FetchAsync(Id);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }


    }
}