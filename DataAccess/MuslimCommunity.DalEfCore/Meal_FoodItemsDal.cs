using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Meal_FoodItemsDal : IMeal_FoodItemsDal
    {
        /*  private static readonly List<Meal_FoodItemsData> Meal_FoodItems = new List<Meal_FoodItemsData>
            {
              new Meal_FoodItemsData { Meal_FoodItemsname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Meal_FoodItemsData { Meal_FoodItemsname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Meal_FoodItemsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Meal_FoodItemsDto> Fetch()
        {
            var result = from r in db.Meal_FoodItems
                        join m in db.Meals on r.Meal_id equals m.Id
                        join f in db.Food_Item on r.FoodItem_id equals f.Id
                         select new Meal_FoodItemsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             FoodItem_id = r.FoodItem_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Serving_Unit_Id = r.Serving_Unit_Id,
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
                             Meal_Name = m.Name,
                             Food_item_Name = f.Name,
                             Food_item_Description = f.Description,
                         };
            
            return result.ToList();
        }


        public Meal_FoodItemsDto Fetch(int id)
        {
            var result = (from r in db.Meal_FoodItems
                          where r.Id == id
                          select new Meal_FoodItemsDto
                          {
                              Id = r.Id,
                              Meal_id = r.Meal_id,
                              FoodItem_id = r.FoodItem_id,
                              Serving_Size = r.Serving_Size,
                              Serving_Unit = r.Serving_Unit,
                              Sequence_no = r.Sequence_no,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Serving_Unit_Id = r.Serving_Unit_Id,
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
                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Meal_FoodItems");
            return result;
        }

        public List<Meal_FoodItemsDto> FetchForMeal(int Meal_id)
        {
            var result = from r in db.Meal_FoodItems
                         join m in db.Meals on r.Meal_id equals m.Id
                         join f in db.Food_Item on r.FoodItem_id equals f.Id
                         where r.Meal_id == Meal_id

                         select new Meal_FoodItemsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             FoodItem_id = r.FoodItem_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Serving_Unit_Id = r.Serving_Unit_Id,
                             Calcium = f.Calcium,
                             Calcium_Unit_Id = f.Calcium_Unit_Id,
                             Calories = f.Calories,
                             Calories_Unit_Id = f.Calories_Unit_Id,
                             Carbs = f.Carbs,
                             Carb_Unit_Id = f.Carb_Unit_Id,
                             Cholesterol = f.Cholesterol,
                             Cholesterol_Unit_Id = f.Cholesterol_Unit_Id,
                             VitaminC = f.VitaminC,
                             VitaminA = f.VitaminA,
                             VitaminA_Unit_Id = f.VitaminA_Unit_Id,
                             Dietary_Fiber = f.Dietary_Fiber,
                             Dietary_Fiber_Unit_Id = f.Dietary_Fiber_Unit_Id,
                             Iron = f.Iron,
                             Iron_Unit_Id = f.Iron_Unit_Id,
                             Monounsaturated_Fat_Unit_Id = f.Monounsaturated_Fat_Unit_Id,
                             Monounsaturated_Fat = f.Monounsaturated_Fat,
                             Polyunsaturated_Fat = f.Polyunsaturated_Fat,
                             Polyunsaturated_Fat_Unit_Id = f.Polyunsaturated_Fat_Unit_Id,
                             Potassium = f.Potassium,
                             Potassium_Unit_Id = f.Potassium_Unit_Id,
                             Protein = f.Protein,
                             Protein_Unit_Id = f.Protein_Unit_Id,
                             Saturated_Fat = f.Saturated_Fat,
                             Saturated_Fat_Unit_Id = f.Saturated_Fat_Unit_Id,
                             Sodium = f.Sodium,
                             Sodium_Unit_Id = f.Sodium_Unit_Id,
                             Sugars = f.Sugars,
                             Sugars_Unit_Id = f.Sugars_Unit_Id,
                             Total_Fat = f.Total_Fat,
                             Total_Fat_Unit_Id = f.Total_Fat_Unit_Id,
                             Trans_Fat = f.Trans_Fat,
                             Trans_Fat_Unit_Id = f.Trans_Fat_Unit_Id,
                             VitaminC_Unit_Id = f.VitaminC_Unit_Id,
                             Food_item_Name = f.Name,
                             Food_item_Description = f.Description,
                             Meal_Name = m.Name,
                         };

            return result.ToList();
        }

        public List<Meal_FoodItemsDto> FetchForFood(int Food_id)
        {
            var result = from r in db.Meal_FoodItems
                         join m in db.Meals on r.Meal_id equals m.Id
                         join f in db.Food_Item on r.FoodItem_id equals f.Id
                         where r.FoodItem_id == Food_id

                         select new Meal_FoodItemsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             FoodItem_id = r.FoodItem_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Serving_Unit_Id = r.Serving_Unit_Id,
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
                             Meal_Name = m.Name,
                             Food_item_Name = f.Name,
                             Food_item_Description = f.Description,
                         };

            return result.ToList();
        }

        public bool Exists(int Id)
        {
            var result = (from r in db.Meal_FoodItems
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public bool MealExists(int Id)
        {
            var result = (from r in db.Meal_FoodItems
                          where r.Meal_id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Meal_FoodItemsDto item)
        {
            var newItem = new Meal_FoodItems
            {
                Meal_id = item.Meal_id,
                FoodItem_id = item.FoodItem_id,
                Serving_Size = item.Serving_Size,
                Serving_Unit = item.Serving_Unit,
                Sequence_no = item.Sequence_no,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                Serving_Unit_Id=item.Serving_Unit_Id,
                Calcium = item.Calcium,
                Calcium_Unit_Id = item.Calcium_Unit_Id,
                Calories = item.Calories,
                Calories_Unit_Id = item.Calories_Unit_Id,
                Carbs = item.Carbs,
                Carb_Unit_Id = item.Carb_Unit_Id,
                Cholesterol = item.Cholesterol,
                Cholesterol_Unit_Id = item.Cholesterol_Unit_Id,
                VitaminC = item.VitaminC,
                VitaminA = item.VitaminA,
                VitaminA_Unit_Id = item.VitaminA_Unit_Id,
                Dietary_Fiber = item.Dietary_Fiber,
                Dietary_Fiber_Unit_Id = item.Dietary_Fiber_Unit_Id,
                Iron = item.Iron,
                Iron_Unit_Id = item.Iron_Unit_Id,
                Monounsaturated_Fat_Unit_Id = item.Monounsaturated_Fat_Unit_Id,
                Monounsaturated_Fat = item.Monounsaturated_Fat,
                Polyunsaturated_Fat = item.Polyunsaturated_Fat,
                Polyunsaturated_Fat_Unit_Id = item.Polyunsaturated_Fat_Unit_Id,
                Potassium = item.Potassium,
                Potassium_Unit_Id = item.Potassium_Unit_Id,
                Protein = item.Protein,
                Protein_Unit_Id = item.Protein_Unit_Id,
                Saturated_Fat = item.Saturated_Fat,
                Saturated_Fat_Unit_Id = item.Saturated_Fat_Unit_Id,
                Sodium = item.Sodium,
                Sodium_Unit_Id = item.Sodium_Unit_Id,
                Sugars = item.Sugars,
                Sugars_Unit_Id = item.Sugars_Unit_Id,
                Total_Fat = item.Total_Fat,
                Total_Fat_Unit_Id = item.Total_Fat_Unit_Id,
                Trans_Fat = item.Trans_Fat,
                Trans_Fat_Unit_Id = item.Trans_Fat_Unit_Id,
                VitaminC_Unit_Id = item.VitaminC_Unit_Id,
            };

            db.Meal_FoodItems.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Meal_FoodItemsDto item)
        {
            var data = (from r in db.Meal_FoodItems
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Meal_FoodItems");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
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
            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Meal_FoodItems
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Meal_FoodItems.Remove(data);
                db.SaveChanges();
            }
        }
    }
}