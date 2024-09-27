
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
    public class UnitsController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private Rule_AlertEdit Rule_AlertEdit;

        /* public AccommodationAgreementController(Rule_AlertEdit _Rule_AlertEdit)
         {
             Rule_AlertEdit = _Rule_AlertEdit;
         }
         */
        //UnitsList.Factory _UnitsList;

        private IDataPortal<UnitsEdit> _dataPortaEdit;

        UnitsList.Factory _UnitsList;
        UnitsEdit.Factory _UnitsEdit;

        private IDataPortal<UnitsList> _dataPortalList;

        public UnitsController( IDataPortal<UnitsEdit> dataPortalEdit, IDataPortal<UnitsList> dataPortalList, UnitsList.Factory UnitsList, UnitsEdit.Factory unitsEdit)
        {
            _dataPortaEdit = dataPortalEdit;
            _dataPortalList = dataPortalList;
            _UnitsList = UnitsList;
            _UnitsEdit = unitsEdit;
        }

        [HttpGet("GetAllUnits")]
        public async Task<IActionResult> GetAllUnits()
        {
            
            var obj = await _dataPortalList.FetchAsync(false);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }
        [HttpGet("GetAllActiveUnits")]
        public async Task<IActionResult> GetAllActiveUnits()
        {

            var obj = await _dataPortalList.FetchAsync(true);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUnits(int Id)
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

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] UnitsDto item)
        {
            if (item == null)
            {
                return BadRequest();
            }
            else
            {
                var data = await _dataPortaEdit.CreateAsync();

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
        public async Task<IActionResult> ModifyOrInsert(int id, [FromBody] UnitsDto item)
        {
            if (item == null || id <= 0)
            {
                return BadRequest();
            }
            else
            {
                Rule.Library.UnitsEdit data;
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
        private static void AssignValues(UnitsDto item, UnitsEdit data)
        {
            data.Name = item.Name;
            data.Description = item.Description;
            data.Active = item.Active;
            data.Created_by = item.Created_by;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return BadRequest();
            }
            var model = await _UnitsEdit.DeleteUnitsAsync(id);
            if (model == null)
            {
                return NotFound();
            }
            return Ok(id);
        }
    }
}