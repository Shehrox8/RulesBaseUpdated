using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Food_ItemDal : IFood_ItemDal
    {
        /*  private static readonly List<Food_ItemData> Food_Item = new List<Food_ItemData>
            {
              new Food_ItemData { Food_Itemname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Food_ItemData { Food_Itemname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;


        public Food_ItemDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Food_ItemDto> Fetch()
        {
            var result = from r in db.Food_Item
                         //where r.Active == 1
                         select new Food_ItemDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Standard_Quantity = r.Standard_Quantity,
                             Standard_Unit = r.Standard_Unit,
                             User_Friendly_Quantity = r.User_Friendly_Quantity,
                             User_Friendly_Unit = r.User_Friendly_Unit,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Standard_Unit_Id = r.Standard_Unit_Id,
                             Category_Id = r.Category_Id,
                             Nutritions = new Nutrition_FactsDto
                             {
                                 Calcium = r.Calcium,
                                 Calcium_Unit_Id = r.Calcium_Unit_Id,
                                 Calories = r.Calories,
                                 Calories_Unit_Id = r.Calories_Unit_Id,
                                 Carbs = r.Carbs,
                                 Carb_Unit_Id = r.Carb_Unit_Id,
                                 Cholesterol = r.Cholesterol,
                                 Cholesterol_Unit_Id = r.Cholesterol_Unit_Id,
                                 VitaminC = r.VitaminC,
                                 VitaminA = r.VitaminA,
                                 VitaminA_Unit_Id = r.VitaminA_Unit_Id,
                                 Dietary_Fiber = r.Dietary_Fiber,
                                 Dietary_Fiber_Unit_Id = r.Dietary_Fiber_Unit_Id,
                                 Iron = r.Iron,
                                 Iron_Unit_Id = r.Iron_Unit_Id,
                                 Monounsaturated_Fat_Unit_Id = r.Monounsaturated_Fat_Unit_Id,
                                 Monounsaturated_Fat = r.Monounsaturated_Fat,
                                 Polyunsaturated_Fat = r.Polyunsaturated_Fat,
                                 Polyunsaturated_Fat_Unit_Id = r.Polyunsaturated_Fat_Unit_Id,
                                 Potassium = r.Potassium,
                                 Potassium_Unit_Id = r.Potassium_Unit_Id,
                                 Protein = r.Protein,
                                 Protein_Unit_Id = r.Protein_Unit_Id,
                                 Saturated_Fat = r.Saturated_Fat,
                                 Saturated_Fat_Unit_Id = r.Saturated_Fat_Unit_Id,
                                 Sodium = r.Sodium,
                                 Sodium_Unit_Id = r.Sodium_Unit_Id,
                                 Sugars = r.Sugars,
                                 Sugars_Unit_Id = r.Sugars_Unit_Id,
                                 Total_Fat = r.Total_Fat,
                                 Total_Fat_Unit_Id = r.Total_Fat_Unit_Id,
                                 Trans_Fat = r.Trans_Fat,
                                 Trans_Fat_Unit_Id = r.Trans_Fat_Unit_Id,
                                 VitaminC_Unit_Id = r.VitaminC_Unit_Id,
                             }
                         };

            return result.ToList();
        }
        public List<Food_ItemDto> FetchPaginated(int pageSize, int currentPage, ref int totalCount)
        {
            int StartIndex = (currentPage - 1) * pageSize;
            var result = from r in db.Food_Item
                         where r.Active == true
                         select new Food_ItemDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Standard_Quantity = r.Standard_Quantity,
                             Standard_Unit = r.Standard_Unit,
                             User_Friendly_Quantity = r.User_Friendly_Quantity,
                             User_Friendly_Unit = r.User_Friendly_Unit,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Standard_Unit_Id = r.Standard_Unit_Id,
                             Category_Id = r.Category_Id,
                             Nutritions = new Nutrition_FactsDto
                             {
                                 Calcium = r.Calcium,
                                 Calcium_Unit_Id = r.Calcium_Unit_Id,
                                 Calories = r.Calories,
                                 Calories_Unit_Id = r.Calories_Unit_Id,
                                 Carbs = r.Carbs,
                                 Carb_Unit_Id = r.Carb_Unit_Id,
                                 Cholesterol = r.Cholesterol,
                                 Cholesterol_Unit_Id = r.Cholesterol_Unit_Id,
                                 VitaminC = r.VitaminC,
                                 VitaminA = r.VitaminA,
                                 VitaminA_Unit_Id = r.VitaminA_Unit_Id,
                                 Dietary_Fiber = r.Dietary_Fiber,
                                 Dietary_Fiber_Unit_Id = r.Dietary_Fiber_Unit_Id,
                                 Iron = r.Iron,
                                 Iron_Unit_Id = r.Iron_Unit_Id,
                                 Monounsaturated_Fat_Unit_Id = r.Monounsaturated_Fat_Unit_Id,
                                 Monounsaturated_Fat = r.Monounsaturated_Fat,
                                 Polyunsaturated_Fat = r.Polyunsaturated_Fat,
                                 Polyunsaturated_Fat_Unit_Id = r.Polyunsaturated_Fat_Unit_Id,
                                 Potassium = r.Potassium,
                                 Potassium_Unit_Id = r.Potassium_Unit_Id,
                                 Protein = r.Protein,
                                 Protein_Unit_Id = r.Protein_Unit_Id,
                                 Saturated_Fat = r.Saturated_Fat,
                                 Saturated_Fat_Unit_Id = r.Saturated_Fat_Unit_Id,
                                 Sodium = r.Sodium,
                                 Sodium_Unit_Id = r.Sodium_Unit_Id,
                                 Sugars = r.Sugars,
                                 Sugars_Unit_Id = r.Sugars_Unit_Id,
                                 Total_Fat = r.Total_Fat,
                                 Total_Fat_Unit_Id = r.Total_Fat_Unit_Id,
                                 Trans_Fat = r.Trans_Fat,
                                 Trans_Fat_Unit_Id = r.Trans_Fat_Unit_Id,
                                 VitaminC_Unit_Id = r.VitaminC_Unit_Id,
                             }

                         };
            totalCount = result.Count();
            return result.Skip(StartIndex).Take(pageSize).ToList();
        }

        public Food_ItemDto Fetch(int id)
        {
            var result = (from r in db.Food_Item
                          where r.Id == id
                          select new Food_ItemDto
                          {
                              Id = r.Id,
                              Name = r.Name,
                              Description = r.Description,
                              Standard_Quantity = r.Standard_Quantity,
                              Standard_Unit = r.Standard_Unit,
                              User_Friendly_Quantity = r.User_Friendly_Quantity,
                              User_Friendly_Unit = r.User_Friendly_Unit,
                              Active = r.Active,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Standard_Unit_Id = r.Standard_Unit_Id,
                              Category_Id = r.Category_Id,
                              Nutritions = new Nutrition_FactsDto
                              {
                                  Calcium = r.Calcium,
                                  Calcium_Unit_Id = r.Calcium_Unit_Id,
                                  Calories = r.Calories,
                                  Calories_Unit_Id = r.Calories_Unit_Id,
                                  Carbs = r.Carbs,
                                  Carb_Unit_Id = r.Carb_Unit_Id,
                                  Cholesterol = r.Cholesterol,
                                  Cholesterol_Unit_Id = r.Cholesterol_Unit_Id,
                                  VitaminC = r.VitaminC,
                                  VitaminA = r.VitaminA,
                                  VitaminA_Unit_Id = r.VitaminA_Unit_Id,
                                  Dietary_Fiber = r.Dietary_Fiber,
                                  Dietary_Fiber_Unit_Id = r.Dietary_Fiber_Unit_Id,
                                  Iron = r.Iron,
                                  Iron_Unit_Id = r.Iron_Unit_Id,
                                  Monounsaturated_Fat_Unit_Id = r.Monounsaturated_Fat_Unit_Id,
                                  Monounsaturated_Fat = r.Monounsaturated_Fat,
                                  Polyunsaturated_Fat = r.Polyunsaturated_Fat,
                                  Polyunsaturated_Fat_Unit_Id = r.Polyunsaturated_Fat_Unit_Id,
                                  Potassium = r.Potassium,
                                  Potassium_Unit_Id = r.Potassium_Unit_Id,
                                  Protein = r.Protein,
                                  Protein_Unit_Id = r.Protein_Unit_Id,
                                  Saturated_Fat = r.Saturated_Fat,
                                  Saturated_Fat_Unit_Id = r.Saturated_Fat_Unit_Id,
                                  Sodium = r.Sodium,
                                  Sodium_Unit_Id = r.Sodium_Unit_Id,
                                  Sugars = r.Sugars,
                                  Sugars_Unit_Id = r.Sugars_Unit_Id,
                                  Total_Fat = r.Total_Fat,
                                  Total_Fat_Unit_Id = r.Total_Fat_Unit_Id,
                                  Trans_Fat = r.Trans_Fat,
                                  Trans_Fat_Unit_Id = r.Trans_Fat_Unit_Id,
                                  VitaminC_Unit_Id = r.VitaminC_Unit_Id,
                              }

                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Food_Item");
            return result;
        }

        public Food_ItemDto FetchCalories(int id)
        {
            var result = (from r in db.Food_Item
                          where r.Id == id
                          select new Food_ItemDto
                          {
                              Id = r.Id,
                              Name = r.Name,
                              Description = r.Description,
                              Standard_Quantity = r.Standard_Quantity,
                              Standard_Unit = r.Standard_Unit,
                              User_Friendly_Quantity = r.User_Friendly_Quantity,
                              User_Friendly_Unit = r.User_Friendly_Unit,
                              Active = r.Active,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Standard_Unit_Id = r.Standard_Unit_Id,
                              Category_Id = r.Category_Id,
                              Nutritions = new Nutrition_FactsDto
                              {
                                  Calcium = r.Calcium,
                                  Calcium_Unit_Id = r.Calcium_Unit_Id,
                                  Calories = r.Calories,
                                  Calories_Unit_Id = r.Calories_Unit_Id,
                                  Carbs = r.Carbs,
                                  Carb_Unit_Id = r.Carb_Unit_Id,
                                  Cholesterol = r.Cholesterol,
                                  Cholesterol_Unit_Id = r.Cholesterol_Unit_Id,
                                  VitaminC = r.VitaminC,
                                  VitaminA = r.VitaminA,
                                  VitaminA_Unit_Id = r.VitaminA_Unit_Id,
                                  Dietary_Fiber = r.Dietary_Fiber,
                                  Dietary_Fiber_Unit_Id = r.Dietary_Fiber_Unit_Id,
                                  Iron = r.Iron,
                                  Iron_Unit_Id = r.Iron_Unit_Id,
                                  Monounsaturated_Fat_Unit_Id = r.Monounsaturated_Fat_Unit_Id,
                                  Monounsaturated_Fat = r.Monounsaturated_Fat,
                                  Polyunsaturated_Fat = r.Polyunsaturated_Fat,
                                  Polyunsaturated_Fat_Unit_Id = r.Polyunsaturated_Fat_Unit_Id,
                                  Potassium = r.Potassium,
                                  Potassium_Unit_Id = r.Potassium_Unit_Id,
                                  Protein = r.Protein,
                                  Protein_Unit_Id = r.Protein_Unit_Id,
                                  Saturated_Fat = r.Saturated_Fat,
                                  Saturated_Fat_Unit_Id = r.Saturated_Fat_Unit_Id,
                                  Sodium = r.Sodium,
                                  Sodium_Unit_Id = r.Sodium_Unit_Id,
                                  Sugars = r.Sugars,
                                  Sugars_Unit_Id = r.Sugars_Unit_Id,
                                  Total_Fat = r.Total_Fat,
                                  Total_Fat_Unit_Id = r.Total_Fat_Unit_Id,
                                  Trans_Fat = r.Trans_Fat,
                                  Trans_Fat_Unit_Id = r.Trans_Fat_Unit_Id,
                                  VitaminC_Unit_Id = r.VitaminC_Unit_Id,
                              }
                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Food_Item");
            return result;
        }

        public List<Food_ItemDto> FetchForName(string Name)
        {
            var result = from r in db.Food_Item
                         where r.Name.Contains(Name) && r.Active == true
                         select new Food_ItemDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Standard_Quantity = r.Standard_Quantity,
                             Standard_Unit = r.Standard_Unit,
                             User_Friendly_Quantity = r.User_Friendly_Quantity,
                             User_Friendly_Unit = r.User_Friendly_Unit,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Standard_Unit_Id = r.Standard_Unit_Id,
                             Category_Id = r.Category_Id,
                             Nutritions = new Nutrition_FactsDto
                             {
                                 Calcium = r.Calcium,
                                 Calcium_Unit_Id = r.Calcium_Unit_Id,
                                 Calories = r.Calories,
                                 Calories_Unit_Id = r.Calories_Unit_Id,
                                 Carbs = r.Carbs,
                                 Carb_Unit_Id = r.Carb_Unit_Id,
                                 Cholesterol = r.Cholesterol,
                                 Cholesterol_Unit_Id = r.Cholesterol_Unit_Id,
                                 VitaminC = r.VitaminC,
                                 VitaminA = r.VitaminA,
                                 VitaminA_Unit_Id = r.VitaminA_Unit_Id,
                                 Dietary_Fiber = r.Dietary_Fiber,
                                 Dietary_Fiber_Unit_Id = r.Dietary_Fiber_Unit_Id,
                                 Iron = r.Iron,
                                 Iron_Unit_Id = r.Iron_Unit_Id,
                                 Monounsaturated_Fat_Unit_Id = r.Monounsaturated_Fat_Unit_Id,
                                 Monounsaturated_Fat = r.Monounsaturated_Fat,
                                 Polyunsaturated_Fat = r.Polyunsaturated_Fat,
                                 Polyunsaturated_Fat_Unit_Id = r.Polyunsaturated_Fat_Unit_Id,
                                 Potassium = r.Potassium,
                                 Potassium_Unit_Id = r.Potassium_Unit_Id,
                                 Protein = r.Protein,
                                 Protein_Unit_Id = r.Protein_Unit_Id,
                                 Saturated_Fat = r.Saturated_Fat,
                                 Saturated_Fat_Unit_Id = r.Saturated_Fat_Unit_Id,
                                 Sodium = r.Sodium,
                                 Sodium_Unit_Id = r.Sodium_Unit_Id,
                                 Sugars = r.Sugars,
                                 Sugars_Unit_Id = r.Sugars_Unit_Id,
                                 Total_Fat = r.Total_Fat,
                                 Total_Fat_Unit_Id = r.Total_Fat_Unit_Id,
                                 Trans_Fat = r.Trans_Fat,
                                 Trans_Fat_Unit_Id = r.Trans_Fat_Unit_Id,
                                 VitaminC_Unit_Id = r.VitaminC_Unit_Id,
                             }
                         };
            return result.ToList();
        }

        public List<Food_ItemDto> FetchForCategoryId(int CategoryId)
        {
            var result = from r in db.Food_Item
                         where r.Category_Id == CategoryId && r.Active == true
                         select new Food_ItemDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Standard_Quantity = r.Standard_Quantity,
                             Standard_Unit = r.Standard_Unit,
                             User_Friendly_Quantity = r.User_Friendly_Quantity,
                             User_Friendly_Unit = r.User_Friendly_Unit,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Standard_Unit_Id = r.Standard_Unit_Id,
                             Category_Id = r.Category_Id,
                             Nutritions = new Nutrition_FactsDto
                             {
                                 Calcium = r.Calcium,
                                 Calcium_Unit_Id = r.Calcium_Unit_Id,
                                 Calories = r.Calories,
                                 Calories_Unit_Id = r.Calories_Unit_Id,
                                 Carbs = r.Carbs,
                                 Carb_Unit_Id = r.Carb_Unit_Id,
                                 Cholesterol = r.Cholesterol,
                                 Cholesterol_Unit_Id = r.Cholesterol_Unit_Id,
                                 VitaminC = r.VitaminC,
                                 VitaminA = r.VitaminA,
                                 VitaminA_Unit_Id = r.VitaminA_Unit_Id,
                                 Dietary_Fiber = r.Dietary_Fiber,
                                 Dietary_Fiber_Unit_Id = r.Dietary_Fiber_Unit_Id,
                                 Iron = r.Iron,
                                 Iron_Unit_Id = r.Iron_Unit_Id,
                                 Monounsaturated_Fat_Unit_Id = r.Monounsaturated_Fat_Unit_Id,
                                 Monounsaturated_Fat = r.Monounsaturated_Fat,
                                 Polyunsaturated_Fat = r.Polyunsaturated_Fat,
                                 Polyunsaturated_Fat_Unit_Id = r.Polyunsaturated_Fat_Unit_Id,
                                 Potassium = r.Potassium,
                                 Potassium_Unit_Id = r.Potassium_Unit_Id,
                                 Protein = r.Protein,
                                 Protein_Unit_Id = r.Protein_Unit_Id,
                                 Saturated_Fat = r.Saturated_Fat,
                                 Saturated_Fat_Unit_Id = r.Saturated_Fat_Unit_Id,
                                 Sodium = r.Sodium,
                                 Sodium_Unit_Id = r.Sodium_Unit_Id,
                                 Sugars = r.Sugars,
                                 Sugars_Unit_Id = r.Sugars_Unit_Id,
                                 Total_Fat = r.Total_Fat,
                                 Total_Fat_Unit_Id = r.Total_Fat_Unit_Id,
                                 Trans_Fat = r.Trans_Fat,
                                 Trans_Fat_Unit_Id = r.Trans_Fat_Unit_Id,
                                 VitaminC_Unit_Id = r.VitaminC_Unit_Id,
                             }
                         };
            return result.ToList();
        }

        public List<Food_ItemDto> FetchForNamePaginated(string Name, int pageSize, int currentPage, ref int totalCount)
        {
            int StartIndex = (currentPage - 1) * pageSize;
            var result = from r in db.Food_Item
                         where r.Name.Contains(Name)
                         select new Food_ItemDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Standard_Quantity = r.Standard_Quantity,
                             Standard_Unit = r.Standard_Unit,
                             User_Friendly_Quantity = r.User_Friendly_Quantity,
                             User_Friendly_Unit = r.User_Friendly_Unit,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Standard_Unit_Id = r.Standard_Unit_Id,
                             Category_Id = r.Category_Id,
                             Nutritions = new Nutrition_FactsDto
                             {
                                 Calcium = r.Calcium,
                                 Calcium_Unit_Id = r.Calcium_Unit_Id,
                                 Calories = r.Calories,
                                 Calories_Unit_Id = r.Calories_Unit_Id,
                                 Carbs = r.Carbs,
                                 Carb_Unit_Id = r.Carb_Unit_Id,
                                 Cholesterol = r.Cholesterol,
                                 Cholesterol_Unit_Id = r.Cholesterol_Unit_Id,
                                 VitaminC = r.VitaminC,
                                 VitaminA = r.VitaminA,
                                 VitaminA_Unit_Id = r.VitaminA_Unit_Id,
                                 Dietary_Fiber = r.Dietary_Fiber,
                                 Dietary_Fiber_Unit_Id = r.Dietary_Fiber_Unit_Id,
                                 Iron = r.Iron,
                                 Iron_Unit_Id = r.Iron_Unit_Id,
                                 Monounsaturated_Fat_Unit_Id = r.Monounsaturated_Fat_Unit_Id,
                                 Monounsaturated_Fat = r.Monounsaturated_Fat,
                                 Polyunsaturated_Fat = r.Polyunsaturated_Fat,
                                 Polyunsaturated_Fat_Unit_Id = r.Polyunsaturated_Fat_Unit_Id,
                                 Potassium = r.Potassium,
                                 Potassium_Unit_Id = r.Potassium_Unit_Id,
                                 Protein = r.Protein,
                                 Protein_Unit_Id = r.Protein_Unit_Id,
                                 Saturated_Fat = r.Saturated_Fat,
                                 Saturated_Fat_Unit_Id = r.Saturated_Fat_Unit_Id,
                                 Sodium = r.Sodium,
                                 Sodium_Unit_Id = r.Sodium_Unit_Id,
                                 Sugars = r.Sugars,
                                 Sugars_Unit_Id = r.Sugars_Unit_Id,
                                 Total_Fat = r.Total_Fat,
                                 Total_Fat_Unit_Id = r.Total_Fat_Unit_Id,
                                 Trans_Fat = r.Trans_Fat,
                                 Trans_Fat_Unit_Id = r.Trans_Fat_Unit_Id,
                                 VitaminC_Unit_Id = r.VitaminC_Unit_Id,
                             }
                         };
            totalCount = result.Count();
            return result.Skip(StartIndex).Take(pageSize).ToList();
        }

        public bool Exists(int Id)
        {
            var result = (from r in db.Food_Item
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Food_ItemDto item)
        {
            var newItem = new Food_Item
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Standard_Quantity = item.Standard_Quantity,
                Standard_Unit = item.Standard_Unit,
                User_Friendly_Quantity = item.User_Friendly_Quantity,
                User_Friendly_Unit = item.User_Friendly_Unit,
                Active = item.Active,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                Category_Id = item.Category_Id,
                Standard_Unit_Id = item.Standard_Unit_Id,
                Calcium = item.Nutritions.Calcium,
                Calcium_Unit_Id = item.Nutritions.Calcium_Unit_Id,
                Calories = item.Nutritions.Calories,
                Calories_Unit_Id = item.Nutritions.Calories_Unit_Id,
                Carbs = item.Nutritions.Carbs,
                Carb_Unit_Id = item.Nutritions.Carb_Unit_Id,
                Cholesterol = item.Nutritions.Cholesterol,
                Cholesterol_Unit_Id = item.Nutritions.Cholesterol_Unit_Id,
                VitaminC = item.Nutritions.VitaminC,
                VitaminA = item.Nutritions.VitaminA,
                VitaminA_Unit_Id = item.Nutritions.VitaminA_Unit_Id,
                Dietary_Fiber = item.Nutritions.Dietary_Fiber,
                Dietary_Fiber_Unit_Id = item.Nutritions.Dietary_Fiber_Unit_Id,
                Iron = item.Nutritions.Iron,
                Iron_Unit_Id = item.Nutritions.Iron_Unit_Id,
                Monounsaturated_Fat_Unit_Id = item.Nutritions.Monounsaturated_Fat_Unit_Id,
                Monounsaturated_Fat = item.Nutritions.Monounsaturated_Fat,
                Polyunsaturated_Fat = item.Nutritions.Polyunsaturated_Fat,
                Polyunsaturated_Fat_Unit_Id = item.Nutritions.Polyunsaturated_Fat_Unit_Id,
                Potassium = item.Nutritions.Potassium,
                Potassium_Unit_Id = item.Nutritions.Potassium_Unit_Id,
                Protein = item.Nutritions.Protein,
                Protein_Unit_Id = item.Nutritions.Protein_Unit_Id,
                Saturated_Fat = item.Nutritions.Saturated_Fat,
                Saturated_Fat_Unit_Id = item.Nutritions.Saturated_Fat_Unit_Id,
                Sodium = item.Nutritions.Sodium,
                Sodium_Unit_Id = item.Nutritions.Sodium_Unit_Id,
                Sugars = item.Nutritions.Sugars,
                Sugars_Unit_Id = item.Nutritions.Sugars_Unit_Id,
                Total_Fat = item.Nutritions.Total_Fat,
                Total_Fat_Unit_Id = item.Nutritions.Total_Fat_Unit_Id,
                Trans_Fat = item.Nutritions.Trans_Fat,
                Trans_Fat_Unit_Id = item.Nutritions.Trans_Fat_Unit_Id,
                VitaminC_Unit_Id = item.Nutritions.VitaminC_Unit_Id,
            };

            db.Food_Item.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Food_ItemDto item)
        {
            var data = (from r in db.Food_Item
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Food_Item");
            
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
            data.Category_Id = item.Category_Id;
            data.Standard_Unit_Id = item.Standard_Unit_Id;
            data.Calcium = item.Nutritions.Calcium;
            data.Calcium_Unit_Id = item.Nutritions.Calcium_Unit_Id;
            data.Calories = item.Nutritions.Calories;
            data.Calories_Unit_Id = item.Nutritions.Calories_Unit_Id;
            data.Carbs = item.Nutritions.Carbs;
            data.Carb_Unit_Id = item.Nutritions.Carb_Unit_Id;
            data.Cholesterol = item.Nutritions.Cholesterol;
            data.Cholesterol_Unit_Id = item.Nutritions.Cholesterol_Unit_Id;
            data.VitaminC = item.Nutritions.VitaminC;
            data.VitaminA = item.Nutritions.VitaminA;
            data.VitaminA_Unit_Id = item.Nutritions.VitaminA_Unit_Id;
            data.Dietary_Fiber = item.Nutritions.Dietary_Fiber;
            data.Dietary_Fiber_Unit_Id = item.Nutritions.Dietary_Fiber_Unit_Id;
            data.Iron = item.Nutritions.Iron;
            data.Iron_Unit_Id = item.Nutritions.Iron_Unit_Id;
            data.Monounsaturated_Fat_Unit_Id = item.Nutritions.Monounsaturated_Fat_Unit_Id;
            data.Monounsaturated_Fat = item.Nutritions.Monounsaturated_Fat;
            data.Polyunsaturated_Fat = item.Nutritions.Polyunsaturated_Fat;
            data.Polyunsaturated_Fat_Unit_Id = item.Nutritions.Polyunsaturated_Fat_Unit_Id;
            data.Potassium = item.Nutritions.Potassium;
            data.Potassium_Unit_Id = item.Nutritions.Potassium_Unit_Id;
            data.Protein = item.Nutritions.Protein;
            data.Protein_Unit_Id = item.Nutritions.Protein_Unit_Id;
            data.Saturated_Fat = item.Nutritions.Saturated_Fat;
            data.Saturated_Fat_Unit_Id = item.Nutritions.Saturated_Fat_Unit_Id;
            data.Sodium = item.Nutritions.Sodium;
            data.Sodium_Unit_Id = item.Nutritions.Sodium_Unit_Id;
            data.Sugars = item.Nutritions.Sugars;
            data.Sugars_Unit_Id = item.Nutritions.Sugars_Unit_Id;
            data.Total_Fat = item.Nutritions.Total_Fat;
            data.Total_Fat_Unit_Id = item.Nutritions.Total_Fat_Unit_Id;
            data.Trans_Fat = item.Nutritions.Trans_Fat;
            data.Trans_Fat_Unit_Id = item.Nutritions.Trans_Fat_Unit_Id;
            data.VitaminC_Unit_Id = item.Nutritions.VitaminC_Unit_Id;
            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Food_Item
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Food_Item.Remove(data);
                db.SaveChanges();
            }
        }

        public static Expression<Func<Food_Item, bool>> CheckCriteria(Csla.Core.MobileList<string> objCriteria)
        {
            if (objCriteria != null && objCriteria.Count >= 1)
            {
                // Parse criteria from objCriteria
                string name = objCriteria[0];
                string description = objCriteria[1];

                var outer = PredicateBuilder.True<Food_Item>();

                if (!string.IsNullOrEmpty(name))
                    outer = outer.And(p => p.Name.ToLower().Contains(name.ToLower()));

                if (!string.IsNullOrEmpty(name))
                    outer = outer.And(p => p.Description.ToLower().Contains(description.ToLower()));


                return outer;
            }
            else
            {
                return null;
            }
        }
    }
}