using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Meal_PlanDal : IMeal_PlanDal
    {
        /*  private static readonly List<Meal_PlanData> Meal_Plan = new List<Meal_PlanData>
            {
              new Meal_PlanData { Meal_Planname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Meal_PlanData { Meal_Planname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Meal_PlanDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Meal_PlanDto> Fetch()
        {
            var result = from r in db.Meal_Plan
                         select new Meal_PlanDto
                         {
                             Id = r.Id,
                             Item_id = r.Item_id,
                             Time_id = r.Time_id,
                             Day_id = r.Day_id,
                             Diet_Plan_id = r.Diet_Plan_id,
                             Quantity = r.Quantity,
                             Unit = r.Unit,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            return result.ToList();
        }


        public Meal_PlanDto Fetch(int id)
        {
            var result = (from r in db.Meal_Plan
                          where r.Id == id
                          select new Meal_PlanDto
                          {
                              Id = r.Id,
                              Item_id = r.Item_id,
                              Time_id = r.Time_id,
                              Day_id = r.Day_id,
                              Diet_Plan_id = r.Diet_Plan_id,
                              Quantity = r.Quantity,
                              Unit= r.Unit,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt

                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Meal_Plan");
            return result;
        }

        public List<Meal_PlanDto> FetchForItem(int Item_id)
        {
            var result = from r in db.Meal_Plan
                         where r.Item_id == Item_id
                         select new Meal_PlanDto
                         {
                             Id = r.Id,
                             Item_id = r.Item_id,
                             Time_id = r.Time_id,
                             Day_id = r.Day_id,
                             Diet_Plan_id = r.Diet_Plan_id,
                             Quantity = r.Quantity,
                             Unit = r.Unit,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt
                         };
            return result.ToList();
        }

        public List<Meal_PlanDto> FetchForTime(int Time_id)
        {
            var result = from r in db.Meal_Plan
                         where r.Time_id == Time_id
                         select new Meal_PlanDto
                         {
                             Id = r.Id,
                             Item_id = r.Item_id,
                             Time_id = r.Time_id,
                             Day_id = r.Day_id,
                             Diet_Plan_id = r.Diet_Plan_id,
                             Quantity = r.Quantity,
                             Unit= r.Unit,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt
                         };
            return result.ToList();
        }
        public List<Meal_PlanDto> FetchForDiet_Plan(int Diet_Plan_id)
        {
            var result = from r in db.Meal_Plan
                         where r.Diet_Plan_id == Diet_Plan_id
                         select new Meal_PlanDto
                         {
                             Id = r.Id,
                             Item_id = r.Item_id,
                             Time_id = r.Time_id,
                             Day_id = r.Day_id,
                             Diet_Plan_id = r.Diet_Plan_id,
                             Quantity = r.Quantity,
                             Unit = r.Unit,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt
                         };
            return result.ToList();
        }
        public List<Meal_PlanDto> FetchForMeal(int Diet_Plan_id, int Time_id)
        {
            var result = from r in db.Meal_Plan
                         where r.Diet_Plan_id == Diet_Plan_id && r.Time_id == Time_id
                         select new Meal_PlanDto
                         {
                             Id = r.Id,
                             Item_id = r.Item_id,
                             Time_id = r.Time_id,
                             Day_id = r.Day_id,
                             Diet_Plan_id = r.Diet_Plan_id,
                             Quantity = r.Quantity,
                             Unit= r.Unit,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }
        public bool Exists(int Id)
        {
            var result = (from r in db.Meal_Plan
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Meal_PlanDto item)
        {
            var newItem = new Meal_Plan
            {
                Item_id = item.Item_id,
                Time_id = item.Time_id,
                Day_id = item.Day_id,
                Diet_Plan_id = item.Diet_Plan_id,
                Quantity = item.Quantity,
                Unit = item.Unit,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Meal_Plan.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Meal_PlanDto item)
        {
            var data = (from r in db.Meal_Plan
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Meal_Plan");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Item_id = item.Item_id;
            data.Time_id = item.Time_id;
            data.Day_id = item.Day_id;
            data.Diet_Plan_id = item.Diet_Plan_id;
            data.Quantity = item.Quantity;
            data.Unit = item.Unit;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Meal_Plan
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Meal_Plan.Remove(data);
                db.SaveChanges();
            }
        }
    }

    
}