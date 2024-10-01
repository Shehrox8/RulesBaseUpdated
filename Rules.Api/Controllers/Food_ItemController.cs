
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
    public class Food_ItemController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private Rule_AlertEdit Rule_AlertEdit;

        /* public AccommodationAgreementController(Rule_AlertEdit _Rule_AlertEdit)
         {
             Rule_AlertEdit = _Rule_AlertEdit;
         }
         */
        //Food_ItemList.Factory _Food_ItemList;

        private IDataPortal<Food_ItemEdit> _dataPortaEdit;

        private readonly Food_ItemList.Factory _Food_ItemList;
        private readonly Food_ItemEdit.Factory _Food_ItemEdit;

        private IDataPortal<Food_ItemList> _dataPortalList;

        public Food_ItemController(IDataPortal<Food_ItemEdit> dataPortalEdit, IDataPortal<Food_ItemList> dataPortalList,
            Food_ItemList.Factory Food_ItemList, Food_ItemEdit.Factory fooditemEdit)
        {
            _dataPortaEdit = dataPortalEdit;
            _dataPortalList = dataPortalList;
            _Food_ItemList = Food_ItemList;
            _Food_ItemEdit = fooditemEdit;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] Food_ItemDto item)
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
        [HttpGet("{pageSize}/{currentPage}")]
        public async Task<IActionResult> GetPaginated(int pageSize, int currentPage)
        {
            if(pageSize == 0 || currentPage == 0)
            {
                return NotFound();
            }
            var obj = await _dataPortalList.FetchAsync(null, pageSize, currentPage);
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
        public async Task<IActionResult> ModifyOrInsert(int id, [FromBody] Food_ItemDto item)
        {
            if (item == null || id <= 0)
            {
                return BadRequest();
            }
            else
            {
                Rule.Library.Food_ItemEdit data;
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
        private static void AssignValues(Food_ItemDto item, Food_ItemEdit data)
        {
            data.Name = item.Name;
            data.Description = item.Description;
            data.Standard_Quantity = item.Standard_Quantity;
            data.Standard_Unit = item.Standard_Unit;
            data.User_Friendly_Quantity = item.User_Friendly_Quantity;
            data.User_Friendly_Unit = item.User_Friendly_Unit;
            data.Active = item.Active;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Standard_Unit_Id = item.Standard_Unit_Id;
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
        [HttpGet("GetForName/{Name}")]
        public async Task<IActionResult> GetForName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return BadRequest();
            }
            var obj = await _dataPortalList.FetchAsync(name,0,0);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }
        [HttpGet("GetForName/{name}/{pageSize}/{currentPage}")]
        public async Task<IActionResult> GetForuserIdPaginated(string name, int pageSize, int currentPage)
        {
            if (string.IsNullOrEmpty(name) || pageSize == 0 && currentPage == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortalList.FetchAsync(name, pageSize, currentPage);
            if (obj == null)
            {
                return NotFound();
            }
          
            return Ok(obj);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return BadRequest();
            }
            //var Event = GetComm_Unit_yEventForEventId(id);
            //if (Event == null)
            // {
            //     return NotFound();
            // }

            // itemSelectedForDeletion = -1;
            var model = await _Food_ItemEdit.DeleteFood_ItemAsync(id);
            // var model = await Comm_Unit_y.LibraryEventEdit.DeleteComm_Unit_yEventAsync(id);
            //  var model = await Comm_Unit_y.LibraryEventEdit.ExistsAsync(id);

            // if (model == false)
            if (model == null)
            {
                return NotFound();
            }
            return Ok(id);
        }
    }
}