
//using Rule.Library;

////using Rule.Services;
//using Microsoft.AspNetCore.Mvc;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Rule.Dal;
//using Csla;

//namespace RuleAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class Nutrition_FactsController : Controller//Csla.Server.Hosts.HttpPortalController
//    {
//        //  private Rule_AlertEdit Rule_AlertEdit;

//        /* public AccommodationAgreementController(Rule_AlertEdit _Rule_AlertEdit)
//         {
//             Rule_AlertEdit = _Rule_AlertEdit;
//         }
//         */
//        //Nutrition_FactsList.Factory _Nutrition_FactsList;

//        private IDataPortal<Nutrition_FactsEdit> _dataPortaEdit;

//        Nutrition_FactsList.Factory _Nutrition_FactsList;

//        private IDataPortal<Nutrition_FactsList> _dataPortalList;

//        public Nutrition_FactsController( IDataPortal<Nutrition_FactsEdit> dataPortalEdit, 
//            IDataPortal<Nutrition_FactsList> dataPortalList, Nutrition_FactsList.Factory Nutrition_FactsList)
//        {
//            _dataPortaEdit = dataPortalEdit;
//            _dataPortalList = dataPortalList;
//            _Nutrition_FactsList = Nutrition_FactsList;
//        }

//        [HttpPost]
//        public async Task<IActionResult> Save([FromBody] Nutrition_FactsDto item)
//        {
//            if (item == null)
//            {
//                return BadRequest();
//            }
//            else
//            {
//                var data = await _dataPortaEdit.CreateAsync();

//                AssignValues(item, data);

//                var obj = await data.SaveAsync();
//                if (obj == null)
//                {
//                    return NotFound();
//                }
//                else
//                    return Ok(obj);
//            }
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetNutrition_Facts()
//        {
            
//            var obj = await _dataPortalList.FetchAsync(null);
//            if (obj == null)
//            {
//                return NotFound();
//            }
//            return Ok(obj);
//        }

//        [HttpGet("{id}")]
//        public async Task<IActionResult> GetNutrition_Facts(int Id)
//        {
//            if (Id == 0)
//            {
//                return BadRequest();
//            }
//            var obj = await _dataPortaEdit.FetchAsync(Id);
//            if (obj == null)
//            {
//                return NotFound();
//            }
//            return Ok(obj);
//        }

//        [HttpGet("[action]/{foodid}")]
//        public async Task<IActionResult> GetNutrition_FactsByFoodId(int foodId)
//        {
//            if (foodId == 0)
//            {
//                return BadRequest();
//            }
//            var obj = await _dataPortalList.FetchAsync(foodId);
//            if (obj == null)
//            {
//                return NotFound();
//            }
//            return Ok(obj);
//        }

//        [HttpPut("{id}")]
//        public async Task<IActionResult> ModifyOrInsert(int id, [FromBody] Nutrition_FactsDto item)
//        {
//            if (item == null || id <= 0)
//            {
//                return BadRequest();
//            }
//            else
//            {
//                Rule.Library.Nutrition_FactsEdit data;
//                try
//                {
//                    data = await _dataPortaEdit.FetchAsync(id);
//                }
//                catch (Exception ex)
//                {
//                    // Console.WriteLine(ex.Message);
//                    data = null;
//                }
//                if (data != null)
//                {
//                    AssignValues(item, data);
//                    var obj = await data.SaveAsync();

//                    if (obj == null)
//                    {
//                        return NotFound();
//                    }
//                    else
//                        return Ok(obj);
//                }
//                else
//                {
//                    var dataNew = await _dataPortaEdit.CreateAsync();
//                    AssignValues(item, dataNew);
//                    var obj = await dataNew.SaveAsync();

//                    if (obj == null)
//                    {
//                        return NotFound();
//                    }
//                    else
//                        return Ok(obj);
//                }
//            }
//        }
//        private static void AssignValues(Nutrition_FactsDto item, Nutrition_FactsEdit data)
//        {
//            data.Created_by = item.Created_by;
//            data.Updated_by = item.Updated_by;
//            data.Updated_dt = item.Updated_dt;
//            data.Calories = item.Calories;
//            data.Food_id = item.Food_id;
//            data.Carbs = item.Carbs;
//            data.Calcium = item.Calcium;
//            data.Cholesterol = item.Cholesterol;
//            data.Dietary_Fiber = item.Dietary_Fiber;
//            data.Saturated_Fat = item.Saturated_Fat;
//            data.Polyunsaturated_Fat = item.Polyunsaturated_Fat;
//            data.Monounsaturated_Fat = item.Monounsaturated_Fat;
//            data.Trans_Fat = item.Trans_Fat;
//            data.Total_Fat = item.Total_Fat;
//            data.Iron = item.Iron;
//            data.Potassium = item.Potassium;
//            data.Protein = item.Protein;
//            data.Sugars = item.Sugars;
//            data.Sodium = item.Sodium;
//            data.VitaminA = item.VitaminA;
//            data.VitaminC = item.VitaminC;
//        }

//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            if (id == 0)
//            {
//                return BadRequest();
//            }
//            var model = _dataPortaEdit.DeleteAsync(id);

//            if (model == null)
//            {
//                return NotFound();
//            }
//            return Ok(id);
//        }


//    }
//}