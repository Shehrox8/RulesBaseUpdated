
using Rule.Library;

//using Rule.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Rule.Dal;
using Csla;
using Csla.Server;

namespace RuleAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Meal_FoodItemsController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private Rule_AlertEdit Rule_AlertEdit;

        /* public AccommodationAgreementController(Rule_AlertEdit _Rule_AlertEdit)
         {
             Rule_AlertEdit = _Rule_AlertEdit;
         }
         */
        //Meal_FoodItemsList.Factory _Meal_FoodItemsList;

        private IDataPortal<Meal_FoodItemsEdit> _dataPortaEdit;

        Meal_FoodItemsList.Factory _Meal_FoodItemsList;

        private IDataPortal<Meal_FoodItemsList> _dataPortalList;

        public Meal_FoodItemsController( IDataPortal<Meal_FoodItemsEdit> dataPortalEdit, IDataPortal<Meal_FoodItemsList> dataPortalList, Meal_FoodItemsList.Factory Meal_FoodItemsList)
        {
            _dataPortaEdit = dataPortalEdit;
            _dataPortalList = dataPortalList;
            _Meal_FoodItemsList = Meal_FoodItemsList;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] Meal_FoodItemsDto item)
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
        public async Task<IActionResult> GetMealFoodItems()
        {
            
            var obj = await _dataPortalList.FetchAsync();
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMealFoodItems(int Id)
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

        [HttpGet("GetByMeal/{mealId}")]
        public async Task<IActionResult> GetMealByMealId(int mealId)
        {
            if (mealId == 0)
            {
                return BadRequest();
            }

            var obj = await _dataPortalList.FetchAsync(mealId, 0);

            if (obj == null)
            {
                return NotFound();
            }

            return Ok(obj);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ModifyOrInsert(int id, [FromBody] Meal_FoodItemsDto item)
        {
            if (item == null || id <= 0)
            {
                return BadRequest();
            }
            else
            {
                Rule.Library.Meal_FoodItemsEdit data;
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
        private static void AssignValues(Meal_FoodItemsDto item, Meal_FoodItemsEdit data)
        {
            data.Meal_id = item.Meal_id;
            data.FoodItem_id = item.FoodItem_id;
            data.Serving_Size = item.Serving_Size;
            data.Serving_Unit = item.Serving_Unit;
            data.Sequence_no = item.Sequence_no;
            data.Calories = item.Calories;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Serving_Unit_Id = item.Serving_Unit_Id;
            data.Calcium = item.Calcium;
            data.Calcium_Unit_Id = item.Calcium_Unit_Id;
            data.Calories = item.Calories;
            data.Calories_Unit_Id = item.Calories_Unit_Id;
            data.Carbs = item.Carbs;
            data.Carb_Unit_Id = item.Carb_Unit_Id;
            data.Cholesterol = item.Cholesterol;
            data.Cholesterol_Unit_Id = item.Cholesterol_Unit_Id;
            data.VitaminC = item.VitaminC;
            data.VitaminA = item.VitaminA;
            data.VitaminA_Unit_Id = item.VitaminA_Unit_Id;
            data.Dietary_Fiber = item.Dietary_Fiber;
            data.Dietary_Fiber_Unit_Id = item.Dietary_Fiber_Unit_Id;
            data.Iron = item.Iron;
            data.Iron_Unit_Id = item.Iron_Unit_Id;
            data.Monounsaturated_Fat_Unit_Id = item.Monounsaturated_Fat_Unit_Id;
            data.Monounsaturated_Fat = item.Monounsaturated_Fat;
            data.Polyunsaturated_Fat = item.Polyunsaturated_Fat;
            data.Polyunsaturated_Fat_Unit_Id = item.Polyunsaturated_Fat_Unit_Id;
            data.Potassium = item.Potassium;
            data.Potassium_Unit_Id = item.Potassium_Unit_Id;
            data.Protein = item.Protein;
            data.Protein_Unit_Id = item.Protein_Unit_Id;
            data.Saturated_Fat = item.Saturated_Fat;
            data.Saturated_Fat_Unit_Id = item.Saturated_Fat_Unit_Id;
            data.Sodium = item.Sodium;
            data.Sodium_Unit_Id = item.Sodium_Unit_Id;
            data.Sugars = item.Sugars;
            data.Sugars_Unit_Id = item.Sugars_Unit_Id;
            data.Total_Fat = item.Total_Fat;
            data.Total_Fat_Unit_Id = item.Total_Fat_Unit_Id;
            data.Trans_Fat = item.Trans_Fat;
            data.Trans_Fat_Unit_Id = item.Trans_Fat_Unit_Id;
            data.VitaminC_Unit_Id = item.VitaminC_Unit_Id;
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