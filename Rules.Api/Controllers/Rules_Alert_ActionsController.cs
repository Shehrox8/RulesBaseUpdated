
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
    public class RuleAlertActionsController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private Rule_AlertEdit Rule_AlertEdit;

        /* public AccommodationAgreementController(Rule_AlertEdit _Rule_AlertEdit)
         {
             Rule_AlertEdit = _Rule_AlertEdit;
         }
         */
        //Rule_AlertList.Factory _rule_AlertList;

        private IDataPortal<Rule_Alert_ActionEdit> _dataPortaEdit;

        public RuleAlertActionsController( IDataPortal<Rule_Alert_ActionEdit> dataPortalEdit, Rule_AlertList.Factory rule_AlertList)
        {
            _dataPortaEdit = dataPortalEdit;
            //_rule_AlertList = rule_AlertList;
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> ModifyOrInsert(int id, [FromBody] Rule_Alert_ActionsDto item)
        {
            if (item == null || id <= 0)
            {
                return BadRequest();
            }
            else
            {
                Rule.Library.Rule_Alert_ActionEdit data;
                try
                {
                    data = await _dataPortaEdit.FetchAsync(id);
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
                    var dataNew = await _dataPortaEdit.CreateAsync();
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
        private static void AssignValues(Rule_Alert_ActionsDto item, Rule_Alert_ActionEdit data)
        {
            data.RuleAlert_id = item.RuleAlert_id;
            data.Created_by = item.Created_by;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Text = item.Text;
            data.Sequence_no = item.Sequence_no;
            data.Severity = item.Severity;
            data.Action_id = item.Action_id;
            data.Created_dt = item.Created_dt;
            data.IsDone = item.IsDone;
            data.Id = item.Id;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAtions(int Id)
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