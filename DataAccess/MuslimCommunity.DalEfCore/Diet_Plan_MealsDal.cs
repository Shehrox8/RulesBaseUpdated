using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Diet_Plan_MealsDal : IDiet_Plan_MealsDal
    {
        /*  private static readonly List<Diet_Plan_MealsData> Diet_Plan_Meals = new List<Diet_Plan_MealsData>
            {
              new Diet_Plan_MealsData { Diet_Plan_Mealsname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Diet_Plan_MealsData { Diet_Plan_Mealsname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Diet_Plan_MealsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Diet_Plan_MealsDto> Fetch()
        {
            var result = from r in db.Diet_Plan_Meals
                         join t in db.Meal_Time on r.Time_id equals t.Id
                         join d in db.Day on r.Day_id equals d.Id
                         join m in db.Meals on r.Meal_id equals m.Id
                         select new Diet_Plan_MealsDto
                         {
                             Diet_Plan_id = r.Diet_Plan_id,
                             Meal_id = r.Meal_id,
                             Time_id = r.Time_id,
                             Day_id = r.Day_id,
                             Sequence_no = r.Sequence_no,
                             Calories = r.Calories,
                             Meal_Name = m.Name,
                             Meal_Description = m.Description,
                             Time = t.Name,
                             Day_Name = d.Name,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            return result.ToList();
        }


        public Diet_Plan_MealsDto Fetch(int Diet_Plan_id, int Meal_id, int Time_id, int Day_id)
        {
            var result = (from r in db.Diet_Plan_Meals
                          join m in db.Meals on r.Meal_id equals m.Id
                          join t in db.Meal_Time on r.Time_id equals t.Id
                          join d in db.Day on r.Day_id equals d.Id
                          where r.Diet_Plan_id == Diet_Plan_id && r.Meal_id == Meal_id && r.Time_id == Time_id && r.Day_id == Day_id
                          select new Diet_Plan_MealsDto
                          {
                              Diet_Plan_id = r.Diet_Plan_id,
                              Meal_id = r.Meal_id,
                              Time_id = r.Time_id,
                              Day_id = r.Day_id,
                              Sequence_no = r.Sequence_no,
                              Calories = r.Calories,
                              Meal_Name = m.Name,
                              Meal_Description = m.Description,
                              Time = t.Name,
                              Day_Name = d.Name,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt

                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Diet_Plan_Meals");
            return result;
        }

        public List<Diet_Plan_MealsDto> FetchForDiet(int Diet_Plan_id)
        {
            var result = from r in db.Diet_Plan_Meals
                         join m in db.Meals on r.Meal_id equals m.Id
                         join t in db.Meal_Time on r.Time_id equals t.Id
                         join d in db.Day on r.Day_id equals d.Id
                         where r.Diet_Plan_id == Diet_Plan_id
                         orderby r.Sequence_no ascending
                         select new Diet_Plan_MealsDto
                         {
                             Diet_Plan_id = r.Diet_Plan_id,
                             Meal_id = r.Meal_id,
                             Time_id = r.Time_id,
                             Day_id = r.Day_id,
                             Sequence_no = r.Sequence_no,
                             Calories = r.Calories,
                             Meal_Name = m.Name,
                             Meal_Description = m.Description,
                             Time = t.Name,
                             Day_Name = d.Name,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt
                         };
            return result.ToList();
        }

        public List<Diet_Plan_MealsDto> FetchForMeal(int Meal_id)
        {
            var result = from r in db.Diet_Plan_Meals
                         join m in db.Meals on r.Meal_id equals m.Id
                         join t in db.Meal_Time on r.Time_id equals t.Id
                         join d in db.Day on r.Day_id equals d.Id
                         where r.Meal_id == Meal_id
                         select new Diet_Plan_MealsDto
                         {
                             Diet_Plan_id = r.Diet_Plan_id,
                             Meal_id = r.Meal_id,
                             Time_id=r.Time_id,
                             Day_id = r.Day_id,
                             Sequence_no = r.Sequence_no,
                             Calories = r.Calories,
                             Meal_Name = m.Name,
                             Meal_Description = m.Description,
                             Time = t.Name,
                             Day_Name = d.Name,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt
                         };
            return result.ToList();
        }
        public List<Diet_Plan_MealsDto> FetchForTime(int Time_id)
        {
            var result = from r in db.Diet_Plan_Meals
                         join m in db.Meals on r.Meal_id equals m.Id
                         join t in db.Meal_Time on r.Time_id equals t.Id
                         join d in db.Day on r.Day_id equals d.Id
                         where r.Time_id == Time_id
                         select new Diet_Plan_MealsDto
                         {
                             Diet_Plan_id = r.Diet_Plan_id,
                             Meal_id = r.Meal_id,
                             Time_id = r.Time_id,
                             Day_id = r.Day_id,
                             Sequence_no = r.Sequence_no,
                             Calories = r.Calories,
                             Meal_Name = m.Name,
                             Meal_Description = m.Description,
                             Time = t.Name,
                             Day_Name = d.Name,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt
                         };
            return result.ToList();
        }
        public List<Diet_Plan_MealsDto> FetchForDay(int Day_id)
        {
            var result = from r in db.Diet_Plan_Meals
                         join m in db.Meals on r.Meal_id equals m.Id
                         join t in db.Meal_Time on r.Time_id equals t.Id
                         join d in db.Day on r.Day_id equals d.Id
                         where r.Day_id == Day_id
                         select new Diet_Plan_MealsDto
                         {
                             Diet_Plan_id = r.Diet_Plan_id,
                             Meal_id = r.Meal_id,
                             Time_id=r.Time_id,
                             Day_id = r.Day_id,
                             Sequence_no=r.Sequence_no,
                             Calories=r.Calories,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt
                         };
            return result.ToList();
        }
        public List<Diet_Plan_MealsDto> FetchForDietPlanMeals(int Diet_Plan_id, int Meal_id, int Time_id, int Day_id)
        {
            var result = from r in db.Diet_Plan_Meals
                         join m in db.Meals on r.Meal_id equals m.Id
                         join t in db.Meal_Time on r.Time_id equals t.Id
                         join d in db.Day on r.Day_id equals d.Id
                         where r.Diet_Plan_id == Diet_Plan_id && r.Meal_id == Meal_id && r.Time_id == Time_id && r.Day_id == Day_id
                         select new Diet_Plan_MealsDto
                         {
                             Diet_Plan_id = r.Diet_Plan_id,
                             Meal_id = r.Meal_id,
                             Time_id = r.Time_id,
                             Day_id = r.Day_id,
                             Sequence_no = r.Sequence_no,
                             Calories = r.Calories,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }
        public bool Exists(int Diet_Plan_id, int Meal_id, int Time_id, int Day_id)
        {
            var result = (from r in db.Diet_Plan_Meals
                          where r.Diet_Plan_id == Diet_Plan_id && r.Meal_id == Meal_id && r.Time_id == Time_id && r.Day_id == Day_id
                          select r.Diet_Plan_id).Count() > 0;

            return result;
        }

        public void Insert(Diet_Plan_MealsDto item)
        {
            var newItem = new Diet_Plan_Meals
            {
                Diet_Plan_id = item.Diet_Plan_id,
                Meal_id = item.Meal_id,
                Time_id = item.Time_id,
                Day_id = item.Day_id,
                Sequence_no = item.Sequence_no,
                Calories = item.Calories,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Diet_Plan_Meals.Add(newItem);
            db.SaveChanges();
           
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Diet_Plan_MealsDto item)
        {
            var data = (from r in db.Diet_Plan_Meals
                        where r.Diet_Plan_id == item.Diet_Plan_id && r.Meal_id == item.Meal_id && r.Time_id == item.Time_id && r.Day_id == item.Day_id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Diet_Plan_Meals");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Diet_Plan_id = item.Diet_Plan_id;
            data.Meal_id = item.Meal_id;
            data.Time_id = item.Time_id;
            data.Day_id = item.Day_id;
            data.Sequence_no = item.Sequence_no;
            data.Calories = item.Calories;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int Diet_Plan_id, int Meal_id, int Time_id, int Day_id)
        {
            var data = (from r in db.Diet_Plan_Meals
                        where r.Diet_Plan_id == Diet_Plan_id && r.Meal_id == Meal_id && r.Time_id == Time_id && r.Day_id == Day_id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Diet_Plan_Meals.Remove(data);
                db.SaveChanges();
            }
        }
    }

    
}