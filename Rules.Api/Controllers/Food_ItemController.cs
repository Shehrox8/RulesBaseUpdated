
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
        [HttpGet("GetFoodItemsById/{id}")]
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
            data.Nutritions = item.Nutritions;
            //data.Nutritions.Calcium = item.Nutritions.Calcium;
            //data.Nutritions.Calcium_Unit_Id = item.Nutritions.Calcium_Unit_Id;
            //data.Nutritions.Calories = item.Nutritions.Calories;
            //data.Nutritions.Calories_Unit_Id = item.Nutritions.Calories_Unit_Id;
            //data.Nutritions.Carbs = item.Nutritions.Carbs;
            //data.Nutritions.Carb_Unit_Id = item.Nutritions.Carb_Unit_Id;
            //data.Nutritions.Cholesterol = item.Nutritions.Cholesterol;
            //data.Nutritions.Cholesterol_Unit_Id = item.Nutritions.Cholesterol_Unit_Id;
            //data.Nutritions.VitaminC = item.Nutritions.VitaminC;
            //data.Nutritions.VitaminA = item.Nutritions.VitaminA;
            //data.Nutritions.VitaminA_Unit_Id = item.Nutritions.VitaminA_Unit_Id;
            //data.Nutritions.Dietary_Fiber = item.Nutritions.Dietary_Fiber;
            //data.Nutritions.Dietary_Fiber_Unit_Id = item.Nutritions.Dietary_Fiber_Unit_Id;
            //data.Nutritions.Iron = item.Nutritions.Iron;
            //data.Nutritions.Iron_Unit_Id = item.Nutritions.Iron_Unit_Id;
            //data.Nutritions.Monounsaturated_Fat_Unit_Id = item.Nutritions.Monounsaturated_Fat_Unit_Id;
            //data.Nutritions.Monounsaturated_Fat = item.Nutritions.Monounsaturated_Fat;
            //data.Nutritions.Polyunsaturated_Fat = item.Nutritions.Polyunsaturated_Fat;
            //data.Nutritions.Polyunsaturated_Fat_Unit_Id = item.Nutritions.Polyunsaturated_Fat_Unit_Id;
            //data.Nutritions.Potassium = item.Nutritions.Potassium;
            //data.Nutritions.Potassium_Unit_Id = item.Nutritions.Potassium_Unit_Id;
            //data.Nutritions.Protein = item.Nutritions.Protein;
            //data.Nutritions.Protein_Unit_Id = item.Nutritions.Protein_Unit_Id;
            //data.Nutritions.Saturated_Fat = item.Nutritions.Saturated_Fat;
            //data.Nutritions.Saturated_Fat_Unit_Id = item.Nutritions.Saturated_Fat_Unit_Id;
            //data.Nutritions.Sodium = item.Nutritions.Sodium;
            //data.Nutritions.Sodium_Unit_Id = item.Nutritions.Sodium_Unit_Id;
            //data.Nutritions.Sugars = item.Nutritions.Sugars;
            //data.Nutritions.Sugars_Unit_Id = item.Nutritions.Sugars_Unit_Id;
            //data.Nutritions.Total_Fat = item.Nutritions.Total_Fat;
            //data.Nutritions.Total_Fat_Unit_Id = item.Nutritions.Total_Fat_Unit_Id;
            //data.Nutritions.Trans_Fat = item.Nutritions.Trans_Fat;
            //data.Nutritions.Trans_Fat_Unit_Id = item.Nutritions.Trans_Fat_Unit_Id;
            //data.Nutritions.VitaminC_Unit_Id = item.Nutritions.VitaminC_Unit_Id;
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