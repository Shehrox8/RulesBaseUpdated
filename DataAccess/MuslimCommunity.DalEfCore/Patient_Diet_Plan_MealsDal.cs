using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Patient_Diet_Plan_MealsDal : IPatient_Diet_Plan_MealsDal
    {
        /*  private static readonly List<Patient_Diet_Plan_MealsData> Patient_Diet_Plan_Meals = new List<Patient_Diet_Plan_MealsData>
            {
              new Patient_Diet_Plan_MealsData { Patient_Diet_Plan_Mealsname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Patient_Diet_Plan_MealsData { Patient_Diet_Plan_Mealsname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Patient_Diet_Plan_MealsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Patient_Diet_Plan_MealsDto> Fetch()
        {
            var result = from r in db.Patient_Diet_Plan_Meals
                        
                         select new Patient_Diet_Plan_MealsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             Food_Item_id = r.Food_Item_id,
                             Patient_Diet_Plan_id = r.Patient_Diet_Plan_id,
                             Day_id = r.Day_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Time_Id = r.Time_Id,
                             Sequence_No = r.Sequence_No,
                             Serving_Unit_Id = r.Serving_Unit_Id,

                         };
            
            return result.ToList();
        }


        public Patient_Diet_Plan_MealsDto Fetch(int id)
        {
            var result = (from r in db.Patient_Diet_Plan_Meals
                          where r.Id == id
                          select new Patient_Diet_Plan_MealsDto
                          {
                              Id = r.Id,
                              Meal_id = r.Meal_id,
                              Food_Item_id = r.Food_Item_id,
                              Patient_Diet_Plan_id = r.Patient_Diet_Plan_id,
                              Day_id = r.Day_id,
                              Serving_Size = r.Serving_Size,
                              Serving_Unit = r.Serving_Unit,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Time_Id = r.Time_Id,
                              Sequence_No = r.Sequence_No,
                              Serving_Unit_Id = r.Serving_Unit_Id,





                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Patient_Diet_Plan_Meals");
            return result;
        }

        public List<Patient_Diet_Plan_MealsDto> FetchForMeal(int Meal_id)
        {
            var result = from r in db.Patient_Diet_Plan_Meals
                         where r.Meal_id == Meal_id

                         select new Patient_Diet_Plan_MealsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             Food_Item_id = r.Food_Item_id,
                             Patient_Diet_Plan_id = r.Patient_Diet_Plan_id,
                             Day_id = r.Day_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Time_Id = r.Time_Id,
                             Sequence_No = r.Sequence_No,
                             Serving_Unit_Id = r.Serving_Unit_Id,
                         };

            return result.ToList();
        }

        public List<Patient_Diet_Plan_MealsDto> FetchForFood(int Food_id)
        {
            var result = from r in db.Patient_Diet_Plan_Meals
                         where r.Food_Item_id == Food_id

                         select new Patient_Diet_Plan_MealsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             Food_Item_id = r.Food_Item_id,
                             Patient_Diet_Plan_id = r.Patient_Diet_Plan_id,
                             Day_id = r.Day_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Sequence_No = r.Sequence_No,
                             Time_Id = r.Time_Id,
                             Serving_Unit_Id = r.Serving_Unit_Id,

                         };

            return result.ToList();
        }

        public List<Patient_Diet_Plan_MealsDto> FetchForDietPlan(int Patient_Diet_Plan_id)
        {
            var result = from r in db.Patient_Diet_Plan_Meals
                         join m in db.Meals on r.Meal_id equals m.Id
                         join d in db.Day on r.Day_id equals d.Id
                         join t in db.Meal_Time on r.Time_Id equals t.Id
                         join f in db.Food_Item on r.Food_Item_id equals f.Id
                         where r.Patient_Diet_Plan_id == Patient_Diet_Plan_id

                         select new Patient_Diet_Plan_MealsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             Food_Item_id = r.Food_Item_id,
                             Patient_Diet_Plan_id = r.Patient_Diet_Plan_id,
                             Day_id = r.Day_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Meal_Name = m.Name, 
                             Meal_Description = m.Description,
                             Calories = m.Calories,
                             Day_Name = d.Name,
                             FoodItem_Name = f.Name,
                             FoodItem_Description = f.Description,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Time_Id = r.Time_Id,
                             Time_Name = t.Name,
                             Sequence_No = r.Sequence_No,
                             Food_Item_Name = f.Name,
                             Serving_Unit_Id = r.Serving_Unit_Id,
                         };

            return result.ToList();
        }

        public List<Patient_Diet_Plan_MealsDto> FetchForDay(int Day_id)
        {
            var result = from r in db.Patient_Diet_Plan_Meals
                         where r.Day_id == Day_id

                         select new Patient_Diet_Plan_MealsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             Food_Item_id = r.Food_Item_id,
                             Patient_Diet_Plan_id = r.Patient_Diet_Plan_id,
                             Day_id = r.Day_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Time_Id = r.Time_Id,
                             Sequence_No = r.Sequence_No,
                             Serving_Unit_Id = r.Serving_Unit_Id,


                         };

            return result.ToList();
        }

        public List<Patient_Diet_Plan_MealsDto> FetchForTime(int Time_Id)
        {
            var result = from r in db.Patient_Diet_Plan_Meals
                         where r.Time_Id == Time_Id

                         select new Patient_Diet_Plan_MealsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             Food_Item_id = r.Food_Item_id,
                             Patient_Diet_Plan_id = r.Patient_Diet_Plan_id,
                             Day_id = r.Day_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Time_Id = r.Time_Id,
                             Sequence_No = r.Sequence_No,
                             Serving_Unit_Id = r.Serving_Unit_Id,


                         };

            return result.ToList();
        }

        public bool Exists(int Id)
        {
            var result = (from r in db.Patient_Diet_Plan_Meals
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Patient_Diet_Plan_MealsDto item)
        {
            var newItem = new Patient_Diet_Plan_Meals
            {
                Meal_id = item.Meal_id,
                Food_Item_id = item.Food_Item_id,
                Patient_Diet_Plan_id = item.Patient_Diet_Plan_id,
                Day_id = item.Day_id,
                Serving_Size = item.Serving_Size,
                Serving_Unit = item.Serving_Unit,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                Time_Id = item.Time_Id,
                Sequence_No = item.Sequence_No,
                Serving_Unit_Id = item.Serving_Unit_Id,
            };

            db.Patient_Diet_Plan_Meals.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Patient_Diet_Plan_MealsDto item)
        {
            var data = (from r in db.Patient_Diet_Plan_Meals
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Patient_Diet_Plan_Meals");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Meal_id = item.Meal_id;
            data.Food_Item_id = item.Food_Item_id;
            data.Patient_Diet_Plan_id = item.Patient_Diet_Plan_id;
            data.Day_id = item.Day_id;
            data.Serving_Size = item.Serving_Size;
            data.Serving_Unit = item.Serving_Unit;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Time_Id = item.Time_Id;
            data.Sequence_No = item.Sequence_No;
            data.Serving_Unit_Id = item.Serving_Unit_Id;
            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Patient_Diet_Plan_Meals
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Patient_Diet_Plan_Meals.Remove(data);
                db.SaveChanges();
            }
        }
    }

  
}