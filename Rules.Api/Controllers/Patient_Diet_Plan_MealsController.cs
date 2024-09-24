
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
    public class Patient_Diet_Plan_MealsController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private Patient_Diet_Plan_MealsEdit Patient_Diet_Plan_MealsEdit;

        /* public AccommodationAgreementController(Patient_Diet_Plan_MealsEdit _Patient_Diet_Plan_MealsEdit)
         {
             Patient_Diet_Plan_MealsEdit = _Patient_Diet_Plan_MealsEdit;
         }
         */
        Patient_Diet_Plan_MealsList.Factory _Patient_Diet_Plan_MealsList;

        private IDataPortal<Patient_Diet_Plan_MealsEdit> _dataPortalEdit;

        public Patient_Diet_Plan_MealsController( IDataPortal<Patient_Diet_Plan_MealsEdit> dataPortalEdit, 
            Patient_Diet_Plan_MealsList.Factory Patient_Diet_Plan_MealsList)
        { 
            _dataPortalEdit = dataPortalEdit;
            _Patient_Diet_Plan_MealsList = Patient_Diet_Plan_MealsList;
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> ModifyOrInsert(int id, [FromBody] Patient_Diet_Plan_MealsDto item)
        {
            if (item == null || id <= 0)
            {
                return BadRequest();
            }
            else
            {
                Rule.Library.Patient_Diet_Plan_MealsEdit data;
                try
                {
                    data = await _dataPortalEdit.FetchAsync(id);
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
                    var dataNew = await _dataPortalEdit.CreateAsync();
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

        private static void AssignValues(Patient_Diet_Plan_MealsDto item, Patient_Diet_Plan_MealsEdit data)
        {
            data.Meal_id = item.Meal_id;
            data.Food_Item_id = item.Food_Item_id;
            data.Patient_Diet_Plan_id = item.Patient_Diet_Plan_id;
            data.Day_id = item.Day_id;
            data.Time_id = item.Time_Id;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Serving_Size = item.Serving_Size;
            data.Serving_Unit = item.Serving_Unit;
            data.Sequence_No = item.Sequence_No;
        }
        //[HttpGet]
        //public IActionResult GetPatient_Diet_Plan_Mealss()
        //{
        //    var _Patient_Diet_Plan_Meals = _dataPortalList.Fetch(0,0);

        //    return Ok(_Patient_Diet_Plan_Meals);

        //}

    }
}