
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
    public class Diet_Plan_MealsController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private Rule_AlertEdit Rule_AlertEdit;

        /* public AccommodationAgreementController(Rule_AlertEdit _Rule_AlertEdit)
         {
             Rule_AlertEdit = _Rule_AlertEdit;
         }
         */
        //Diet_Plan_MealsList.Factory _Diet_Plan_MealsList;

        private IDataPortal<Diet_Plan_MealsEdit> _dataPortaEdit;

        Diet_Plan_MealsList.Factory _Diet_Plan_MealsList;

        private IDataPortal<Diet_Plan_MealsList> _dataPortalList;

        public Diet_Plan_MealsController( IDataPortal<Diet_Plan_MealsEdit> dataPortalEdit, IDataPortal<Diet_Plan_MealsList> dataPortalList, Diet_Plan_MealsList.Factory Diet_Plan_MealsList)
        {
            _dataPortaEdit = dataPortalEdit;
            _dataPortalList = dataPortalList;
            _Diet_Plan_MealsList = Diet_Plan_MealsList;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] Diet_Plan_MealsDto item)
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
        public async Task<IActionResult> GetDietPlanMeals()
        {
            
            var obj = await _dataPortalList.FetchAsync();
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("{DietPlanId}/{MealId}/{TimeId}/{DayId}")]
        public async Task<IActionResult> GetDietPlanMeals(int DietPlanId, int MealId, int TimeId, int DayId)
        {
            if (DietPlanId == 0 || MealId == 0 || TimeId == 0 || DayId == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortaEdit.FetchAsync(DietPlanId, MealId, TimeId, DayId);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }


        [HttpGet("GetByDietPlan/{dietplanId}")]
        public async Task<IActionResult> GetMealByMealId(int dietplanId)
        {
            if (dietplanId == 0)
            {
                return BadRequest();
            }

            var obj = await _dataPortalList.FetchAsync(dietplanId, 0, 0, 0);

            if (obj == null)
            {
                return NotFound();
            }

            return Ok(obj);
        }

        [HttpPut("{DietPlanId}/{MealId}/{TimeId}/{DayId}")]
        public async Task<IActionResult> ModifyOrInsert(int DietPlanId, int MealId, int TimeId, int DayId, [FromBody] Diet_Plan_MealsDto item)
        {
            if (item == null || DietPlanId == 0 || MealId == 0 || TimeId == 0 || DayId == 0)
            {
                return BadRequest();
            }
            else
            {
                Rule.Library.Diet_Plan_MealsEdit data;
                try
                {
                    data = await _dataPortaEdit.FetchAsync(DietPlanId, MealId, TimeId, DayId);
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
        private static void AssignValues(Diet_Plan_MealsDto item, Diet_Plan_MealsEdit data)
        {
            data.Created_by = item.Created_by;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Sequence_no = item.Sequence_no;
            data.Calories = item.Calories;
            data.Meal_id = item.Meal_id;
            data.Day_id = item.Day_id;
            data.Time_id = item.Time_id;
            data.Diet_Plan_id = item.Diet_Plan_id;
        }

        [HttpDelete("{DietPlanId}/{MealId}/{TimeId}/{DayId}")]
        public async Task<IActionResult> Delete(int DietPlanId, int MealId, int TimeId, int DayId)
        {
            if (DietPlanId == 0 || MealId == 0 || TimeId == 0 || DayId == 0)
            {
                return BadRequest();
            }
            var model = _dataPortaEdit.DeleteAsync(DietPlanId,MealId,TimeId,DayId);

            if (model == null)
            {
                return NotFound();
            }
            return Ok("Successfully deleted the diet plan meal.");
        }


    }
}