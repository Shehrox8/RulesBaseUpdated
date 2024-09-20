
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
    public class MealsController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private Rule_AlertEdit Rule_AlertEdit;

        /* public AccommodationAgreementController(Rule_AlertEdit _Rule_AlertEdit)
         {
             Rule_AlertEdit = _Rule_AlertEdit;
         }
         */
        //MealsList.Factory _MealsList;

        private IDataPortal<MealsEdit> _dataPortaEdit;

        MealsList.Factory _MealsList;

        private IDataPortal<MealsList> _dataPortalList;

        public MealsController( IDataPortal<MealsEdit> dataPortalEdit, IDataPortal<MealsList> dataPortalList, MealsList.Factory MealsList)
        {
            _dataPortaEdit = dataPortalEdit;
            _dataPortalList = dataPortalList;
            _MealsList = MealsList;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] MealsDto item)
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

        [HttpGet]
        public async Task<IActionResult> GetFoodItems()
        {
            
            var obj = await _dataPortalList.FetchAsync(null);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFoodItems(int Id)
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

        [HttpPut("{id}")]
        public async Task<IActionResult> ModifyOrInsert(int id, [FromBody] MealsDto item)
        {
            if (item == null || id <= 0)
            {
                return BadRequest();
            }
            else
            {
                Rule.Library.MealsEdit data;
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
        private static void AssignValues(MealsDto item, MealsEdit data)
        {
            data.Name = item.Name;
            data.Description = item.Description;
            data.Created_by = item.Created_by;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Active = item.Active;
            data.Calories = item.Calories;
            data.Catagory_id = item.Catagory_id;
            data.Deleted = item.Deleted;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return BadRequest();
            }
            var model = _dataPortaEdit.DeleteAsync(id);

            if (model == null)
            {
                return NotFound();
            }
            return Ok(id);
        }


    }
}