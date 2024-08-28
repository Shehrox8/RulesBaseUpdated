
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
    public class RuleAlertController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private Rule_AlertEdit Rule_AlertEdit;

        /* public AccommodationAgreementController(Rule_AlertEdit _Rule_AlertEdit)
         {
             Rule_AlertEdit = _Rule_AlertEdit;
         }
         */
        Rule_AlertList.Factory _rule_AlertList;

        private IDataPortal<Rule_AlertList> _dataPortalList;

        public RuleAlertController( IDataPortal<Rule_AlertList> dataPortalList, Rule_AlertList.Factory rule_AlertList)
        { 
            _dataPortalList = dataPortalList;
            _rule_AlertList = rule_AlertList;
        }   
        


        [HttpGet("{id}/")]
        public async Task<IActionResult> GetAlertsForReceiver(int Id)
        {
            if (Id == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortalList.FetchAsync(0,Id);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        //[HttpGet]
        //public IActionResult GetRule_Alerts()
        //{
        //    var _RuleAlert = _dataPortalList.Fetch(0,0);

        //    return Ok(_RuleAlert);

        //}

    }
}