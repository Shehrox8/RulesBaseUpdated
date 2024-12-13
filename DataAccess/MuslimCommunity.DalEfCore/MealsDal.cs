using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class MealsDal : IMealsDal
    {
        /*  private static readonly List<MealsData> Meals = new List<MealsData>
            {
              new MealsData { Mealsname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new MealsData { Mealsname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public MealsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<MealsDto> Fetch()
        {
            var result = from r in db.Meals
                         join t in db.Meal_Time on r.Meal_Time_Id equals t.Id
                        where r.Active == true
                         select new MealsDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             //Calories = r.Calories,
                             Meal_Time_Id = r.Meal_Time_Id,
                             Meal_Time = t.Name,
                             Active = r.Active,
                             Deleted = r.Deleted,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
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


        public MealsDto Fetch(int id)
        {
            var result = (from r in db.Meals
                          join t in db.Meal_Time on r.Meal_Time_Id equals t.Id
                          where r.Id == id
                          select new MealsDto
                          {
                              Id = r.Id,
                              Name = r.Name,
                              Description = r.Description,
                              //Calories = r.Calories,
                              Meal_Time_Id = r.Meal_Time_Id,
                              Meal_Time = t.Name,
                              Active = r.Active,
                              Deleted = r.Deleted,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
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
                throw new DataNotFoundException("Meals");
            return result;
        }

        public List<MealsDto> FetchForName(string Name)
        {
            var result = from r in db.Meals
                         join t in db.Meal_Time on r.Meal_Time_Id equals t.Id
                         where r.Name.Contains(Name)
                         select new MealsDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             //Calories = r.Calories,
                             Meal_Time_Id = r.Meal_Time_Id,
                             Meal_Time = t.Name,
                             Active = r.Active,
                             Deleted = r.Deleted,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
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

        public List<MealsDto> FetchForTimeId(int TimeId)
        {
            var result = from r in db.Meals
                         join t in db.Meal_Time on r.Meal_Time_Id equals t.Id
                         where r.Meal_Time_Id == TimeId
                         select new MealsDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             //Calories = r.Calories,
                             Meal_Time_Id = r.Meal_Time_Id,
                             Meal_Time = t.Name,
                             Active = r.Active,
                             Deleted = r.Deleted,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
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


        public bool Exists(int Id)
        {
            var result = (from r in db.Meals
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(MealsDto item)
        {
            var newItem = new Meals
            {
                Name = item.Name,
                Description = item.Description,
                Active = item.Active,
                Deleted= item.Deleted,
                Meal_Time_Id = item.Meal_Time_Id,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                //Calcium = item.Nutritions.Calcium,
                //Calcium_Unit_Id = item.Nutritions.Calcium_Unit_Id,
                //Calories = item.Nutritions.Calories,
                //Calories_Unit_Id = item.Nutritions.Calories_Unit_Id,
                //Carbs = item.Nutritions.Carbs,
                //Carb_Unit_Id = item.Nutritions.Carb_Unit_Id,
                //Cholesterol = item.Nutritions.Cholesterol,
                //Cholesterol_Unit_Id = item.Nutritions.Cholesterol_Unit_Id,
                //VitaminC = item.Nutritions.VitaminC,
                //VitaminA = item.Nutritions.VitaminA,
                //VitaminA_Unit_Id = item.Nutritions.VitaminA_Unit_Id,
                //Dietary_Fiber = item.Nutritions.Dietary_Fiber,
                //Dietary_Fiber_Unit_Id = item.Nutritions.Dietary_Fiber_Unit_Id,
                //Iron = item.Nutritions.Iron,
                //Iron_Unit_Id = item.Nutritions.Iron_Unit_Id,
                //Monounsaturated_Fat_Unit_Id = item.Nutritions.Monounsaturated_Fat_Unit_Id,
                //Monounsaturated_Fat = item.Nutritions.Monounsaturated_Fat,
                //Polyunsaturated_Fat = item.Nutritions.Polyunsaturated_Fat,
                //Polyunsaturated_Fat_Unit_Id = item.Nutritions.Polyunsaturated_Fat_Unit_Id,
                //Potassium = item.Nutritions.Potassium,
                //Potassium_Unit_Id = item.Nutritions.Potassium_Unit_Id,
                //Protein = item.Nutritions.Protein,
                //Protein_Unit_Id = item.Nutritions.Protein_Unit_Id,
                //Saturated_Fat = item.Nutritions.Saturated_Fat,
                //Saturated_Fat_Unit_Id = item.Nutritions.Saturated_Fat_Unit_Id,
                //Sodium = item.Nutritions.Sodium,
                //Sodium_Unit_Id = item.Nutritions.Sodium_Unit_Id,
                //Sugars = item.Nutritions.Sugars,
                //Sugars_Unit_Id = item.Nutritions.Sugars_Unit_Id,
                //Total_Fat = item.Nutritions.Total_Fat,
                //Total_Fat_Unit_Id = item.Nutritions.Total_Fat_Unit_Id,
                //Trans_Fat = item.Nutritions.Trans_Fat,
                //Trans_Fat_Unit_Id = item.Nutritions.Trans_Fat_Unit_Id,
                //VitaminC_Unit_Id = item.Nutritions.VitaminC_Unit_Id,
            };

            db.Meals.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
        }

        public void Update(MealsDto item)
        {
            var data = (from r in db.Meals
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Meals");
            data.Name = item.Name;
            data.Description = item.Description;
            data.Meal_Time_Id = item.Meal_Time_Id;
            data.Active = item.Active;
            data.Deleted = item.Deleted;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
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
            var data = (from r in db.Meals
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                data.Active = true;
                db.SaveChanges();
            }
        }
    }

 
}